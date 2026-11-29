using Mash.GUI.MNXArchiver;
using Mash.GUI.MNXArchiver.Plugins;

internal static class SignatureRangeChecks {
    internal static void Run(string plugins, string scratch) {
        PluginCatalog catalog = PluginCatalog.Discover(plugins);
        NativeArchiveModule module = catalog.Modules.Single(m => m.Format.Id == "xbox.scarlett");
        CheckDescriptor(module.Format);
        Directory.CreateDirectory(scratch);
        string source = Directory.CreateDirectory(Path.Combine(scratch, "source")).FullName;
        Directory.CreateDirectory(Path.Combine(source, "empty"));
        File.WriteAllText(Path.Combine(source, "member.txt"), "data");
        foreach (string extension in module.Format.Extensions) {
            string path = Path.Combine(scratch, "archive" + extension);
            OpenedModuleArchive created = OpenedModuleArchive.Create(module, path, [source], true);
            string renamed = Path.ChangeExtension(path, ".unknown");
            File.Copy(path, renamed, true);
            PluginMatch match = catalog.Match(renamed) ?? throw new Exception("Missing signature: " + extension);
            OpenedModuleArchive archive = OpenedModuleArchive.Open(match, renamed);
            if (archive.FormatVersion != created.FormatVersion || !archive.Supports(PluginActions.Add)) {
                throw new Exception("The format version or per-archive actions were lost.");
                }
            Guid folder = archive.Browser.Children(Guid.Empty).Single().Id;
            Guid empty = archive.Browser.Children(folder).Single(entry => entry.Name == "empty").Id;
            string output = Directory.CreateDirectory(Path.Combine(scratch, extension.TrimStart('.'))).FullName;
            archive.PlanExtraction([empty], output, false).Extract(false);
            if (!Directory.Exists(Path.Combine(output, "empty"))) {
                throw new Exception("Failed to extract an explicit empty directory.");
                }
            archive = archive.Delete([empty]);
            if (archive.Browser.Children(folder).Any(entry => entry.Name == "empty")) {
                throw new Exception("Failed to delete the selected empty directory.");
                }
            }
        byte[] probe = new byte[520];
        "msft-xvd"u8.CopyTo(probe.AsSpan(511));
        if (module.Match(probe) != null || module.Match(probe.AsSpan(0, 512)) != null) {
            throw new Exception("An offset or short-header mismatch was accepted.");
            }
        Console.WriteLine("PASS: legacy and explicit signature ranges, renamed files, creation, archive actions and directory records.");
        }

    private static void CheckDescriptor(PluginFormat actual) {
        PluginFormatVersion version = actual.Versions.Single(v => v.MagicFlags == MagicFlags.ExplicitRange);
        foreach (PluginFormatVersion invalid in new[] {
            version with { MagicFlags = (MagicFlags)2 }, version with { MagicFlags = MagicFlags.None },
            version with { MagicSize = 1 }, version with { MagicOffset = -1 }, version with { MagicOffset = 4097 }
            }) {
            try {
                PluginDescriptorValidation.Validate(actual with { Versions = [invalid], CurrentVersion = invalid.Version });
                }
            catch (InvalidDataException) { continue; }
            throw new Exception("Invalid signature range was accepted.");
            }
        }
    }
