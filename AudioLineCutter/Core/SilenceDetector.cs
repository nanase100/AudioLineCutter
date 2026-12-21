using System;
using System.Collections.Generic;

namespace AudioLineCutter.Core
{
    /// <summary>無音検出・区切り候補・スナップの設定(プロジェクトに保存される)。</summary>
    public sealed class SilenceParams
    {
        /// <summary>しきい値を、音声全体の雑音レベルから自動で決める。</summary>
        public bool AutoThreshold { get; set; } = false;
        /// <summary>自動のとき、推定した雑音レベルに上乗せするdB。</summary>
        public double MarginDb { get; set; } = 9.0;
        /// <summary>手動のときのしきい値(dBFS)。</summary>
        public double ThresholdDb { get; set; } = -45.0;
        /// <summary>これ以上続く無音で、発話を区切る(秒)。これより短い無音は、同じ発話として扱う。</summary>
        public double MinSilenceSec { get; set; } = 1.0;
        /// <summary>これより短い音は、発話として扱わない(秒)。クリックノイズなどの除外用。</summary>
        public double MinSpeechSec { get; set; } = 0.15;
        /// <summary>
        /// 旧バージョンのプロジェクトとの互換用。以前は、前後共通の「ギャップ」1つだけだった。
        /// 読み込み時に、前・後の両方へ設定される(新しいプロジェクトでは、あとに続く前・後の値が、これを上書きする)。
        /// </summary>
        public double GapSec
        {
            get { return GapBeforeSec; }
            set
            {
                GapBeforeSec = value;
                GapAfterSec = value;
            }
        }

        /// <summary>発話の「前」に空ける、無音の距離(ギャップ)(秒)。切り出し位置は、発話からこの距離だけ離れた、無音の中になる。</summary>
        public double GapBeforeSec { get; set; } = 0.2;

        /// <summary>発話の「後ろ」に空ける、無音の距離(ギャップ)(秒)。リバーブなどの余韻を残したい場合は、長めにする。</summary>
        public double GapAfterSec { get; set; } = 0.2;
        /// <summary>ドラッグ時のスナップ対象にする無音の、最小の長さ(秒)。セリフ内の短い間にも吸着させたいときは、小さくする。</summary>
        public double SnapMinSilenceSec { get; set; } = 0.12;

        public bool ShowCandidates { get; set; } = true;
        public bool SnapEnabled { get; set; } = true;
        /// <summary>「次の候補」で、すでにテイクが割り当たっている候補を飛ばす。</summary>
        public bool SkipAssigned { get; set; } = true;
        /// <summary>範囲を確定したあと、続けて次の候補を自動で選択する。</summary>
        public bool AutoSelectNext { get; set; } = false;

        /// <summary>ドラッグで新しい範囲を作ったとき、自動で、無音+ギャップの位置にフィットさせる(Fキーと同じ)。</summary>
        public bool AutoFitNew { get; set; } = false;

        /// <summary>範囲の開始・終了を調整したとき、編集した端だけを、自動で、無音+ギャップの位置にフィットさせる。</summary>
        public bool AutoFitEdge { get; set; } = false;

        public SilenceParams Clone()
        {
            return (SilenceParams)MemberwiseClone();
        }

        public void ResetDetectionDefaults()
        {
            SilenceParams d = new SilenceParams();
            AutoThreshold = d.AutoThreshold;
            MarginDb = d.MarginDb;
            ThresholdDb = d.ThresholdDb;
            MinSilenceSec = d.MinSilenceSec;
            MinSpeechSec = d.MinSpeechSec;
            GapBeforeSec = d.GapBeforeSec;
            GapAfterSec = d.GapAfterSec;
            SnapMinSilenceSec = d.SnapMinSilenceSec;
        }
    }

    /// <summary>無音で挟まれた「発話のかたまり」1つ。</summary>
    public sealed class SilenceSegment
    {
        /// <summary>音がある区間(しきい値を超えている区間)。</summary>
        public long SpeechStart;
        public long SpeechEnd;
        /// <summary>ギャップを付けた、切り出し範囲(無音の中に端がある)。</summary>
        public long CutStart;
        public long CutEnd;
    }

    /// <summary>1つの音声に対する、無音検出の結果。</summary>
    public sealed class SilenceResult
    {
        public int SampleRate;
        public long TotalFrames;
        public int WindowFrames;
        public double NoiseFloorDb;
        public double ThresholdDb;

        /// <summary>区切り候補(開始位置の昇順)。</summary>
        public List<SilenceSegment> Segments = new List<SilenceSegment>();

        /// <summary>細かい発話区間(スナップ・フィット用)。いずれも昇順。</summary>
        public long[] FineStarts = new long[0];
        public long[] FineEnds = new long[0];
        public long[] FineCutStarts = new long[0];
        public long[] FineCutEnds = new long[0];

        // ------------------------------------------------------------ 候補の検索

        /// <summary>CutEnd が frame 以上になる、最初の候補の番号。</summary>
        public int LowerBoundByCutEnd(long frame)
        {
            int lo = 0;
            int hi = Segments.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (Segments[mid].CutEnd < frame) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        /// <summary>SpeechEnd が frame より後ろになる、最初の候補の番号。</summary>
        private int LowerBoundBySpeechEndAfter(long frame)
        {
            int lo = 0;
            int hi = Segments.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (Segments[mid].SpeechEnd <= frame) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        /// <summary>frame を切り出し範囲に含む候補の番号。なければ-1。</summary>
        public int SegmentContaining(long frame)
        {
            int i = LowerBoundByCutEnd(frame + 1);
            if (i < Segments.Count && Segments[i].CutStart <= frame && frame < Segments[i].CutEnd) return i;
            return -1;
        }

        /// <summary>refFrame より後ろにある、次の候補(skipがtrueを返す候補は飛ばす)。なければ-1。</summary>
        public int NextSegmentIndex(long refFrame, Func<SilenceSegment, bool> skip)
        {
            for (int i = LowerBoundBySpeechEndAfter(refFrame); i < Segments.Count; i++)
            {
                if (skip == null || !skip(Segments[i])) return i;
            }
            return -1;
        }

        /// <summary>refFrame より前にある、前の候補(skipがtrueを返す候補は飛ばす)。なければ-1。</summary>
        public int PrevSegmentIndex(long refFrame, Func<SilenceSegment, bool> skip)
        {
            // SpeechStart < refFrame を満たす最後の候補から、前へ向かって探す
            int lo = 0;
            int hi = Segments.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (Segments[mid].SpeechStart < refFrame) lo = mid + 1;
                else hi = mid;
            }
            for (int i = lo - 1; i >= 0; i--)
            {
                if (skip == null || !skip(Segments[i])) return i;
            }
            return -1;
        }

        // ------------------------------------------------------------ スナップ・フィット

        private static long Nearest(long[] sorted, long value, long radius)
        {
            if (sorted == null || sorted.Length == 0) return value;
            int idx = Array.BinarySearch(sorted, value);
            if (idx >= 0) return sorted[idx];
            idx = ~idx; // value より大きい最初の要素の位置

            long best = value;
            long bestDist = long.MaxValue;
            if (idx < sorted.Length)
            {
                long d = sorted[idx] - value;
                if (d < bestDist) { bestDist = d; best = sorted[idx]; }
            }
            if (idx > 0)
            {
                long d = value - sorted[idx - 1];
                if (d < bestDist) { bestDist = d; best = sorted[idx - 1]; }
            }
            return bestDist <= radius ? best : value;
        }

        /// <summary>範囲の「開始」を、発話の直前(ギャップ分手前)の無音の位置に吸着させる。</summary>
        public long SnapStart(long frame, long radiusFrames)
        {
            return Nearest(FineCutStarts, frame, radiusFrames);
        }

        /// <summary>範囲の「終了」を、発話の直後(ギャップ分あと)の無音の位置に吸着させる。</summary>
        public long SnapEnd(long frame, long radiusFrames)
        {
            return Nearest(FineCutEnds, frame, radiusFrames);
        }

        /// <summary>
        /// 範囲の「開始」だけを、無音のトリミングとして調整する。
        /// p より後ろにある、最初の発話の手前のギャップ位置(切り出し開始の位置)へ、開始を進める。
        /// (開始は、p より前へは、動かさない。p が発話の途中にあるときは、そのまま)
        /// limitEnd(範囲の終了)までに、発話がないときは、false。
        /// </summary>
        public bool FitStart(long p, long limitEnd, out long newStart)
        {
            newStart = p;
            int n = FineStarts.Length;
            if (n == 0) return false;

            // FineEnds[i] > p になる、最初の区間
            int lo = 0;
            int hi = n;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (FineEnds[mid] <= p) lo = mid + 1;
                else hi = mid;
            }
            if (lo >= n) return false;
            if (FineStarts[lo] < p) return true;              // p が発話の途中: トリミングする無音がない
            if (FineStarts[lo] >= limitEnd) return false;     // 範囲の中に、発話がない
            newStart = Math.Max(p, FineCutStarts[lo]);
            return true;
        }

        /// <summary>
        /// 範囲の「終了」だけを、無音のトリミングとして調整する。
        /// p より前にある、最後の発話の後ろのギャップ位置(切り出し終了の位置)へ、終了を戻す。
        /// (終了は、p より後ろへは、動かさない。p が発話の途中にあるときは、そのまま)
        /// limitStart(範囲の開始)以降に、発話がないときは、false。
        /// </summary>
        public bool FitEnd(long p, long limitStart, out long newEnd)
        {
            newEnd = p;
            int n = FineStarts.Length;
            if (n == 0) return false;

            // FineStarts[i] >= p になる、最初の区間 → その手前が、p より前にある、最後の区間
            int lo = 0;
            int hi = n;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (FineStarts[mid] < p) lo = mid + 1;
                else hi = mid;
            }
            int j = lo - 1;
            if (j < 0) return false;
            if (FineEnds[j] > p) return true;                 // p が発話の途中: トリミングする無音がない
            if (FineEnds[j] <= limitStart) return false;      // 範囲の中に、発話がない
            newEnd = Math.Min(p, FineCutEnds[j]);
            return true;
        }

        /// <summary>
        /// 選択範囲 [s,e) に含まれる発話を探し、その前後にギャップを付けた範囲を返す。
        /// trimOnly が true のときは、範囲を広げず、範囲の中の前後の無音を、トリミングするだけにする
        /// (開始は s より前へ、終了は e より後ろへは、広げない)。
        /// 発話が見つからなければfalse。
        /// </summary>
        public bool Fit(long s, long e, out long newStart, out long newEnd, bool trimOnly = false)
        {
            newStart = s;
            newEnd = e;
            int n = FineStarts.Length;
            if (n == 0 || e <= s) return false;

            // FineEnds[i] > s となる最初の区間を探す
            int lo = 0;
            int hi = n;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (FineEnds[mid] <= s) lo = mid + 1;
                else hi = mid;
            }

            long minOverlap = Math.Max(1L, (long)(SampleRate * 0.05));
            int first = -1;
            int last = -1;
            for (int i = lo; i < n && FineStarts[i] < e; i++)
            {
                long overlap = Math.Min(FineEnds[i], e) - Math.Max(FineStarts[i], s);
                long len = FineEnds[i] - FineStarts[i];
                long need = Math.Min(len, minOverlap);
                if (overlap > 0 && overlap >= need)
                {
                    if (first < 0) first = i;
                    last = i;
                }
            }
            if (first < 0) return false;

            newStart = FineCutStarts[first];
            newEnd = FineCutEnds[last];
            if (trimOnly)
            {
                newStart = Math.Max(s, newStart);
                newEnd = Math.Min(e, newEnd);
            }
            return true;
        }
    }

    /// <summary>
    /// 波形ピークデータから、10ms単位の音量の包絡線を作り、無音検出を行う。
    /// 包絡線は一度作れば再利用でき、設定を変えての再計算は短時間で終わる。
    /// </summary>
    public sealed class SilenceAnalyzer
    {
        private readonly int _rate;
        private readonly int _bits;
        private readonly bool _isFloat;
        private readonly long _total;
        private readonly int _winFrames;
        private readonly float[] _env;
        private double _noiseDb = double.NaN;

        public SilenceAnalyzer(PeakData peaks, WavInfo info)
        {
            _rate = info.SampleRate;
            _bits = info.BitsPerSample;
            _isFloat = info.IsFloat;
            _total = info.FrameCount;

            int winBlocks = Math.Max(1, (int)Math.Round(0.010 * _rate / PeakData.BaseBlock));
            _winFrames = winBlocks * PeakData.BaseBlock;

            short[] l0 = peaks.Levels[0];
            long actualBlocksL = Math.Min((long)(l0.Length / 2), (_total + PeakData.BaseBlock - 1) / PeakData.BaseBlock);
            int actualBlocks = (int)Math.Max(0L, actualBlocksL);
            int n = (actualBlocks + winBlocks - 1) / winBlocks;
            _env = new float[n];

            for (int w = 0; w < n; w++)
            {
                int b0 = w * winBlocks;
                int b1 = Math.Min(actualBlocks, b0 + winBlocks);
                int peak = 0;
                for (int b = b0; b < b1; b++)
                {
                    int mn = l0[b * 2];
                    int mx = l0[b * 2 + 1];
                    int a = Math.Max(Math.Abs(mn), Math.Abs(mx));
                    if (a > peak) peak = a;
                }
                _env[w] = peak / 32767f;
            }
        }

        private static double ToDb(float v)
        {
            if (v < 1e-5f) v = 1e-5f;
            return 20.0 * Math.Log10(v);
        }

        /// <summary>音声全体の雑音レベル(dBFS)を推定する。窓ごとの音量の、下位10%の位置を雑音レベルとみなす。</summary>
        public double EstimateNoiseDb()
        {
            if (!double.IsNaN(_noiseDb)) return _noiseDb;
            if (_env.Length == 0)
            {
                _noiseDb = -100.0;
                return _noiseDb;
            }

            // 0.5dB刻み(-100dB～0dB)のヒストグラム
            int[] hist = new int[201];
            for (int i = 0; i < _env.Length; i++)
            {
                int bin = (int)Math.Round((ToDb(_env[i]) + 100.0) * 2.0);
                if (bin < 0) bin = 0;
                if (bin > 200) bin = 200;
                hist[bin]++;
            }
            long target = (long)(_env.Length * 0.10);
            long acc = 0;
            int found = 0;
            for (int b = 0; b <= 200; b++)
            {
                acc += hist[b];
                if (acc > target) { found = b; break; }
            }
            _noiseDb = found / 2.0 - 100.0;
            return _noiseDb;
        }

        /// <summary>
        /// target の近く(±radiusFrames)で、いちばん静かな位置(フレーム)を探す。
        /// 長い文字起こしを区切る位置を、発話の途中にしないために使う。
        /// </summary>
        public long FindQuietFrame(long target, long radiusFrames)
        {
            int n = _env.Length;
            if (n == 0) return target;
            int center = (int)Math.Max(0L, Math.Min((long)(n - 1), target / _winFrames));
            int radius = (int)Math.Max(1L, radiusFrames / _winFrames);
            int lo = Math.Max(0, center - radius);
            int hi = Math.Min(n - 1, center + radius);
            const int spread = 5; // 前後5窓(約100ms)がすべて静かな位置を選ぶ

            int best = center;
            float bestScore = float.MaxValue;
            for (int i = lo; i <= hi; i++)
            {
                float score = 0f;
                int a = Math.Max(0, i - spread);
                int b = Math.Min(n - 1, i + spread);
                for (int j = a; j <= b; j++)
                {
                    if (_env[j] > score) score = _env[j];
                }
                bool better = score < bestScore - 1e-6f ||
                              (Math.Abs(score - bestScore) <= 1e-6f && Math.Abs(i - center) < Math.Abs(best - center));
                if (better)
                {
                    bestScore = score;
                    best = i;
                }
            }
            long frame = (long)best * _winFrames + _winFrames / 2;
            return Math.Max(0L, Math.Min(_total, frame));
        }

        /// <summary>範囲内の最大音量(dBFS)。範囲がほぼ無音かどうかの判定に使う。</summary>
        public double MaxDb(long startFrame, long endFrame)
        {
            int n = _env.Length;
            if (n == 0) return -100.0;
            int a = (int)Math.Max(0L, Math.Min((long)(n - 1), startFrame / _winFrames));
            int b = (int)Math.Max(0L, Math.Min((long)(n - 1), endFrame / _winFrames));
            float peak = 0f;
            for (int i = a; i <= b; i++)
            {
                if (_env[i] > peak) peak = _env[i];
            }
            return ToDb(peak);
        }

        public SilenceResult Analyze(SilenceParams p)
        {
            SilenceResult r = new SilenceResult();
            r.SampleRate = _rate;
            r.TotalFrames = _total;
            r.WindowFrames = _winFrames;

            double noiseDb = EstimateNoiseDb();
            double thrDb = p.AutoThreshold ? noiseDb + p.MarginDb : p.ThresholdDb;
            if (p.AutoThreshold && !_isFloat && _bits <= 24)
            {
                // 整数形式では、最下位ビット1つぶんのゆらぎ(量子化ノイズ)を、音として拾わないようにする
                double minDb = 20.0 * Math.Log10(1.5 / (double)(1L << (_bits - 1)));
                if (thrDb < minDb) thrDb = minDb;
            }
            if (thrDb < -95.0) thrDb = -95.0;
            if (thrDb > -3.0) thrDb = -3.0;
            r.NoiseFloorDb = noiseDb;
            r.ThresholdDb = thrDb;

            float thr = (float)Math.Pow(10.0, thrDb / 20.0);
            int n = _env.Length;
            bool[] active = new bool[n];
            for (int i = 0; i < n; i++) active[i] = _env[i] > thr;

            long gapBefore = (long)Math.Round(Math.Max(0.0, p.GapBeforeSec) * _rate);
            long gapAfter = (long)Math.Round(Math.Max(0.0, p.GapAfterSec) * _rate);

            // 区切り候補(セリフ間の無音で区切る)
            int minSilenceWin = WindowsFor(p.MinSilenceSec);
            int minSpeechWin = WindowsFor(p.MinSpeechSec);
            List<int[]> runs = BuildRuns(active, minSilenceWin, minSpeechWin);
            long[] starts;
            long[] ends;
            long[] cutS;
            long[] cutE;
            ToFrames(runs, out starts, out ends);
            ApplyGap(starts, ends, _total, gapBefore, gapAfter, out cutS, out cutE);
            for (int i = 0; i < starts.Length; i++)
            {
                SilenceSegment seg = new SilenceSegment();
                seg.SpeechStart = starts[i];
                seg.SpeechEnd = ends[i];
                seg.CutStart = cutS[i];
                seg.CutEnd = cutE[i];
                r.Segments.Add(seg);
            }

            // 細かい発話区間(スナップ・フィット用)
            int snapSilenceWin = Math.Min(minSilenceWin, WindowsFor(p.SnapMinSilenceSec));
            List<int[]> fine = BuildRuns(active, snapSilenceWin, 2);
            ToFrames(fine, out r.FineStarts, out r.FineEnds);
            ApplyGap(r.FineStarts, r.FineEnds, _total, gapBefore, gapAfter, out r.FineCutStarts, out r.FineCutEnds);

            return r;
        }

        private int WindowsFor(double seconds)
        {
            int w = (int)Math.Ceiling(seconds * _rate / _winFrames);
            return Math.Max(1, w);
        }

        /// <summary>
        /// 音のある窓の連続を「発話」とする。無音がminSilenceWin窓より短いものは同じ発話に統合し、
        /// minSpeechWin窓より短い発話は捨てる。戻り値は [開始窓, 終了窓) の組。
        /// </summary>
        private static List<int[]> BuildRuns(bool[] active, int minSilenceWin, int minSpeechWin)
        {
            List<int[]> runs = new List<int[]>();
            int n = active.Length;
            int i = 0;
            while (i < n)
            {
                if (!active[i]) { i++; continue; }
                int s = i;
                while (i < n && active[i]) i++;
                runs.Add(new int[] { s, i });
            }

            List<int[]> merged = new List<int[]>();
            foreach (int[] run in runs)
            {
                if (merged.Count > 0 && run[0] - merged[merged.Count - 1][1] < minSilenceWin)
                    merged[merged.Count - 1][1] = run[1];
                else
                    merged.Add(new int[] { run[0], run[1] });
            }

            List<int[]> result = new List<int[]>();
            foreach (int[] m in merged)
            {
                if (m[1] - m[0] >= minSpeechWin) result.Add(m);
            }
            return result;
        }

        private void ToFrames(List<int[]> runs, out long[] starts, out long[] ends)
        {
            starts = new long[runs.Count];
            ends = new long[runs.Count];
            for (int i = 0; i < runs.Count; i++)
            {
                starts[i] = (long)runs[i][0] * _winFrames;
                ends[i] = Math.Min(_total, (long)runs[i][1] * _winFrames);
            }
        }

        /// <summary>
        /// 各発話の前に gapBefore、後ろに gapAfter ぶんの無音を足した、切り出し範囲を求める。
        /// 隣の発話との間の無音が、(前の発話の後ろのギャップ + 次の発話の前のギャップ)に満たない場合は、
        /// 2つのギャップの比率で無音を分け、隣の発話にかからないようにする。
        /// </summary>
        private static void ApplyGap(long[] starts, long[] ends, long total, long gapBefore, long gapAfter,
            out long[] cutS, out long[] cutE)
        {
            int n = starts.Length;
            cutS = new long[n];
            cutE = new long[n];
            double sum = (double)(gapBefore + gapAfter);
            for (int j = 0; j < n; j++)
            {
                long prevEnd = j > 0 ? ends[j - 1] : 0L;
                long nextStart = j < n - 1 ? starts[j + 1] : total;
                long before = Math.Max(0L, starts[j] - prevEnd);
                long after = Math.Max(0L, nextStart - ends[j]);

                long gb;
                if (j == 0) gb = Math.Min(gapBefore, before);
                else gb = sum <= 0 ? 0L : Math.Min(gapBefore, (long)(before * (gapBefore / sum)));

                long ga;
                if (j == n - 1) ga = Math.Min(gapAfter, after);
                else ga = sum <= 0 ? 0L : Math.Min(gapAfter, (long)(after * (gapAfter / sum)));

                cutS[j] = starts[j] - gb;
                cutE[j] = ends[j] + ga;
            }
        }
    }
}
