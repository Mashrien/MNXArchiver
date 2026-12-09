using System.Buffers.Binary;
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Mash.GUI.MNXArchiver.Icons;

string root = Path.GetFullPath(args.Length > 0 ? args[0] : Directory.GetCurrentDirectory());
string iconsDirectory = Path.Combine(root, "src", "Icons");
string[] manifest = System.IO.File.ReadAllLines(Path.Combine(iconsDirectory, "manifest.tsv"));
List<string> names = new List<string>();
using MemoryStream records = new MemoryStream();
Directory.CreateDirectory(Path.Combine(iconsDirectory, "Indexed"));
foreach (string line in manifest) {
    if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#')) {
        continue;
        }
    string[] columns = line.Split('\t');
    string name = columns[0];
    if (names.Contains(name, StringComparer.Ordinal) || name.Any(character => !(char.IsAsciiLetterOrDigit(character) || character == '-'))) {
        throw new InvalidDataException("Invalid or duplicate icon name: " + name);
        }
    string source = Path.Combine(iconsDirectory, "Source", columns[1]);
    string output = Path.Combine(iconsDirectory, "Indexed", name + ".png");
    List<string> command = new List<string> { source, "-trim", "+repage", "-filter", "point", "-resize", "60x60", "-background", "none", "-gravity", "center", "-extent", "64x64" };
    if (columns.Length > 2 && columns[2].Length > 0) {
        command.AddRange(new string[] { "(", Path.Combine(iconsDirectory, "Source", columns[2]), "-trim", "+repage", "-filter", "point", "-resize", "28x28", ")", "-gravity", "southeast", "-compose", "Over", "-composite" });
        }
    if (columns.Length > 3) {
        AddSymbol(command, columns[3]);
        }
    // Binary edge alpha and no dithering preserve crisp outlines. Transparency is
    // one of the sixteen palette entries, rather than an extra seventeenth color.
    // PNG8 explicitly preserves its transparent palette entry. Forcing a four-bit
    // PNG header can discard tRNS in ImageMagick; the binary catalog below always
    // stores precisely four bits per pixel regardless of the editable PNG depth.
    command.AddRange(new string[] { "+antialias", "-channel", "A", "-threshold", "50%", "+channel", "+dither", "-colors", "16", "-depth", "8", "PNG8:" + output });
    RunMagick(command, capturePixels: false);
    byte[] rgba = RunMagick(new string[] { output, "-depth", "8", "RGBA:-" }, capturePixels: true);
    records.Write(PackPixels(rgba));
    names.Add(name);
    }
if (names.Count == 0 || names.Count > IconCatalog.MaximumIcons) {
    throw new InvalidDataException("Icon manifest has an invalid record count.");
    }
byte[] packed = records.ToArray();
byte[] header = new byte[IconCatalog.HeaderBytes];
IconCatalog.Magic.CopyTo(header);
BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(8), 1);
BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(10), IconCatalog.Width);
BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(12), (uint)names.Count);
BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(16), IconCatalog.RecordBytes);
BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(20), (uint)packed.Length);
SHA256.HashData(packed).CopyTo(header, 24);
string catalogPath = Path.Combine(iconsDirectory, "icons.deflate");
using (FileStream output = System.IO.File.Create(catalogPath)) {
    output.Write(header);
    using DeflateStream compressor = new DeflateStream(output, CompressionLevel.SmallestSize);
    compressor.Write(packed);
    }
StringBuilder generated = new StringBuilder("namespace Mash.GUI.MNXArchiver.Icons;\n\n// Generated together with icons.deflate by tools/IconCatalogBuilder.\ninternal static class IconNames {\n    internal static readonly string[] All = new string[] {\n");
foreach (string name in names) {
    generated.Append("        \"").Append(name).Append("\",\n");
    }
generated.Append("        };\n    }\n");
System.IO.File.WriteAllText(Path.Combine(iconsDirectory, "IconNames.cs"), generated.ToString());
Console.WriteLine($"Packed {names.Count} icons: {packed.Length:N0} raw bytes -> {new FileInfo(catalogPath).Length:N0} embedded bytes.");

static byte[] PackPixels(byte[] pixels) {
    if (pixels.Length != IconCatalog.Width * IconCatalog.Width * 4) {
        throw new InvalidDataException("An indexed icon did not decode as 64x64 RGBA.");
        }
    byte[] record = new byte[IconCatalog.RecordBytes];
    Dictionary<uint, int> palette = new Dictionary<uint, int> { [0] = 0 };
    for (int pixel = 0; pixel < IconCatalog.Width * IconCatalog.Width; pixel++) {
        uint color = BinaryPrimitives.ReadUInt32LittleEndian(pixels.AsSpan(pixel * 4, 4));
        if (pixels[pixel * 4 + 3] == 0) {
            color = 0;
            }
        if (!palette.TryGetValue(color, out int paletteIndex)) {
            paletteIndex = palette.Count;
            if (paletteIndex == 16) {
                throw new InvalidDataException("An icon exceeds its sixteen RGBA palette colors.");
                }
            palette.Add(color, paletteIndex);
            BinaryPrimitives.WriteUInt32LittleEndian(record.AsSpan(paletteIndex * 4), color);
            }
        int target = IconCatalog.PaletteBytes + pixel / 2;
        if (pixel % 2 == 0) {
            record[target] = (byte)(paletteIndex << 4);
            }
        else {
            record[target] |= (byte)paletteIndex;
            }
        }
    return record;
    }

static byte[] RunMagick(IEnumerable<string> arguments, bool capturePixels) {
    ProcessStartInfo start = new ProcessStartInfo("magick") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
    start.Environment["MAGICK_THREAD_LIMIT"] = "2";
    foreach (string argument in arguments) {
        start.ArgumentList.Add(argument);
        }
    using Process process = Process.Start(start) ?? throw new IOException("Could not start ImageMagick.");
    using MemoryStream output = new MemoryStream();
    process.StandardOutput.BaseStream.CopyTo(output);
    string error = process.StandardError.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0) {
        throw new IOException("Icon preparation failed: " + error);
        }
    return capturePixels ? output.ToArray() : Array.Empty<byte>();
    }

static void AddSymbol(List<string> command, string symbol) {
    command.Add("+antialias");
    string drawing;
    switch (symbol) {
        case "check":
            drawing = "fill none stroke '#17212b' stroke-width 9 polyline 36,45 44,53 60,33 stroke '#38df45' stroke-width 5 polyline 36,45 44,53 60,33";
            break;
        case "cross":
            drawing = "fill none stroke '#17212b' stroke-width 9 line 38,38 59,59 line 59,38 38,59 stroke '#ff4136' stroke-width 5 line 38,38 59,59 line 59,38 38,59";
            break;
        case "spiral":
            drawing = "fill none stroke '#17212b' stroke-width 8 path 'M 60,40 C 43,24 28,48 43,58 C 55,65 65,49 54,43 C 46,39 41,48 49,51' stroke '#ed2257' stroke-width 4 path 'M 60,40 C 43,24 28,48 43,58 C 55,65 65,49 54,43 C 46,39 41,48 49,51'";
            break;
        case "belt":
            drawing = "fill '#946130' stroke '#17212b' stroke-width 3 rectangle 27,5 38,60 fill '#ffd138' rectangle 25,27 40,39 fill '#946130' rectangle 30,31 35,35";
            break;
        case "info":
            drawing = "fill '#39a9ff' stroke '#17212b' stroke-width 3 circle 47,47 62,47 fill white stroke none circle 47,38 50,38 rectangle 44,44 50,56";
            break;
        case "inward":
            drawing = "fill '#37cd39' stroke '#17212b' stroke-width 2 polygon 3,30 13,30 13,23 27,37 13,51 13,44 3,44 polygon 61,30 51,30 51,23 37,37 51,51 51,44 61,44";
            break;
        case "down":
            drawing = "fill '#37cd39' stroke '#17212b' stroke-width 2 polygon 40,30 52,30 52,43 61,43 46,60 31,43 40,43";
            break;
        case "up":
            drawing = "fill '#37cd39' stroke '#17212b' stroke-width 2 polygon 40,60 52,60 52,47 61,47 46,30 31,47 40,47";
            break;
        case "pdf":
            command.AddRange(new string[] { "-modulate", "100,100,33.3333" });
            drawing = "fill none stroke white stroke-width 3 path 'M 21,44 C 37,15 36,17 30,23 C 23,35 45,52 48,41 C 42,32 17,37 21,44'";
            break;
        default:
            if (symbol.Length == 0) {
                return;
                }
            throw new InvalidDataException("Unknown icon symbol: " + symbol);
        }
    command.AddRange(new string[] { "-draw", drawing });
    }
