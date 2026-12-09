using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;

namespace Mash.GUI.MNXArchiver.Icons;

/// <summary>One bounded startup decompression; fixed-size palette/index records stay in memory.</summary>
public sealed class IconCatalog {
    public const int Width = 64;
    internal const int PaletteBytes = 16 * 4;
    internal const int RecordBytes = PaletteBytes + Width * Width / 2;
    internal const int HeaderBytes = 56;
    internal const int MaximumIcons = 1024;
    internal static ReadOnlySpan<byte> Magic => "MNXICN1\0"u8;
    private const string ResourceName = "Mash.GUI.MNXArchiver.Icons.Catalog";
    private static readonly Lazy<IconCatalog> Shared = new Lazy<IconCatalog>(ReadEmbedded);
    private readonly byte[] _records;
    private readonly Dictionary<string, int> _indices;
    private readonly Dictionary<string, byte[]> _rgba = new Dictionary<string, byte[]>(StringComparer.Ordinal);
    private readonly object _cacheLock = new object();

    public static IconCatalog Application => Shared.Value;
    public static IReadOnlyList<string> Names => IconNames.All;
    internal int Count => _indices.Count;

    private IconCatalog(byte[] records, IReadOnlyList<string> names) {
        _records = records;
        _indices = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int index = 0; index < names.Count; index++) {
            if (string.IsNullOrWhiteSpace(names[index]) || !_indices.TryAdd(names[index], index)) {
                throw new InvalidDataException("The icon catalog contains a missing or duplicate name.");
                }
            }
        }

    private static IconCatalog ReadEmbedded() {
        using Stream resource = typeof(IconCatalog).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("The embedded MNX icon catalog is missing.");
        return Read(resource, IconNames.All);
        }

    internal static IconCatalog Read(Stream input, IReadOnlyList<string> names) {
        byte[] header = new byte[HeaderBytes];
        input.ReadExactly(header);
        if (!header.AsSpan(0, 8).SequenceEqual(Magic) || BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(8)) != 1) {
            throw new InvalidDataException("Unsupported MNX icon catalog header.");
            }
        uint count = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(12));
        uint recordBytes = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(16));
        uint decodedBytes = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(20));
        if (BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(10)) != Width || count == 0 || count > MaximumIcons ||
            count != names.Count || recordBytes != RecordBytes || decodedBytes != count * RecordBytes) {
            throw new InvalidDataException("Invalid MNX icon catalog dimensions, count or decoded length.");
            }
        byte[] records = new byte[checked((int)decodedBytes)];
        using (DeflateStream inflater = new DeflateStream(input, CompressionMode.Decompress, leaveOpen: true)) {
            inflater.ReadExactly(records);
            if (inflater.ReadByte() != -1) {
                throw new InvalidDataException("The icon catalog expands beyond its declared size.");
                }
            }
        byte[] digest = SHA256.HashData(records);
        if (!CryptographicOperations.FixedTimeEquals(digest, header.AsSpan(24, 32))) {
            throw new InvalidDataException("The icon catalog checksum does not match.");
            }
        return new IconCatalog(records, names);
        }

    public bool Contains(string name) {
        return _indices.ContainsKey(name);
        }

    /// <summary>Borrow immutable RGBA pixels. The catalog owns the cached buffer.</summary>
    public byte[] GetRgba(string name) {
        lock (_cacheLock) {
            if (_rgba.TryGetValue(name, out byte[]? pixels)) {
                return pixels;
                }
            if (!_indices.TryGetValue(name, out int index)) {
                throw new ArgumentException("Unknown MNX icon: " + name, nameof(name));
                }
            int recordOffset = checked(index * RecordBytes);
            pixels = new byte[Width * Width * 4];
            for (int pixel = 0; pixel < Width * Width; pixel++) {
                byte packed = _records[recordOffset + PaletteBytes + pixel / 2];
                int paletteIndex = pixel % 2 == 0 ? packed >> 4 : packed & 15;
                int paletteOffset = recordOffset + paletteIndex * 4;
                _records.AsSpan(paletteOffset, 4).CopyTo(pixels.AsSpan(pixel * 4, 4));
                }
            _rgba.Add(name, pixels);
            return pixels;
            }
        }

    /// <summary>Copy/resample into native bitmap order without PNG encoding or decoder calls.</summary>
    public byte[] GetBgra(string name, int size) {
        if (size < 1 || size > 256) {
            throw new ArgumentOutOfRangeException(nameof(size));
            }
        byte[] source = GetRgba(name);
        byte[] pixels = new byte[size * size * 4];
        for (int y = 0; y < size; y++) {
            int sourceY = y * Width / size;
            for (int x = 0; x < size; x++) {
                int sourceOffset = (sourceY * Width + x * Width / size) * 4;
                int targetOffset = (y * size + x) * 4;
                pixels[targetOffset] = source[sourceOffset + 2];
                pixels[targetOffset + 1] = source[sourceOffset + 1];
                pixels[targetOffset + 2] = source[sourceOffset];
                pixels[targetOffset + 3] = source[sourceOffset + 3];
                }
            }
        return pixels;
        }
    }
