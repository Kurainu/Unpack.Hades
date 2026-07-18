using Unpack.Hades.Entries;
using K4os.Compression.LZ4;
using System.Buffers;
using System.Collections.Generic;
using System.IO;

namespace Unpack.Hades.PKG
{
    public class PKGReader
    {
        private const int MaxDecompressedSize = 0x2000000;

        public PKGFile Parse(string filepath)
        {
            using BinaryReader reader = new(File.OpenRead(filepath));

            PKGFile pkg = new PKGFile()
            {
                Header = new PKGHeader(),
                TexturesEntries = new List<TextureEntry>()
            };

            pkg.Header.CompressionAlg = reader.ReadByte();
            pkg.Header.Zero = reader.ReadBytes(2);
            pkg.Header.PKGVersion = reader.ReadByte();

            pkg.Manifest = ParseManifest(filepath + "_manifest");

            pkg.CompressedFlag = reader.ReadByte();
            pkg.CompressedSize = reader.ReadInt32(ByteOrder.BigEndian);
            byte[] compressed = reader.ReadBytes(pkg.CompressedSize);

            byte[] chunk = ArrayPool<byte>.Shared.Rent(MaxDecompressedSize);
            try
            {
                int length = LZ4Codec.Decode(compressed, chunk);
                if (length < 0)
                    throw new InvalidDataException("LZ4 decompression failed.");

                using BinaryReader data = new(new MemoryStream(chunk, 0, length));
                while (data.BaseStream.Position != length)
                {
                    int entryType = data.ReadByte();
                    if (entryType == 0xAD || entryType == 0xAA)
                        pkg.TexturesEntries.Add(TextureEntry.ReadEntry(data));
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(chunk);
            }

            return pkg;
        }

        private PKGManifest ParseManifest(string manifestpath)
        {
            using BinaryReader reader = new(File.OpenRead(manifestpath));

            PKGManifest manifest = new PKGManifest()
            {
                AtlasEntries = new List<AtlasEntry>()
            };

            manifest.CompressionMethod = reader.ReadByte();
            reader.ReadBytes(2);
            manifest.PackageVersion = reader.ReadByte();

            long length = reader.BaseStream.Length;
            while (reader.BaseStream.Position != length)
            {
                int entryType = reader.ReadByte();
                if (entryType == 0xDE)
                    manifest.AtlasEntries.Add(AtlasEntry.GetEntry(reader));
            }

            return manifest;
        }
    }
}
