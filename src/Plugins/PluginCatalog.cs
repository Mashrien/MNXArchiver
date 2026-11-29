using Mash.GUI.MNXArchiver.Diagnostics;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;

namespace Mash.GUI.MNXArchiver.Plugins;

/// <summary>Discovers native extensions and routes archives and previews to their providers.</summary>
internal sealed class PluginCatalog {
    private static readonly Lazy<PluginCatalog> _installed = new(DiscoverInstalled);
    internal static PluginCatalog Installed => _installed.Value;
    internal IReadOnlyList<NativeArchiveModule> Modules { get; }
    internal IReadOnlyList<NativeImageProvider> ImageProviders { get; }
    internal IReadOnlyList<NativeVideoProvider> VideoProviders { get; }
    internal IReadOnlyList<string> Issues { get; }
    internal string DirectoryPath { get; }
    private readonly int _headerLength;

    private PluginCatalog(string directory, List<NativeArchiveModule> modules, List<NativeImageProvider> imageProviders,
        List<NativeVideoProvider> videoProviders, List<string> issues) {
        DirectoryPath = directory;
        Modules = modules.AsReadOnly();
        ImageProviders = imageProviders.AsReadOnly();
        VideoProviders = videoProviders.AsReadOnly();
        Issues = issues.AsReadOnly();
        _headerLength = Math.Max(4, modules.Select(module => module.SignatureLength).DefaultIfEmpty().Max());
        }

    private static PluginCatalog DiscoverInstalled() {
        string? root = OperatingSystem.IsWindows()
            ? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
            : Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        // An empty or relative XDG_CONFIG_HOME is ignored. Never discover
        // executable modules relative to the archive or process working directory.
        if (string.IsNullOrEmpty(root) || !Path.IsPathFullyQualified(root)) {
            string profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!Path.IsPathFullyQualified(profile)) {
                return new PluginCatalog("(unavailable)", [], [], [], ["No absolute per-user module directory is available."]);
                }
            root = Path.Combine(profile, ".config");
            }
        string userDirectory = Path.Combine(root, "mnxarchiver", "plugins");
        return Discover(userDirectory, OperatingSystem.IsLinux() ? "/usr/lib/mnxarchiver/plugins" : null);
        }

    internal static PluginCatalog Discover(string directory, string? systemDirectory = null) {
        directory = Path.GetFullPath(directory);
        List<NativeArchiveModule> modules = new List<NativeArchiveModule>();
        List<NativeImageProvider> imageProviders = new List<NativeImageProvider>();
        List<NativeVideoProvider> videoProviders = new List<NativeVideoProvider>();
        List<string> issues = new List<string>();
        try {
            // A user's copy takes precedence over the packaged module of the same name.
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string? searchDirectory in new[] { directory, systemDirectory }) {
                if (searchDirectory == null || !Directory.Exists(searchDirectory)) {
                    continue;
                    }
                foreach (string path in ExtensionFiles(searchDirectory)) {
                    if (!names.Add(Path.GetFileName(path))) {
                        continue;
                        }
                    try {
                        LoadExtension(path, modules, imageProviders, videoProviders);
                        DebugLog.Write("Plugin loaded: " + Path.GetFileName(path), LogType.Init | LogType.Parse);
                        }
                    catch (Exception error) {
                        DebugLog.Exception("Plugin rejected: " + Path.GetFileName(path), error, LogType.Warning | LogType.Parse);
                        issues.Add(Path.GetFileName(path) + ": " + error.Message);
                        }
                    }
                }
            }
        catch (Exception error) {
            issues.Add(error.Message);
            }
        DebugLog.Write($"Plugin discovery completed: {modules.Count} archive, {imageProviders.Count} image, {videoProviders.Count} video, {issues.Count} rejected.", LogType.Init);
        return new PluginCatalog(directory, modules, imageProviders, videoProviders, issues);
        }

    private static IEnumerable<string> ExtensionFiles(string directory) {
        string nativeSuffix = OperatingSystem.IsWindows() ? ".dll" : ".so";
        return Directory.EnumerateFiles(directory)
            .Where(path => IsMnxPlugin(path) || Path.GetExtension(path).Equals(nativeSuffix, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(IsMnxPlugin)
            .ThenBy(path => path, StringComparer.Ordinal);
        }

    private static bool IsMnxPlugin(string path) {
        return Path.GetExtension(path).Equals(".mnxp", StringComparison.OrdinalIgnoreCase);
        }

    private static void LoadExtension(string path, List<NativeArchiveModule> modules, List<NativeImageProvider> imageProviders,
        List<NativeVideoProvider> videoProviders) {
        PluginLibrary library = new PluginLibrary(path, IsWindowsExecutablePlugin(path));
        if (library.TryGetExport("mnx_image_provider_abi_version", out nint versionExport)) {
            AddImageProvider(path, library, versionExport, imageProviders);
            return;
            }

        if (library.TryGetExport("mnx_video_provider_abi_version", out nint videoVersion)) {
            AddVideoProvider(path, library, videoVersion, videoProviders);
            return;
            }

        NativeArchiveModule module = new NativeArchiveModule(path, library);
        if (modules.Any(existing => existing.Format.Id == module.Format.Id)) {
            throw new InvalidDataException("A module with the same ID is already installed.");
            }
        modules.Add(module);
        }

    private static void AddImageProvider(string path, PluginLibrary library, nint versionExport, List<NativeImageProvider> providers) {
        NativeImageProvider provider = new NativeImageProvider(path, library, versionExport);
        foreach (NativeImageProvider existing in providers) {
            if (existing.Description.Id == provider.Description.Id) {
                throw new InvalidDataException("An image provider with the same ID is already installed.");
                }
            if (existing.Description.Extensions.Intersect(provider.Description.Extensions, StringComparer.OrdinalIgnoreCase).Any()) {
                throw new InvalidDataException("An installed image provider already handles one of these extensions.");
                }
            }
        providers.Add(provider);
        }

    internal NativeImageProvider? ImageProviderFor(string fileName) {
        string extension = Path.GetExtension(fileName);
        return ImageProviders.FirstOrDefault(provider =>
            provider.Description.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase));
        }

    private static void AddVideoProvider(string path, PluginLibrary library, nint versionExport, List<NativeVideoProvider> providers) {
        NativeVideoProvider provider = new NativeVideoProvider(path, library, versionExport);
        foreach (NativeVideoProvider existing in providers) {
            if (existing.Description.Id == provider.Description.Id) {
                throw new InvalidDataException("A video provider with the same ID is already installed.");
                }
            if (existing.Description.Extensions.Intersect(provider.Description.Extensions, StringComparer.OrdinalIgnoreCase).Any()) {
                throw new InvalidDataException("An installed video provider already handles one of these extensions.");
                }
            }
        providers.Add(provider);
        }

    internal NativeVideoProvider? VideoProviderFor(string fileName) {
        string extension = Path.GetExtension(fileName);
        return VideoProviders.FirstOrDefault(provider =>
            provider.Description.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase));
        }

    internal string AboutSummary() {
        List<string> lines = new() { $"Archive modules loaded: {Modules.Count}" };
        foreach (NativeArchiveModule module in Modules) {
            PluginFormat format = module.Format;
            string extensions = string.Join(", ", format.Extensions);
            string versions = string.Join(", ", format.Versions.Select(version => version.Version));
            lines.Add($"  {format.Name} {format.Version} ({module.LibraryName}) — {extensions}, format {versions}");
            }
        lines.Add("");
        lines.Add($"Image providers loaded: {ImageProviders.Count}");
        foreach (NativeImageProvider provider in ImageProviders) {
            ImageProviderDescription description = provider.Description;
            string extensions = string.Join(", ", description.Extensions);
            lines.Add($"  {description.Name} {description.Version} ({provider.LibraryName}) — {extensions}");
            }
        lines.Add("");
        lines.Add($"Video providers loaded: {VideoProviders.Count}");
        foreach (NativeVideoProvider provider in VideoProviders) {
            VideoProviderDescription description = provider.Description;
            string extensions = string.Join(", ", description.Extensions);
            lines.Add($"  {description.Name} {description.Version} ({provider.LibraryName}) — {extensions}");
            }
        if (Issues.Count > 0) {
            lines.Add("");
            lines.Add("Module discovery issues:");
            foreach (string issue in Issues) {
                lines.Add("  " + issue);
                }
            }
        lines.Add("");
        lines.Add("Plugins directory: " + DirectoryPath);
        lines.Add("Restart MNXArchiver after adding or removing modules.");
        return string.Join(Environment.NewLine, lines);
        }

    internal void OpenDirectory() {
        if (!Path.IsPathFullyQualified(DirectoryPath)) {
            throw new IOException("No per-user plugins directory is available.");
            }
        Directory.CreateDirectory(DirectoryPath);
        using Process? opener = Process.Start(new ProcessStartInfo(DirectoryPath) { UseShellExecute = true });
        }

    private static bool IsWindowsExecutablePlugin(string path) {
        FileAttributes attributes = File.GetAttributes(path);
        if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0) {
            throw new InvalidDataException("Plugin libraries must be regular files.");
            }

        if (new FileInfo(path).Length < 20) {
            throw new InvalidDataException("Plugin library header is too short.");
            }

        using FileStream stream = File.OpenRead(path);
        Architecture architecture = RuntimeInformation.ProcessArchitecture;
        if (OperatingSystem.IsWindows()) {
            using PEReader reader = new(stream);
            Machine machine = architecture switch {
                Architecture.X64 => Machine.Amd64,
                Architecture.Arm64 => Machine.Arm64,
                Architecture.X86 => Machine.I386,
                _ => Machine.Unknown,
                };
            if (reader.PEHeaders.PEHeader is null || reader.HasMetadata
                || machine == Machine.Unknown || reader.PEHeaders.CoffHeader.Machine != machine) {
                throw new InvalidDataException("Expected a native plugin for this process architecture.");
                }
            if ((reader.PEHeaders.CoffHeader.Characteristics & Characteristics.Dll) != 0) {
                return false;
                }
            if (!IsMnxPlugin(path) || machine != Machine.Amd64) {
                throw new InvalidDataException("Executable plugins require a native Windows x64 .mnxp file.");
                }
            return true;
            }

        Span<byte> header = stackalloc byte[20];
        stream.ReadExactly(header);
        ushort elfMachine = architecture switch {
            Architecture.X64 => 62,
            Architecture.Arm64 => 183,
            Architecture.X86 => 3,
            Architecture.Arm => 40,
            _ => 0,
            };
        if (!header.StartsWith(new byte[] { 0x7f, 0x45, 0x4c, 0x46 }) || header[4] != (IntPtr.Size == 8 ? 2 : 1)
            || header[5] != 1 || header[6] != 1 || BinaryPrimitives.ReadUInt16LittleEndian(header[16..]) != 3
            || elfMachine == 0 || BinaryPrimitives.ReadUInt16LittleEndian(header[18..]) != elfMachine) {
            throw new InvalidDataException("Expected a native ELF shared library for this process architecture.");
            }
        return false;
        }

    private bool ClaimsExtension(string path) {
        string extension = Path.GetExtension(path);
        return extension.Equals(".rpa", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".rar", StringComparison.OrdinalIgnoreCase)
            || Modules.Any(module => module.Format.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase));
        }

    internal bool LooksLikeArchive(string path) {
        return !Directory.Exists(path)
            && (ClaimsExtension(path) || (Modules.Count > 0 && FindSignature(path, out _) is not null));
        }

    internal PluginMatch? Match(string path) {
        PluginMatch? result = FindSignature(path, out bool builtIn);
        if (!builtIn && result is null && ClaimsExtension(path)) {
            string details = Issues.Count == 0 ? "" : "\n\n" + string.Join("\n", Issues.Take(5));
            throw new NotSupportedException("No compatible plugin recognizes this archive's header/version. Plugin directory: " + DirectoryPath + details);
            }
        return result;
        }

    private PluginMatch? FindSignature(string path, out bool builtIn) {
        builtIn = false;
        if (!File.Exists(path) || new FileInfo(path).Length == 0) {
            return null;
            }
        Span<byte> header = stackalloc byte[_headerLength];
        int length;
        using (FileStream input = File.OpenRead(path)) {
            length = input.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
            }

        // MNX retains ownership even when someone renames a built-in archive.
        builtIn = header[..length].StartsWith("MNX"u8);
        if (builtIn) {
            return null;
            }

        PluginMatch? best = null;
        bool ambiguous = false;
        foreach (NativeArchiveModule module in Modules) {
            PluginMatch? match = module.Match(header[..length]);
            if (match is null) {
                continue;
                }
            if (best is null || match.SignatureLength > best.SignatureLength) {
                best = match;
                ambiguous = false;
                }
            else if (match.SignatureLength == best.SignatureLength) {
                ambiguous = true;
                }
            }
        if (ambiguous) {
            throw new InvalidDataException("More than one installed plugin claims this archive signature.");
            }
        return best;
        }
    }
