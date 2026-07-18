using System;
using System.Buffers.Binary;
using System.IO;

namespace Unpack.Hades
{
    public static class Extensions
    {
        public static int ReadInt32(this BinaryReader reader, ByteOrder byteOrder)
        {
            Span<byte> bytes = stackalloc byte[4];
            Fill(reader, bytes);

            return byteOrder == ByteOrder.BigEndian
                ? BinaryPrimitives.ReadInt32BigEndian(bytes)
                : BinaryPrimitives.ReadInt32LittleEndian(bytes);
        }

        public static float ReadSingle(this BinaryReader reader, ByteOrder byteOrder)
        {
            Span<byte> bytes = stackalloc byte[4];
            Fill(reader, bytes);

            return byteOrder == ByteOrder.BigEndian
                ? BinaryPrimitives.ReadSingleBigEndian(bytes)
                : BinaryPrimitives.ReadSingleLittleEndian(bytes);
        }

        public static byte[] ReadBytes(this BinaryReader reader, int size, ByteOrder byteOrder)
        {
            byte[] bytes = reader.ReadBytes(size);

            if (byteOrder == ByteOrder.BigEndian)
                Array.Reverse(bytes);

            return bytes;
        }

        private static void Fill(BinaryReader reader, Span<byte> buffer)
        {
            int offset = 0;
            while (offset < buffer.Length)
            {
                int read = reader.Read(buffer[offset..]);
                if (read == 0)
                    throw new EndOfStreamException();
                offset += read;
            }
        }
    }
}
