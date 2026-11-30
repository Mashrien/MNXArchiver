#nullable enable
namespace Mash.GUI.MNXArchiver;

partial class ProgressForm {
    private System.ComponentModel.IContainer? components;

    protected override void Dispose(bool disposing) {
        if (disposing) {
            components?.Dispose();
            _numericFont?.Dispose();
            }
        base.Dispose(disposing);
        }

    #region Windows Form Designer generated code

    private void InitializeComponent() {
        components = new System.ComponentModel.Container();
        progressLayout = new System.Windows.Forms.TableLayoutPanel();
        archiveCaption = new System.Windows.Forms.Label();
        archivePathLabel = new System.Windows.Forms.Label();
        settingsCaption = new System.Windows.Forms.Label();
        codecValue = new System.Windows.Forms.Label();
        encryptedCaption = new System.Windows.Forms.Label();
        encryptedValue = new System.Windows.Forms.Label();
        currentFileCaption = new System.Windows.Forms.Label();
        currentFileLabel = new System.Windows.Forms.Label();
        filePiecesCaption = new System.Windows.Forms.Label();
        filePiecesDone = new System.Windows.Forms.Label();
        fileSlash = new System.Windows.Forms.Label();
        filePiecesTotal = new System.Windows.Forms.Label();
        archiveProgressCaption = new System.Windows.Forms.Label();
        archivePiecesDone = new System.Windows.Forms.Label();
        archiveSlash = new System.Windows.Forms.Label();
        archivePiecesTotal = new System.Windows.Forms.Label();
        filesCaption = new System.Windows.Forms.Label();
        filesDone = new System.Windows.Forms.Label();
        filesSlash = new System.Windows.Forms.Label();
        filesTotal = new System.Windows.Forms.Label();
        processedCaption = new System.Windows.Forms.Label();
        bytesDone = new System.Windows.Forms.Label();
        bytesSlash = new System.Windows.Forms.Label();
        bytesTotal = new System.Windows.Forms.Label();
        speedCaption = new System.Windows.Forms.Label();
        speedValue = new System.Windows.Forms.Label();
        fileProgressBar = new System.Windows.Forms.ProgressBar();
        totalProgressBar = new Mash.GUI.MNXArchiver.PercentageProgressBar();
        buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
        cancelButton = new System.Windows.Forms.Button();
        progressLayout.SuspendLayout();
        buttonPanel.SuspendLayout();
        SuspendLayout();
        progressLayout.Name = "progressLayout";
        progressLayout.Dock = System.Windows.Forms.DockStyle.Fill;
        progressLayout.Padding = new System.Windows.Forms.Padding(16);
        progressLayout.ColumnCount = 8;
        progressLayout.RowCount = 11;
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
        progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
        progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        // archiveCaption
        archiveCaption.Name = "archiveCaption";
        archiveCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        archiveCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        archiveCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        archiveCaption.UseMnemonic = false;
        archiveCaption.Text = "Archive:";
        progressLayout.Controls.Add(archiveCaption, 0, 0);
        // archivePathLabel
        archivePathLabel.Name = "archivePathLabel";
        archivePathLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        archivePathLabel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        archivePathLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        archivePathLabel.UseMnemonic = false;
        archivePathLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        archivePathLabel.AutoEllipsis = true;
        archivePathLabel.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        archivePathLabel.Text = "";
        progressLayout.Controls.Add(archivePathLabel, 1, 0);
        progressLayout.SetColumnSpan(archivePathLabel, 7);
        // settingsCaption
        settingsCaption.Name = "settingsCaption";
        settingsCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        settingsCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        settingsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        settingsCaption.UseMnemonic = false;
        settingsCaption.Text = "Compression:";
        progressLayout.Controls.Add(settingsCaption, 0, 1);
        // codecValue
        codecValue.Name = "codecValue";
        codecValue.Dock = System.Windows.Forms.DockStyle.Fill;
        codecValue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        codecValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        codecValue.UseMnemonic = false;
        codecValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        codecValue.AutoEllipsis = true;
        codecValue.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        codecValue.Text = "—";
        progressLayout.Controls.Add(codecValue, 1, 1);
        progressLayout.SetColumnSpan(codecValue, 3);
        // encryptedCaption
        encryptedCaption.Name = "encryptedCaption";
        encryptedCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        encryptedCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        encryptedCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        encryptedCaption.UseMnemonic = false;
        encryptedCaption.Text = "Encrypted:";
        progressLayout.Controls.Add(encryptedCaption, 4, 1);
        // encryptedValue
        encryptedValue.Name = "encryptedValue";
        encryptedValue.Dock = System.Windows.Forms.DockStyle.Fill;
        encryptedValue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        encryptedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        encryptedValue.UseMnemonic = false;
        encryptedValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        encryptedValue.AutoEllipsis = true;
        encryptedValue.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        encryptedValue.Text = "—";
        progressLayout.Controls.Add(encryptedValue, 5, 1);
        progressLayout.SetColumnSpan(encryptedValue, 3);
        // currentFileCaption
        currentFileCaption.Name = "currentFileCaption";
        currentFileCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        currentFileCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        currentFileCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        currentFileCaption.UseMnemonic = false;
        currentFileCaption.Text = "Current file:";
        progressLayout.Controls.Add(currentFileCaption, 0, 3);
        // currentFileLabel
        currentFileLabel.Name = "currentFileLabel";
        currentFileLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        currentFileLabel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        currentFileLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        currentFileLabel.UseMnemonic = false;
        currentFileLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        currentFileLabel.AutoEllipsis = true;
        currentFileLabel.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        currentFileLabel.Text = "Preparing…";
        progressLayout.Controls.Add(currentFileLabel, 1, 3);
        progressLayout.SetColumnSpan(currentFileLabel, 7);
        // filePiecesCaption
        filePiecesCaption.Name = "filePiecesCaption";
        filePiecesCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        filePiecesCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        filePiecesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        filePiecesCaption.UseMnemonic = false;
        filePiecesCaption.Text = "File pieces:";
        progressLayout.Controls.Add(filePiecesCaption, 0, 4);
        // filePiecesDone
        filePiecesDone.Name = "filePiecesDone";
        filePiecesDone.Dock = System.Windows.Forms.DockStyle.Fill;
        filePiecesDone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        filePiecesDone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        filePiecesDone.UseMnemonic = false;
        filePiecesDone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        filePiecesDone.AutoEllipsis = true;
        filePiecesDone.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        filePiecesDone.Text = "—";
        progressLayout.Controls.Add(filePiecesDone, 1, 4);
        // fileSlash
        fileSlash.Name = "fileSlash";
        fileSlash.Dock = System.Windows.Forms.DockStyle.Fill;
        fileSlash.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        fileSlash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        fileSlash.UseMnemonic = false;
        fileSlash.Text = "/";
        progressLayout.Controls.Add(fileSlash, 2, 4);
        // filePiecesTotal
        filePiecesTotal.Name = "filePiecesTotal";
        filePiecesTotal.Dock = System.Windows.Forms.DockStyle.Fill;
        filePiecesTotal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        filePiecesTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        filePiecesTotal.UseMnemonic = false;
        filePiecesTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        filePiecesTotal.AutoEllipsis = true;
        filePiecesTotal.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        filePiecesTotal.Text = "—";
        progressLayout.Controls.Add(filePiecesTotal, 3, 4);
        // archiveProgressCaption
        archiveProgressCaption.Name = "archiveProgressCaption";
        archiveProgressCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        archiveProgressCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        archiveProgressCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        archiveProgressCaption.UseMnemonic = false;
        archiveProgressCaption.Text = "Archive progress:";
        progressLayout.Controls.Add(archiveProgressCaption, 0, 7);
        // archivePiecesDone
        archivePiecesDone.Name = "archivePiecesDone";
        archivePiecesDone.Dock = System.Windows.Forms.DockStyle.Fill;
        archivePiecesDone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        archivePiecesDone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        archivePiecesDone.UseMnemonic = false;
        archivePiecesDone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        archivePiecesDone.AutoEllipsis = true;
        archivePiecesDone.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        archivePiecesDone.Text = "—";
        progressLayout.Controls.Add(archivePiecesDone, 1, 7);
        // archiveSlash
        archiveSlash.Name = "archiveSlash";
        archiveSlash.Dock = System.Windows.Forms.DockStyle.Fill;
        archiveSlash.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        archiveSlash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        archiveSlash.UseMnemonic = false;
        archiveSlash.Text = "/";
        progressLayout.Controls.Add(archiveSlash, 2, 7);
        // archivePiecesTotal
        archivePiecesTotal.Name = "archivePiecesTotal";
        archivePiecesTotal.Dock = System.Windows.Forms.DockStyle.Fill;
        archivePiecesTotal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        archivePiecesTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        archivePiecesTotal.UseMnemonic = false;
        archivePiecesTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        archivePiecesTotal.AutoEllipsis = true;
        archivePiecesTotal.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        archivePiecesTotal.Text = "—";
        progressLayout.Controls.Add(archivePiecesTotal, 3, 7);
        // filesCaption
        filesCaption.Name = "filesCaption";
        filesCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        filesCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        filesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        filesCaption.UseMnemonic = false;
        filesCaption.Text = "—  Files:";
        progressLayout.Controls.Add(filesCaption, 4, 7);
        // filesDone
        filesDone.Name = "filesDone";
        filesDone.Dock = System.Windows.Forms.DockStyle.Fill;
        filesDone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        filesDone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        filesDone.UseMnemonic = false;
        filesDone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        filesDone.AutoEllipsis = true;
        filesDone.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        filesDone.Text = "—";
        progressLayout.Controls.Add(filesDone, 5, 7);
        // filesSlash
        filesSlash.Name = "filesSlash";
        filesSlash.Dock = System.Windows.Forms.DockStyle.Fill;
        filesSlash.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        filesSlash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        filesSlash.UseMnemonic = false;
        filesSlash.Text = "/";
        progressLayout.Controls.Add(filesSlash, 6, 7);
        // filesTotal
        filesTotal.Name = "filesTotal";
        filesTotal.Dock = System.Windows.Forms.DockStyle.Fill;
        filesTotal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        filesTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        filesTotal.UseMnemonic = false;
        filesTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        filesTotal.AutoEllipsis = true;
        filesTotal.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        filesTotal.Text = "—";
        progressLayout.Controls.Add(filesTotal, 7, 7);
        // processedCaption
        processedCaption.Name = "processedCaption";
        processedCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        processedCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        processedCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        processedCaption.UseMnemonic = false;
        processedCaption.Text = "Processed:";
        progressLayout.Controls.Add(processedCaption, 0, 8);
        // bytesDone
        bytesDone.Name = "bytesDone";
        bytesDone.Dock = System.Windows.Forms.DockStyle.Fill;
        bytesDone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        bytesDone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        bytesDone.UseMnemonic = false;
        bytesDone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        bytesDone.AutoEllipsis = true;
        bytesDone.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        bytesDone.Text = "—";
        progressLayout.Controls.Add(bytesDone, 1, 8);
        // bytesSlash
        bytesSlash.Name = "bytesSlash";
        bytesSlash.Dock = System.Windows.Forms.DockStyle.Fill;
        bytesSlash.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        bytesSlash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        bytesSlash.UseMnemonic = false;
        bytesSlash.Text = "/";
        progressLayout.Controls.Add(bytesSlash, 2, 8);
        // bytesTotal
        bytesTotal.Name = "bytesTotal";
        bytesTotal.Dock = System.Windows.Forms.DockStyle.Fill;
        bytesTotal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        bytesTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        bytesTotal.UseMnemonic = false;
        bytesTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        bytesTotal.AutoEllipsis = true;
        bytesTotal.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        bytesTotal.Text = "—";
        progressLayout.Controls.Add(bytesTotal, 3, 8);
        // speedCaption
        speedCaption.Name = "speedCaption";
        speedCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        speedCaption.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        speedCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        speedCaption.UseMnemonic = false;
        speedCaption.Text = "—  Speed:";
        progressLayout.Controls.Add(speedCaption, 4, 8);
        // speedValue
        speedValue.Name = "speedValue";
        speedValue.Dock = System.Windows.Forms.DockStyle.Fill;
        speedValue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
        speedValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        speedValue.UseMnemonic = false;
        speedValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        speedValue.AutoEllipsis = true;
        speedValue.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        speedValue.Text = "—";
        progressLayout.Controls.Add(speedValue, 5, 8);
        progressLayout.SetColumnSpan(speedValue, 3);
        fileProgressBar.Name = "fileProgressBar";
        fileProgressBar.Dock = System.Windows.Forms.DockStyle.Fill;
        progressLayout.Controls.Add(fileProgressBar, 0, 5);
        progressLayout.SetColumnSpan(fileProgressBar, 8);
        totalProgressBar.Name = "totalProgressBar";
        totalProgressBar.Dock = System.Windows.Forms.DockStyle.Fill;
        progressLayout.Controls.Add(totalProgressBar, 0, 9);
        progressLayout.SetColumnSpan(totalProgressBar, 8);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        progressLayout.Controls.Add(buttonPanel, 0, 10);
        progressLayout.SetColumnSpan(buttonPanel, 8);
        buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        buttonPanel.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
        cancelButton.Name = "cancelTransfer";
        cancelButton.Size = new System.Drawing.Size(100, 28);
        cancelButton.Text = "Cancel…";
        buttonPanel.Controls.Add(cancelButton);
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(820, 378);
        Controls.Add(progressLayout);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Name = "ProgressForm";
        Text = "MNX Archive Progress";
        buttonPanel.ResumeLayout(false);
        progressLayout.ResumeLayout(false);
        ResumeLayout(false);
        }

    #endregion

    private System.Windows.Forms.TableLayoutPanel progressLayout = null!;
    private System.Windows.Forms.Label archiveCaption = null!;
    private System.Windows.Forms.Label archivePathLabel = null!;
    private System.Windows.Forms.Label settingsCaption = null!;
    private System.Windows.Forms.Label codecValue = null!;
    private System.Windows.Forms.Label encryptedCaption = null!;
    private System.Windows.Forms.Label encryptedValue = null!;
    private System.Windows.Forms.Label currentFileCaption = null!;
    private System.Windows.Forms.Label currentFileLabel = null!;
    private System.Windows.Forms.Label filePiecesCaption = null!;
    private System.Windows.Forms.Label filePiecesDone = null!;
    private System.Windows.Forms.Label fileSlash = null!;
    private System.Windows.Forms.Label filePiecesTotal = null!;
    private System.Windows.Forms.Label archiveProgressCaption = null!;
    private System.Windows.Forms.Label archivePiecesDone = null!;
    private System.Windows.Forms.Label archiveSlash = null!;
    private System.Windows.Forms.Label archivePiecesTotal = null!;
    private System.Windows.Forms.Label filesCaption = null!;
    private System.Windows.Forms.Label filesDone = null!;
    private System.Windows.Forms.Label filesSlash = null!;
    private System.Windows.Forms.Label filesTotal = null!;
    private System.Windows.Forms.Label processedCaption = null!;
    private System.Windows.Forms.Label bytesDone = null!;
    private System.Windows.Forms.Label bytesSlash = null!;
    private System.Windows.Forms.Label bytesTotal = null!;
    private System.Windows.Forms.Label speedCaption = null!;
    private System.Windows.Forms.Label speedValue = null!;
    private System.Windows.Forms.ProgressBar fileProgressBar = null!;
    private Mash.GUI.MNXArchiver.PercentageProgressBar totalProgressBar = null!;
    private System.Windows.Forms.FlowLayoutPanel buttonPanel = null!;
    private System.Windows.Forms.Button cancelButton = null!;
    }
