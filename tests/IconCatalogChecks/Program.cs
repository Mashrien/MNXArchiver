using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using Mash.GUI.MNXArchiver.Icons;

string sourceRoot = args.Length > 0 ? Path.GetFullPath(args[0]) : Directory.GetCurrentDirectory();
string catalogPath = Path.Combine(sourceRoot, "src", "Icons", "icons.deflate");
if (!System.IO.File.Exists(catalogPath)) {
    throw new InvalidDataException("The application must supply its compressed indexed icon catalog.");
    }
using FileStream resource = System.IO.File.OpenRead(catalogPath);
IconCatalog application = IconCatalog.Read(resource, IconNames.All);
FileTypeChecks.Run(application);
Require(application.Count == IconNames.All.Length && application.Count >= 60, "Every selected semantic icon must be packed.");
foreach (string name in IconNames.All) {
    byte[] pixels = application.GetRgba(name);
    Require(pixels.Length == 64 * 64 * 4 && ReferenceEquals(pixels, application.GetRgba(name)), "RGBA pixels must be cached at 64x64: " + name);
    Require(pixels[3] == 0, "The icon canvas must retain its transparent corner: " + name);
    HashSet<uint> colors = new HashSet<uint>();
    for (int pixel = 0; pixel < 64 * 64; pixel++) {
        colors.Add(BinaryPrimitives.ReadUInt32LittleEndian(pixels.AsSpan(pixel * 4, 4)));
        }
    Require(colors.Count <= 16, "Packed icon exceeds sixteen RGBA colors: " + name);
    Require(application.GetBgra(name, 16).Length == 16 * 16 * 4, "Native bitmap output has the wrong size.");
    }

byte[] records = new byte[IconCatalog.RecordBytes];
records[4] = 10;
records[5] = 20;
records[6] = 30;
records[7] = 171;
records[IconCatalog.PaletteBytes] = 0x10;
byte[] fixture = Pack(records, 1);
IconCatalog catalog = IconCatalog.Read(new MemoryStream(fixture), new string[] { "sample" });
Require(catalog.GetRgba("sample").AsSpan(0, 8).SequenceEqual(new byte[] { 10, 20, 30, 171, 0, 0, 0, 0 }), "High/low nibble order and palette alpha did not round trip.");
Require(catalog.GetBgra("sample", 64).AsSpan(0, 4).SequenceEqual(new byte[] { 30, 20, 10, 171 }), "Native channel order is incorrect.");
byte[] bad = (byte[])fixture.Clone();
bad[0] ^= 1;
Reject(bad, "bad magic");
bad = (byte[])fixture.Clone();
BinaryPrimitives.WriteUInt32LittleEndian(bad.AsSpan(12), 0xFFFFFFFF);
Reject(bad, "unbounded count");
bad = (byte[])fixture.Clone();
bad[24] ^= 1;
Reject(bad, "checksum mismatch");
Reject(fixture.AsSpan(0, fixture.Length / 2).ToArray(), "truncated stream");
Reject(Pack(new byte[IconCatalog.RecordBytes + 1], 1), "extra decompressed data");
Reject(Pack(new byte[IconCatalog.RecordBytes - 1], 1), "short decompressed data");
Console.WriteLine($"PASS: {application.Count} indexed icons, cached pixels, alpha, channel order, bounded decompression and corrupt catalog rejection.");

static byte[] Pack(byte[] records, uint count) {
    byte[] header = new byte[IconCatalog.HeaderBytes];
    IconCatalog.Magic.CopyTo(header);
    BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(8), 1);
    BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(10), 64);
    BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(12), count);
    BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(16), IconCatalog.RecordBytes);
    BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(20), count * IconCatalog.RecordBytes);
    SHA256.HashData(records).CopyTo(header, 24);
    using MemoryStream output = new MemoryStream();
    output.Write(header);
    using (DeflateStream compression = new DeflateStream(output, CompressionLevel.SmallestSize, true)) {
        compression.Write(records);
        }
    return output.ToArray();
    }

static void Reject(byte[] bytes, string reason) {
    try {
        IconCatalog.Read(new MemoryStream(bytes), new string[] { "sample" });
        }
    catch (Exception error) when (error is InvalidDataException || error is IOException) {
        return;
        }
    throw new Exception("The catalog accepted " + reason);
    }

static void Require(bool condition, string message) {
    if (!condition) {
        throw new Exception(message);
        }
    }
