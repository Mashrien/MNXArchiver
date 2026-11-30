using MNX;
using Mash.GUI.MNXArchiver.Settings;

namespace Mash.GUI.MNXArchiver;

public sealed partial class ProgressForm : MnxDialog {
    private readonly TransferTracker? _tracker;
    private readonly TransferCancellation? _cancellation;
    private readonly CancellationTokenSource? _pluginCancellation;
    private readonly bool _extraction;
    private readonly bool _existingArchive;
    private readonly bool _encrypted;
    private readonly string _title = "MNX Archive Progress";
    private readonly TransferProgressFields _fields = new TransferProgressFields();
    private readonly Font _numericFont;
    internal bool AllowClose;
    internal TransferSnapshot? Snapshot => _tracker?.Snapshot;


    public ProgressForm() {
        InitializeComponent();
        _numericFont = new Font(FontFamily.GenericMonospace, Font?.Size ?? 9F);
        foreach (Label value in new[] { filePiecesDone, filePiecesTotal, archivePiecesDone, archivePiecesTotal,
            filesDone, filesTotal, bytesDone, bytesTotal, speedValue }) {
            value.Font = _numericFont;
            }
        AllowClose = true;
        }

    internal ProgressForm(string title, string archivePath, string codec, bool encrypted, TransferTracker? tracker, TransferCancellation? cancellation, bool extraction, bool existingArchive,
        CancellationTokenSource? pluginCancellation = null, string? pluginFormat = null) : this() {
        _title = title;
        _tracker = tracker;
        _cancellation = cancellation;
        _pluginCancellation = pluginCancellation;
        _extraction = extraction;
        _existingArchive = existingArchive;
        _encrypted = encrypted;
        Text = title;
        archivePathLabel.Text = archivePath;
        archiveProgressCaption.Text = extraction ? "Extraction progress:" : "Archive progress:";
        codecValue.Text = pluginFormat ?? codec;
        encryptedValue.Text = encrypted ? "Yes" : "No";
        if (pluginFormat is not null) {
            settingsCaption.Text = "Format:";
            encryptedCaption.Visible = false;
            encryptedValue.Visible = false;
            }
        AllowClose = false;
        cancelButton.Enabled = cancellation is not null || pluginCancellation is not null;
        cancelButton.Click += (_, _) => ChooseCancellation();
        FormClosing += (_, args) => {
            if (!AllowClose) {
                args.Cancel = true;
                ChooseCancellation();
                }
            };
        }

    internal void UpdateProgress(OperationProgressArgs? progress) {
        if (_pluginCancellation is not null) {
            currentFileLabel.Text = _pluginCancellation.IsCancellationRequested ? "Stopping…" : "Working…";
            SetFileProgress(0, 0, true);
            totalProgressBar.UpdateValue(0, 0, true);
            return;
            }
        TransferSnapshot? snapshot = _tracker?.Snapshot;
        _fields.Update(_tracker, snapshot, progress, _extraction);
        currentFileLabel.Text = _fields.FileName;
        filePiecesDone.Text = _fields.FilePieces;
        filePiecesTotal.Text = _fields.FilePiecesTotal;
        archivePiecesDone.Text = _fields.ArchivePieces;
        archivePiecesTotal.Text = _fields.ArchivePiecesTotal;
        filesDone.Text = _fields.Files;
        filesTotal.Text = _fields.FilesTotal;
        bytesDone.Text = _fields.Bytes;
        bytesTotal.Text = _fields.BytesTotal;
        speedValue.Text = _fields.Speed;
        if (snapshot is not null && !snapshot.Scanning) {
            int percentage = snapshot.Total > 0 ? (int)Math.Clamp((double)snapshot.Bytes / snapshot.Total * 100, 0, 100) : 0;
            Text = _title + " [" + percentage + "%]";
            SetFileProgress(snapshot.FileBytes, snapshot.FileTotal, false);
            totalProgressBar.UpdateValue(snapshot.Bytes, snapshot.Total, false);
            }
        else {
            Text = _title + " [preparing]";
            SetFileProgress(progress?.BytesComplete ?? 0, progress?.BytesMax ?? 0, progress is null);
            totalProgressBar.UpdateValue(progress?.BytesComplete ?? 0, progress?.BytesMax ?? 0, progress is null);
            }
        }

    private void SetFileProgress(long done, long total, bool scanning) {
        fileProgressBar.Style = scanning ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
        fileProgressBar.Value = total > 0 ? (int)Math.Clamp((double)done / total * 100, 0, 100) : 0;
        }

    private void ChooseCancellation() {
        if (_pluginCancellation is not null && !AllowClose && cancelButton.Enabled) {
            cancelButton.Enabled = false;
            _pluginCancellation.Cancel();
            return;
            }
        if (_cancellation is null || !cancelButton.Enabled || AllowClose) {
            return;
            }
        cancelButton.Enabled = false;
        _cancellation.BeginChoice();
        string explanation = _extraction
            ? "Keep: finish the current file, then stop and keep completed output.\nDelete: stop immediately and delete the unfinished output file. Completed files are kept."
            : "Keep: finish the current file, then save completed files and a checksummed .mnq remaining queue.\nDelete: stop immediately and delete the partial archive.";
        if (_existingArchive && !_extraction) {
            explanation += "\n\nDelete removes this entire existing archive, including earlier files.";
            }
        using CancellationForm choice = new CancellationForm(explanation, _encrypted && !_extraction);
        DialogResult result = choice.ShowDialog(this);
        _cancellation.Choose(result == DialogResult.Yes, choice.ExportKey);
        currentFileLabel.Text = result == DialogResult.Yes ? "Finishing the current file…" : "Stopping immediately…";
        }
    }
