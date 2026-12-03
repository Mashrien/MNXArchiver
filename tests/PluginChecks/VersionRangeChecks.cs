using Mash.GUI.MNXArchiver.Plugins;

internal static class VersionRangeChecks {
    internal static void Run() {
        foreach (string release in new string[] { "1.0.0", "1.0.999", "2.0.0", "2.0.999" }) {
            PluginDescriptorValidation.ValidateReleaseRanges(release, "2.0.0", "3.0.999");
            }
        foreach (string release in new string[] { "0.9.999", "2.1.0", "3.0.0" }) {
            Reject(release, "2.0.0", "3.0.999");
            }
        Reject("2.0.0", "3.1.0", "3.1.999");
        Reject("2.0.0", "2.0.0", "2.1.999");
        if (PluginProtocol.AbiVersion != 1 || PluginProtocol.HostVersion != "3.0.0") {
            throw new InvalidOperationException("Expected host 3.0.0 with unchanged native ABI 1.");
            }
        Console.WriteLine("PASS: host 3.0.0 accepts plugin 1.0.0 through 2.0.999 and rejects incompatible plugin/host ranges; ABI 1 unchanged.");
        }

    private static void Reject(string release, string minimumHost, string maximumHost) {
        try {
            PluginDescriptorValidation.ValidateReleaseRanges(release, minimumHost, maximumHost);
            }
        catch (NotSupportedException) {
            return;
            }
        throw new InvalidOperationException($"Accepted unsupported release/host range: {release}, {minimumHost}–{maximumHost}.");
        }
    }
