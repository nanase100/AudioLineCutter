using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;

namespace AudioLineCutter.Core
{
    /// <summary>サンプルを-1.0～1.0のfloatに変換する処理。</summary>
    public static class WavConvert
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static float Sample(byte[] b, int p, int bits, bool isFloat)
        {
            switch (bits)
            {
                case 8:
                    // 8bit WAVは符号なし(無音=128)
                    return (b[p] - 128) / 128f;
                case 16:
                    return ((short)(b[p] | (b[p + 1] << 8))) / 32768f;
                case 24:
                    {
                        int v = b[p] | (b[p + 1] << 8) | (b[p + 2] << 16);
                        if ((v & 0x800000) != 0) v |= unchecked((int)0xFF000000);
                        return v / 8388608f;
                    }
                case 32:
                    if (isFloat) return BitConverter.ToSingle(b, p);
                    return BitConverter.ToInt32(b, p) / 2147483648f;
                case 64:
                    return (float)BitConverter.ToDouble(b, p);
                default:
                    return 0f;
            }
        }

        /// <summary>複数チャンネルを平均してモノラルのfloatにする。</summary>
        public static void ToMono(byte[] src, int srcOffset, int frames, WavInfo info, float[] dst, int dstOffset)
        {
            int ch = info.Channels;
            int bits = info.BitsPerSample;
            int bytesPerSample = bits / 8;
            int blockAlign = info.BlockAlign;
            bool isFloat = info.IsFloat;

            int p = srcOffset;
            if (ch == 1)
            {
                for (int i = 0; i < frames; i++)
                {
                    dst[dstOffset + i] = Sample(src, p, bits, isFloat);
                    p += blockAlign;
                }
            }
            else
            {
                float inv = 1f / ch;
                for (int i = 0; i < frames; i++)
                {
                    float sum = 0f;
                    int q = p;
                    for (int c = 0; c < ch; c++)
                    {
                        sum += Sample(src, q, bits, isFloat);
                        q += bytesPerSample;
                    }
                    dst[dstOffset + i] = sum * inv;
                    p += blockAlign;
                }
            }
        }
    }

    /// <summary>WAVのデータ部をランダムアクセスで読む(スレッドセーフ)。</summary>
    public sealed class WavReader : IDisposable
    {
        private readonly FileStream _fs;
        private readonly object _lock = new object();

        public WavInfo Info { get; private set; }

        public WavReader(WavInfo info)
        {
            Info = info;
            _fs = new FileStream(info.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16, FileOptions.RandomAccess);
        }

        /// <summary>指定フレームからモノラルfloatで読み込む。読めたフレーム数を返す。</summary>
        public int ReadMono(long startFrame, int frameCount, float[] dst, int dstOffset)
        {
            long total = Info.FrameCount;
            if (startFrame < 0 || startFrame >= total || frameCount <= 0) return 0;
            if (startFrame + frameCount > total) frameCount = (int)(total - startFrame);

            long bytesL = (long)frameCount * Info.BlockAlign;
            if (bytesL > int.MaxValue) throw new ArgumentOutOfRangeException("frameCount");
            int bytes = (int)bytesL;

            byte[] buf = ArrayPool<byte>.Shared.Rent(bytes);
            try
            {
                int got = 0;
                lock (_lock)
                {
                    _fs.Position = Info.DataOffset + startFrame * Info.BlockAlign;
                    while (got < bytes)
                    {
                        int n = _fs.Read(buf, got, bytes - got);
                        if (n <= 0) break;
                        got += n;
                    }
                }
                if (got < bytes) Array.Clear(buf, got, bytes - got);
                WavConvert.ToMono(buf, 0, frameCount, Info, dst, dstOffset);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buf);
            }
            return frameCount;
        }

        public void Dispose()
        {
            _fs.Dispose();
        }
    }

    /// <summary>元のフォーマットのまま、指定範囲のサンプルを切り出して新しいWAVに書き出す。</summary>
    public static class WavExporter
    {
        public static void ExportRange(WavInfo info, long startFrame, long endFrame, string outPath)
        {
            if (startFrame < 0) startFrame = 0;
            if (endFrame > info.FrameCount) endFrame = info.FrameCount;
            if (endFrame <= startFrame) throw new ArgumentException("範囲が不正です。");

            long dataBytes = (endFrame - startFrame) * info.BlockAlign;
            if (dataBytes > uint.MaxValue - 1024)
                throw new NotSupportedException("書き出す範囲が4GBを超えています。");

            byte[] fmt = info.FmtChunk;
            int fmtPad = fmt.Length & 1;
            int dataPad = (int)(dataBytes & 1);
            long riffSize = 4 + (8 + fmt.Length + fmtPad) + (8 + dataBytes + dataPad);

            string tmp = outPath + ".tmp";
            try
            {
                using (FileStream src = new FileStream(info.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16, FileOptions.SequentialScan))
                using (FileStream dst = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
                using (BinaryWriter bw = new BinaryWriter(dst))
                {
                    bw.Write(new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
                    bw.Write((uint)riffSize);
                    bw.Write(new byte[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });
                    bw.Write(new byte[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
                    bw.Write((uint)fmt.Length);
                    bw.Write(fmt);
                    if (fmtPad == 1) bw.Write((byte)0);
                    bw.Write(new byte[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
                    bw.Write((uint)dataBytes);
                    bw.Flush();

                    src.Position = info.DataOffset + startFrame * info.BlockAlign;
                    byte[] buf = new byte[1 << 20];
                    long left = dataBytes;
                    while (left > 0)
                    {
                        int want = (int)Math.Min(buf.Length, left);
                        int n = src.Read(buf, 0, want);
                        if (n <= 0) throw new EndOfStreamException("元の音声ファイルの読み込み中に終端に達しました。");
                        dst.Write(buf, 0, n);
                        left -= n;
                    }
                    if (dataPad == 1) dst.WriteByte(0);
                }

                if (File.Exists(outPath)) File.Delete(outPath);
                File.Move(tmp, outPath);
            }
            catch
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                throw;
            }
        }
    }
}
