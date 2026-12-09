namespace Mash.GUI.MNXArchiver;

public sealed partial class MainForm {
    // Also runs in the Windows designer: images come from the same packed catalog,
    // without duplicating PNGs in the form's .resx resource.
    private void ConfigureActionIcons() {
        SetActionIcon(newArchiveMenuItem, newArchiveButton, "new");
        SetActionIcon(openArchiveMenuItem, openArchiveButton, "open");
        SetActionIcon(addFilesMenuItem, addFilesButton, "add");
        SetActionIcon(extractMenuItem, extractButton, "extract");
        SetActionIcon(deleteMenuItem, deleteButton, "delete");
        SetActionIcon(verifyMenuItem, verifyButton, "test");
        SetActionIcon(compactMenuItem, compactButton, "compact");
        SetActionIcon(propertiesMenuItem, propertiesButton, "info");
        resumeMenuItem.Image = ReadIcon("resume", 16);
        optionsMenuItem.Image = ReadIcon("options", 16);
        closeArchiveMenuItem.Image = ReadIcon("close", 16);
        exitMenuItem.Image = ReadIcon("quit", 16);
        aboutMenuItem.Image = ReadIcon("about", 16);
        openPluginsDirectoryMenuItem.Image = ReadIcon("open-plugins", 16);
        extractContextMenuItem.Image = ReadIcon("extract", 16);
        previewContextMenuItem.Image = ReadIcon("search", 16);
        deleteContextMenuItem.Image = ReadIcon("delete", 16);
        propertiesContextMenuItem.Image = ReadIcon("info", 16);
        rootButton.Image = ReadIcon("home", 24);
        upButton.Image = ReadIcon("up", 24);
        }

    private void SetActionIcon(ToolStripMenuItem menu, ToolStripButton button, string name) {
        menu.Image = ReadIcon(name, 16);
        button.Image = ReadIcon(name, 32);
        }
    }
