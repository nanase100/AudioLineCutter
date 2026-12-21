using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace AudioLineCutter.Core
{
    /// <summary>
    /// 数時間の音声でも波形を素早く描画するための、複数縮尺の最小値/最大値(ピーク)データ。
    /// レベル0は64フレームごと、以降は8倍ずつ粗くなる。値は16bitに量子化して保持する。
    /// </summary>
    public sealed class PeakData
    {
        public const int BaseBlock = 64;
        public const int Factor = 8;
        private const int CacheVersion = 1;

        /// <summary>各レベルの[min,max,min,max,...]。</summary>
        public short[][] Levels { get; private set; }
        public int[] BlockSizes { get; private set; }
        public long TotalFrames { get; private set; }
        /// <summary>拡大時に生データを読むためのリーダー。</summary>
        public WavReader Reader { get; set; }

        private float[] _rawBuf = new float[0];

        private PeakData() { }

        // ------------------------------------------------------------ 構築

        public static PeakData Build(WavReader reader, IProgress<double> progress, CancellationToken ct)
        {
            WavInfo info = reader.Info;
            long total = info.FrameCount;
            long blocks0 = (total + BaseBlock - 1) / BaseBlock;
            if (blocks0 * 2 > int.MaxValue / 2) throw new NotSupportedException("音声が長すぎて波形データを作成できません。");

            short[] l0 = new short[Math.Max(2, blocks0 * 2)];
            const int chunkFrames = 262144; // 64の倍数
            float[] mono = new float[chunkFrames];

            long pos = 0;
            long blockIdx = 0;
            while (pos < total)
            {
                ct.ThrowIfCancellationRequested();
                int want = (int)Math.Min((long)chunkFrames, total - pos);
                int n = reader.ReadMono(pos, want, mono, 0);
                if (n <= 0) break;

                for (int s = 0; s < n; s += BaseBlock)
                {
                    int e = Math.Min(n, s + BaseBlock);
                    float mn = float.MaxValue;
                    float mx = float.MinValue;
                    for (int i = s; i < e; i++)
                    {
                        float v = mono[i];
                        if (v < mn) mn = v;
                        if (v > mx) mx = v;
                    }
                    l0[blockIdx * 2] = Quantize(mn);
                    l0[blockIdx * 2 + 1] = Quantize(mx);
                    blockIdx++;
                }
                pos += n;
                if (progress != null) progress.Report((double)pos / total);
            }

            List<short[]> levels = new List<short[]>();
            List<int> sizes = new List<int>();
            levels.Add(l0);
            sizes.Add(BaseBlock);

            while (levels[levels.Count - 1].Length / 2 > Factor)
            {
                short[] prev = levels[levels.Count - 1];
                int prevCount = prev.Length / 2;
                int cnt = (prevCount + Factor - 1) / Factor;
                short[] cur = new short[cnt * 2];
                for (int j = 0; j < cnt; j++)
                {
                    short mn = short.MaxValue;
                    short mx = short.MinValue;
                    int s = j * Factor;
                    int e = Math.Min(prevCount, s + Factor);
                    for (int i = s; i < e; i++)
                    {
                        if (prev[i * 2] < mn) mn = prev[i * 2];
                        if (prev[i * 2 + 1] > mx) mx = prev[i * 2 + 1];
                    }
                    cur[j * 2] = mn;
                    cur[j * 2 + 1] = mx;
                }
                levels.Add(cur);
                sizes.Add(sizes[sizes.Count - 1] * Factor);
            }

            PeakData pd = new PeakData();
            pd.Levels = levels.ToArray();
            pd.BlockSizes = sizes.ToArray();
            pd.TotalFrames = total;
            pd.Reader = reader;
            return pd;
        }

        private static short Quantize(float v)
        {
            int q = (int)Math.Round(v * 32767f);
            if (q > 32767) q = 32767;
            if (q < -32768) q = -32768;
            return (short)q;
        }

        // ------------------------------------------------------------ 取得

        /// <summary>
        /// startFrameからpixels個ぶんの列について、1列あたりfppフレームの最小値/最大値を返す。
        /// データがない列はNaN。
        /// </summary>
        public void GetRange(long startFrame, double fpp, int pixels, float[] mins, float[] maxs)
        {
            if (fpp < 1.0) fpp = 1.0;
            if (fpp < BlockSizes[0])
            {
                GetRangeRaw(startFrame, fpp, pixels, mins, maxs);
                return;
            }

            int lv = 0;
            for (int i = 1; i < BlockSizes.Length; i++)
            {
                if (BlockSizes[i] <= fpp) lv = i; else break;
            }
            short[] data = Levels[lv];
            int bs = BlockSizes[lv];
            long count = data.Length / 2;
            long total = TotalFrames;

            for (int p = 0; p < pixels; p++)
            {
                long a = startFrame + (long)(p * fpp);
                long b = startFrame + (long)((p + 1) * fpp);
                if (b <= a) b = a + 1;
                if (b <= 0 || a >= total)
                {
                    mins[p] = float.NaN;
                    maxs[p] = float.NaN;
                    continue;
                }
                if (a < 0) a = 0;
                if (b > total) b = total;

                long i0 = a / bs;
                long i1 = (b - 1) / bs;
                if (i1 >= count) i1 = count - 1;
                if (i0 > i1) i0 = i1;

                short mn = short.MaxValue;
                short mx = short.MinValue;
                for (long i = i0; i <= i1; i++)
                {
                    short lo = data[i * 2];
                    short hi = data[i * 2 + 1];
                    if (lo < mn) mn = lo;
                    if (hi > mx) mx = hi;
                }
                mins[p] = mn / 32767f;
                maxs[p] = mx / 32767f;
            }
        }

        private void GetRangeRaw(long startFrame, double fpp, int pixels, float[] mins, float[] maxs)
        {
            long total = TotalFrames;
            long a0 = Math.Max(0L, startFrame);
            long b0 = Math.Min(total, startFrame + (long)Math.Ceiling(pixels * fpp) + 1);
            if (b0 <= a0 || Reader == null)
            {
                for (int p = 0; p < pixels; p++) { mins[p] = float.NaN; maxs[p] = float.NaN; }
                return;
            }

            int n = (int)(b0 - a0);
            if (_rawBuf.Length < n) _rawBuf = new float[n + 1024];
            int got = Reader.ReadMono(a0, n, _rawBuf, 0);

            for (int p = 0; p < pixels; p++)
            {
                long a = startFrame + (long)(p * fpp);
                long b = startFrame + (long)((p + 1) * fpp);
                if (b <= a) b = a + 1;
                long s = a - a0;
                long e = b - a0;
                if (s < 0) s = 0;
                if (e > got) e = got;
                if (s >= e)
                {
                    mins[p] = float.NaN;
                    maxs[p] = float.NaN;
                    continue;
                }
                float mn = float.MaxValue;
                float mx = float.MinValue;
                for (long i = s; i < e; i++)
                {
                    float v = _rawBuf[i];
                    if (v < mn) mn = v;
                    if (v > mx) mx = v;
                }
                mins[p] = mn;
                maxs[p] = mx;
            }
        }

        // ------------------------------------------------------------ キャッシュ

        public static string CachePathFor(WavInfo info)
        {
            string key = info.Path.ToLowerInvariant() + "|" + info.FileSize + "|" + info.LastWriteUtc.Ticks;
            string hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(key)));
            string dir = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AudioLineCutter", "peaks");
            return System.IO.Path.Combine(dir, hash + ".peaks");
        }

        public static PeakData TryLoadCache(WavInfo info)
        {
            try
            {
                string path = CachePathFor(info);
                if (!File.Exists(path)) return null;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    if (br.ReadInt32() != 0x4B504C41) return null; // "ALPK"
                    if (br.ReadInt32() != CacheVersion) return null;
                    long total = br.ReadInt64();
                    if (total != info.FrameCount) return null;
                    int levelCount = br.ReadInt32();
                    if (levelCount < 1 || levelCount > 32) return null;

                    short[][] levels = new short[levelCount][];
                    int[] sizes = new int[levelCount];
                    for (int i = 0; i < levelCount; i++)
                    {
                        sizes[i] = br.ReadInt32();
                        int len = br.ReadInt32();
                        if (len < 0 || len > 200000000) return null;
                        byte[] bytes = br.ReadBytes(len * 2);
                        if (bytes.Length != len * 2) return null;
                        short[] arr = new short[len];
                        Buffer.BlockCopy(bytes, 0, arr, 0, bytes.Length);
                        levels[i] = arr;
                    }
                    if (sizes[0] != BaseBlock) return null;

                    PeakData pd = new PeakData();
                    pd.Levels = levels;
                    pd.BlockSizes = sizes;
                    pd.TotalFrames = total;
                    return pd;
                }
            }
            catch
            {
                return null;
            }
        }

        public void TrySaveCache(WavInfo info)
        {
            try
            {
                string path = CachePathFor(info);
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                string tmp = path + ".tmp";
                using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(0x4B504C41);
                    bw.Write(CacheVersion);
                    bw.Write(TotalFrames);
                    bw.Write(Levels.Length);
                    for (int i = 0; i < Levels.Length; i++)
                    {
                        bw.Write(BlockSizes[i]);
                        bw.Write(Levels[i].Length);
                        byte[] bytes = new byte[Levels[i].Length * 2];
                        Buffer.BlockCopy(Levels[i], 0, bytes, 0, bytes.Length);
                        bw.Write(bytes);
                    }
                }
                if (File.Exists(path)) File.Delete(path);
                File.Move(tmp, path);
            }
            catch
            {
                // キャッシュの保存失敗は無視する(次回また解析するだけ)
            }
        }
    }
}
