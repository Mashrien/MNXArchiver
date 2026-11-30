using System.Globalization;
using MNX;

namespace Mash.GUI.MNXArchiver;

/// <summary>Values shared by the GTK and MWin transfer dialogs. Each dialog owns its rate history.</summary>
internal sealed class TransferProgressFields {
    internal const string Unknown = "—";
    private static readonly string[] ByteUnits = ["B", "KB", "MB", "GB", "TB", "PB", "EB"];
    private readonly TransferRate _rate = new TransferRate();

    internal string FileName { get; private set; } = "Preparing…";
    internal string FilePieces { get; private set; } = Unknown;
    internal string FilePiecesTotal { get; private set; } = Unknown;
    internal string ArchivePieces { get; private set; } = Unknown;
    internal string ArchivePiecesTotal { get; private set; } = Unknown;
    internal string Files { get; private set; } = Unknown;
    internal string FilesTotal { get; private set; } = Unknown;
    internal string Bytes { get; private set; } = Unknown;
    internal string BytesTotal { get; private set; } = Unknown;
    internal string Speed { get; private set; } = Unknown;

    internal void Update(TransferTracker? tracker, TransferSnapshot? snapshot, OperationProgressArgs? progress, bool extracting) {
        if (snapshot is { Scanning: false } && tracker is not null) {
            FileName = snapshot.File;
            long total = tracker.Pieces(snapshot.FileTotal);
            FilePieces = PieceCount(tracker.Pieces(snapshot.FileBytes), total);
            FilePiecesTotal = PieceCount(total, total);
            ArchivePieces = PieceCount(snapshot.Pieces, snapshot.TotalPieces);
            ArchivePiecesTotal = PieceCount(snapshot.TotalPieces, snapshot.TotalPieces);
            Files = snapshot.Files.ToString("N0", CultureInfo.InvariantCulture);
            FilesTotal = snapshot.TotalFiles.ToString("N0", CultureInfo.InvariantCulture);
            UpdateBytes(snapshot.Bytes, snapshot.Total);
            }
        else if (snapshot is null && progress is not null) {
            FileName = progress.FileName;
            UpdateBytes(progress.BytesComplete, progress.BytesMax);
            }
        else {
            FileName = extracting ? "Preparing extraction…" : "Scanning names, sizes and read permissions…";
            }
        }

    private void UpdateBytes(long processed, long total) {
        Bytes = ByteCount(processed);
        BytesTotal = ByteCount(total);
        double? speed = _rate.Sample(Environment.TickCount64, processed);
        Speed = speed.HasValue ? ByteCount(speed.Value) + "/s" : Unknown;
        }

    internal static string PieceCount(long value, long total) {
        if (total > 1000) {
            return (value / 1000.0).ToString("#,##0.###", CultureInfo.InvariantCulture) + " K Ch.";
            }
        return value.ToString("N0", CultureInfo.InvariantCulture) + " Ch.";
        }

    private static string ByteCount(double bytes) {
        int unit = 0;
        while (bytes >= 1024 && unit < ByteUnits.Length - 1) {
            bytes /= 1024;
            unit++;
            }
        return bytes.ToString("#,##0.##", CultureInfo.InvariantCulture) + " " + ByteUnits[unit];
        }
    }

/// <summary>Sample cumulative bytes on the UI timer, including ticks when a transfer is idle.</summary>
internal sealed class TransferRate {
    private const int WindowMilliseconds = 5000;
    private readonly Queue<(long Time, long Bytes)> _samples = new();
    private (long Time, long Bytes) _start;
    private long _lastTime;
    private long _lastBytes;
    private double? _speed;
    private bool _started;

    internal double? Sample(long now, long bytes) {
        if (!_started || bytes < _lastBytes) {
            _started = true;
            _samples.Clear();
            _start = (now, bytes);
            _lastTime = now;
            _lastBytes = bytes;
            _speed = null;
            return null;
            }
        // Bound sampling memory even when the UI requests an extra repaint.
        if (now - _lastTime < 100) {
            return _speed;
            }
        _lastTime = now;
        _lastBytes = bytes;
        _samples.Enqueue((now, bytes));
        long cutoff = now - WindowMilliseconds;
        while (_samples.TryPeek(out (long Time, long Bytes) next) && next.Time <= cutoff) {
            _start = _samples.Dequeue();
            }

        long startTime = Math.Max(_start.Time, cutoff);
        long elapsed = now - startTime;
        long delta = bytes - _start.Bytes;
        double partial = 0;
        if (_start.Time < cutoff) {
            // Interpolate only the fraction of the oldest interval outside the window.
            (long time, long count) = _samples.Peek();
            partial = (double)(count - _start.Bytes) * (cutoff - _start.Time) / (time - _start.Time);
            }
        _speed = Math.Max(0, (delta - partial) * 1000 / elapsed);
        return _speed;
        }
    }
