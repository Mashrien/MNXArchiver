using Mash.GUI.MNXArchiver.Icons;
using Gtk;
using MNX;

namespace Mash.GUI.MNXArchiver;
/// <summary>A modal, parent-owned transfer window. No archive getters run on the UI thread.</summary>
internal sealed class ArchiveProgressDialog : IDisposable {
    internal Dialog Window { get; }

    private readonly TransferProgressFields _fields = new TransferProgressFields();
    private readonly Label _file = new Label();
    private readonly Label _fileDone = new Label();
    private readonly Label _fileTotal = new Label();
    private readonly Label _archiveDone = new Label();
    private readonly Label _archiveTotal = new Label();
    private readonly Label _filesDone = new Label();
    private readonly Label _filesTotal = new Label();
    private readonly Label _bytesDone = new Label();
    private readonly Label _bytesTotal = new Label();
    private readonly Label _speed = new Label();
    private readonly ProgressBar _fileProgress = new() {
        ShowText = true
        };
    private readonly ProgressBar _overallProgress = new() {
        ShowText = true
        };
    private readonly TransferTracker? _tracker;
    private readonly bool _encrypted;
    private readonly bool _extracting;
    internal CheckButton? ExportKeyFileChoice { get; private set; }
    internal TransferSnapshot? Snapshot => _tracker?.Snapshot;
    internal Button CancelButton { get; } = new("Cancel");

    internal event System.Action? CancelRequested;
    internal ArchiveProgressDialog(
        Gtk.Window parent,
        string archive,
        string compression,
        bool encrypted,
        TransferTracker? tracker,
        bool extracting = false,
        bool canCancel = false
        ) {
        _tracker = tracker;
        _encrypted = encrypted;
        _extracting = extracting;
        string title = extracting ? "MNX Extraction Progress" : "MNX Archive Progress";
        Window = new Dialog(title, parent, DialogFlags.Modal) {
            DestroyWithParent = true,
            Resizable = true
            };
        GtkWindowAppearance.Apply(Window);
        Window.SetDefaultSize(820, 378);
        Window.DeleteEvent += (_, args) => {
            args.RetVal = true;
            RequestCancel();
            };
        Box box = Window.ContentArea;
        box.BorderWidth = 16;
        box.Spacing = 8;
        Grid grid = new Grid { ColumnSpacing = 4, RowSpacing = 5, Hexpand = true };
        box.PackStart(grid, false, false, 0);

        Caption(grid, "Archive:", 0, 0);
        Field(grid, new Label(), 1, 0, archive, 7);
        Caption(grid, "Compression:", 0, 1);
        Field(grid, new Label(), 1, 1, compression, 3);
        Caption(grid, "Encrypted:", 4, 1);
        Field(grid, new Label(), 5, 1, encrypted ? "Yes" : "No", 3);

        Caption(grid, "Current file:", 0, 3);
        Field(grid, _file, 1, 3, "Preparing…", 7);
        Caption(grid, "File pieces:", 0, 4);
        CounterPair(grid, 1, 4, _fileDone, _fileTotal);
        _fileDone.TooltipText = "Input pieces use the archive's chunk size.";
        grid.Attach(_fileProgress, 0, 5, 8, 1);

        Caption(grid, extracting ? "Extraction progress:" : "Archive progress:", 0, 7);
        CounterPair(grid, 1, 7, _archiveDone, _archiveTotal);
        Caption(grid, "—  Files:", 4, 7);
        CounterPair(grid, 5, 7, _filesDone, _filesTotal);
        Caption(grid, "Processed:", 0, 8);
        CounterPair(grid, 1, 8, _bytesDone, _bytesTotal);
        Caption(grid, "—  Speed:", 4, 8);
        Field(grid, _speed, 5, 8, TransferProgressFields.Unknown, 3, true);
        _speed.TooltipText = "Average processed bytes per second over the last five seconds.";
        grid.Attach(_overallProgress, 0, 9, 8, 1);
        CancelButton.Clicked += (_, _) => RequestCancel();
        CancelButton.Sensitive = canCancel;
        box.PackEnd(CancelButton, false, false, 0);
        Window.ShowAll();
        }

    private void RequestCancel() {
        if (CancelButton.Sensitive) {
            CancelButton.Sensitive = false;
            CancelRequested?.Invoke();
            }
        }

    internal void ShowCancellationChoice(TransferCancellation cancellation, bool addingToExisting) {
        cancellation.BeginChoice();
        string explanation = addingToExisting ? "Keep current progress finishes the current file and keeps this archive. Delete partial archive stops now and deletes the entire archive, including files already present before this add." : "Keep current progress finishes the current file and saves the completed files. Delete partial archive stops now and deletes the new partial archive.";
        using MessageDialog question = OwnedIcons.Dialog(Window, DialogFlags.Modal, MessageType.Question, ButtonsType.None, explanation);
        question.Title = "Cancel archiving";
        question.AddButton("Keep current progress", ResponseType.Accept);
        question.AddButton("Delete partial archive", ResponseType.Reject);
        question.DefaultResponse = ResponseType.Accept;
        CheckButton exportKey = new CheckButton("Export key-file") {
            Active = false,
            Sensitive = _encrypted,
            TooltipText = "Save a temporary password key beside the remaining queue when keeping progress."
            };
        ExportKeyFileChoice = exportKey;
        question.ContentArea.PackStart(exportKey, false, false, 8);
        exportKey.Show();
        bool keep = true;
        try {
            keep = (ResponseType)question.Run() != ResponseType.Reject;
            }
        finally {
            question.Hide();
            cancellation.Choose(keep, _encrypted && exportKey.Active);
            ExportKeyFileChoice = null;
            }

        CancelButton.Label = keep ? "Finishing current file…" : "Stopping and deleting…";
        }

    internal void ShowExtractionCancellationChoice(TransferCancellation cancellation) {
        cancellation.BeginChoice();
        string explanation = "Stop after current file finishes the file being extracted and keeps completed files. " + "Stop now deletes the unfinished file being written. Completed files and the archive are kept.";
        using MessageDialog question = OwnedIcons.Dialog(Window, DialogFlags.Modal, MessageType.Question, ButtonsType.None, explanation);
        question.Title = "Cancel extraction";
        question.AddButton("Stop after current file", ResponseType.Accept);
        question.AddButton("Stop now", ResponseType.Reject);
        question.DefaultResponse = ResponseType.Accept;
        bool finishCurrent = true;
        try {
            finishCurrent = (ResponseType)question.Run() != ResponseType.Reject;
            }
        finally {
            question.Hide();
            cancellation.Choose(finishCurrent);
            }

        CancelButton.Label = finishCurrent ? "Finishing current file…" : "Stopping extraction…";
        }

    private static void Caption(Grid grid, string text, int column, int row) {
        Label caption = new Label(text) { Xalign = text == "/" ? 0.5F : 0 };
        grid.Attach(caption, column, row, 1, 1);
        }

    private static void CounterPair(Grid grid, int column, int row, Label done, Label total) {
        Field(grid, done, column, row, TransferProgressFields.Unknown, 1, true);
        Caption(grid, "/", column + 1, row);
        Field(grid, total, column + 2, row, TransferProgressFields.Unknown, 1, true);
        }

    private static void Field(Grid grid, Label label, int column, int row, string text, int span, bool numeric = false) {
        // Make the size request independent of the current contents, even for long paths.
        label.WidthChars = numeric ? 13 : 1;
        label.MaxWidthChars = label.WidthChars;
        label.Ellipsize = numeric ? Pango.EllipsizeMode.End : Pango.EllipsizeMode.Middle;
        label.Xalign = numeric ? 1 : 0;
        label.MarginStart = 5;
        label.MarginEnd = 5;
        label.MarginTop = 3;
        label.MarginBottom = 3;
        label.Text = text;
        if (numeric) {
            label.StyleContext.AddClass("mnx-progress-number");
            }
        else {
            label.TooltipText = text;
            }
        Frame frame = new Frame { ShadowType = ShadowType.In, Hexpand = true };
        frame.Add(label);
        grid.Attach(frame, column, row, span, 1);
        }

    private static void SetValue(Label value, string text) {
        if (value.Text != text) {
            value.Text = text;
            }
        }

    internal void Update(OperationProgressArgs? progress) {
        TransferSnapshot? current = _tracker?.Snapshot;
        _fields.Update(_tracker, current, progress, _extracting);
        if (_file.Text != _fields.FileName) {
            _file.Text = _fields.FileName;
            _file.TooltipText = _fields.FileName;
            }
        SetValue(_fileDone, _fields.FilePieces);
        SetValue(_fileTotal, _fields.FilePiecesTotal);
        SetValue(_archiveDone, _fields.ArchivePieces);
        SetValue(_archiveTotal, _fields.ArchivePiecesTotal);
        SetValue(_filesDone, _fields.Files);
        SetValue(_filesTotal, _fields.FilesTotal);
        SetValue(_bytesDone, _fields.Bytes);
        SetValue(_bytesTotal, _fields.BytesTotal);
        SetValue(_speed, _fields.Speed);

        if (current is { Scanning: false }) {
            _fileProgress.Fraction = Fraction(current.FileBytes, current.FileTotal);
            _overallProgress.Fraction = Fraction(current.Bytes, current.Total);
            }
        else if (current is null && progress is not null) {
            _fileProgress.Fraction = Fraction(progress.BytesComplete, progress.BytesMax);
            _overallProgress.Fraction = _fileProgress.Fraction;
            }
        else {
            _overallProgress.Pulse();
            return;
            }
        _fileProgress.Text = $"{_fileProgress.Fraction * 100:0.0}%";
        _overallProgress.Text = $"{_overallProgress.Fraction * 100:0.0}%";
        string operation = _extracting ? "Extraction" : "Archive";
        Window.Title = $"MNX {operation} Progress [{_overallProgress.Fraction * 100:0.0}%]";
        }

    private static double Fraction(long done, long total) {
        return total == 0 ? 1 : Math.Clamp((double)done / total, 0, 1);
        }

    public void Dispose() {
        Window.Hide();
        Window.Dispose();
        }
    }
