using Mash.GUI.MNXArchiver.Icons;

internal static class FileTypeChecks {
    internal static void Run(IconCatalog catalog) {
        Dictionary<string, string> cases = new Dictionary<string, string> {
            ["ひらがな.PNG"] = "image-static", ["animation.GIF"] = "image-animated",
            ["document.PDF"] = "adobe-pdf", ["layers.psd"] = "adobe-psd", ["artwork.ai"] = "adobe-other",
            ["music.MP3"] = "audio-lossy", ["music.FLAC"] = "audio-lossless",
            ["notes.txt"] = "text-plain", ["README"] = "text-plain", ["LICENSE"] = "text-plain",
            ["notes.NFO"] = "text-markup", ["analysis.RMD"] = "text-markup", ["help.3pm"] = "text-markup",
            ["manual.DOCX"] = "text-office", ["slides.PPTX"] = "text-office",
            ["Makefile"] = "source-script", ["Containerfile"] = "source-script", ["CMakeLists.txt"] = "source-compiled",
            ["application.CS"] = "source-dotnet", ["header.HPP"] = "source-compiled", ["code.mm"] = "source-compiled",
            ["script.PL"] = "source-script", ["story.RPY"] = "source-script", ["setup.VBS"] = "source-script",
            ["view.CSHTML"] = "source-web-markup", ["image.SVG"] = "source-web-markup",
            ["site.SCSS"] = "source-web-style", ["app.TS"] = "source-web-script", ["app.MTS"] = "source-web-script",
            ["settings.YAML"] = "file-config", ["query.SQL"] = "source-script",
            ["libexample.SO.1.2"] = "library-linux", ["library.DLL"] = "library-windows",
            ["setup.EXE"] = "executable-windows", ["program.ELF"] = "executable-linux",
            ["software.DEB"] = "package-deb", ["software.RPM"] = "package-rpm", ["software.MSI"] = "package-msi",
            ["software.AppImage"] = "package-appimage", ["android.apk"] = "package-other",
            ["archive.MNX"] = "archive-mnx", ["archive.ZIP"] = "archive-zip", ["archive.RAR"] = "archive-rar",
            ["archive.CAB"] = "archive-cab", ["game.RPA"] = "archive-other", ["install.WIM"] = "archive-other",
            ["disc.ISO"] = "disk-optical", ["disc.NRG"] = "disk-proprietary", ["system.DMG"] = "disk-apple",
            ["windows.VHD"] = "disk-virtual", ["machine.QCOW2"] = "disk-virtual", ["floppy.ADF"] = "disk-retro",
            ["linux.EXT4"] = "disk-filesystem", ["unknown.BIN"] = "file-binary", ["unknown.RAW"] = "file-binary",
            ["unknown.VCD"] = "file-binary", ["notes.MDX"] = "text-markup", ["subtitle.SUB"] = "text-plain",
            ["movie.VOB"] = "video-dvd", ["unknown.abcdef"] = "file", ["noextension"] = "file"
            };
        foreach (KeyValuePair<string, string> example in cases) {
            string actual = FileTypeIcons.Classify(example.Key, false, videoSupported: true);
            if (actual != example.Value || !catalog.Contains(actual)) {
                throw new Exception("Wrong file icon for " + example.Key + ": " + actual + ", expected " + example.Value);
                }
            }
        if (FileTypeIcons.Classify("movie.MP4", false, true) != "video-supported" ||
            FileTypeIcons.Classify("movie.mp4", false, false) != "video-unsupported" ||
            FileTypeIcons.Classify("transport.M2TS", false, true) != "video-supported" ||
            FileTypeIcons.Classify("folder.pdf", true, true) != "folder") {
            throw new Exception("Directories and available preview providers must control the appropriate icon categories.");
            }
        Console.WriteLine($"PASS: {cases.Count + 4} filename, Unicode, basename, collision and provider icon cases.");
        }
    }
