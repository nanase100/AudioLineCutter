using System;
using System.Collections.Generic;
using System.Text;

namespace AudioLineCutter.Core
{
    /// <summary>選択中のセリフに対する、切り出し範囲の案。</summary>
    public sealed class RangeProposal
    {
        /// <summary>切り出し範囲(ギャップ付き)。</summary>
        public long Start;
        public long End;
        /// <summary>音のある区間。</summary>
        public long SpeechStart;
        public long SpeechEnd;
        /// <summary>総合の評価(0～1)。</summary>
        public double Score;
        /// <summary>書き起こしとセリフの文字の近さ(0～1)。</summary>
        public double TextScore;
        /// <summary>この範囲に割り当てた書き起こし(表示用)。</summary>
        public string Transcript = "";
        /// <summary>案の種類(候補1つ / 候補を結合 / 候補の途中で分割)。</summary>
        public string Kind = "";
        /// <summary>注意(前のセリフのリテイクの可能性、セリフの抜けの可能性など)。</summary>
        public string Note = "";
    }

    /// <summary>範囲案の提示の結果。</summary>
    public sealed class RangeProposalResult
    {
        public int LineIndex;
        public int FileIndex;
        public List<RangeProposal> Proposals = new List<RangeProposal>();
        public bool HasTranscript;
        public long AnchorFrame;
        public long LimitFrame;
        public double PerChar;
        public string Message = "";
        /// <summary>読み仮名の変換について、利用者に知らせる内容(失敗したときなど)。</summary>
        public string ReadingNote = "";
        /// <summary>読み(ひらがな)にそろえた比較を、使ったか。</summary>
        public bool UsedReading;
    }

    /// <summary>
    /// 選択中のセリフ1つについて、直前に確定した範囲の続きから、切り出し範囲の案を、評価の高い順に出す。
    /// 書き起こしとセリフの文字の近さ、セリフの長さ(確定済みのテイクから推定した話す速さ)、無音の境目のはっきりさを使い、
    /// 区切り候補を、そのまま使う案・複数つなげる案・途中で分ける案を比べる。
    /// </summary>
    public static class RangeProposer
    {
        private const double BoundaryGapSec = 0.35;
        private const int MaxSkippedCandidates = 6;
        private const double SkipPenalty = 0.08;
        private const double SplitPenalty = 0.04;
        private const double BoundaryBonus = 0.04;
        private const double WidePenalty = 0.05;
        private const double WideToleranceSec = 1.5;
        private const double MaxSpanSec = 60.0;
        private const double MaxWindowSec = 300.0;

        private sealed class SegText
        {
            public long Start;
            public long End;
            public string Raw;
            public string Norm;
            public string Read = "";
        }

        private sealed class Speech
        {
            public long[] Starts;
            public long[] Ends;
            public double[] Cum; // Cum[i] = i番目より前の、音のある時間の合計(フレーム)

            public Speech(long[] starts, long[] ends)
            {
                Starts = starts;
                Ends = ends;
                Cum = new double[starts.Length + 1];
                for (int i = 0; i < starts.Length; i++) Cum[i + 1] = Cum[i] + (ends[i] - starts[i]);
            }

            /// <summary>先頭から t までの、音のある時間(フレーム)。</summary>
            public double UpTo(long t)
            {
                int n = Ends.Length;
                int lo = 0;
                int hi = n;
                while (lo < hi)
                {
                    int mid = lo + (hi - lo) / 2;
                    if (Ends[mid] <= t) lo = mid + 1;
                    else hi = mid;
                }
                double v = Cum[lo];
                if (lo < n && Starts[lo] < t) v += t - Starts[lo];
                return v;
            }
        }

        private sealed class Hypothesis
        {
            public int A;
            public int B;
            public string Tight = "";
            public string Wide = "";
            public string TightR = "";
            public string WideR = "";
            public string Raw = "";
            public double Text;
            public double Score;
            public string Kind = "";
        }

        private static int FirstSegmentEndingAfter(List<SegText> segs, long frame)
        {
            int lo = 0;
            int hi = segs.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (segs[mid].End <= frame) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        /// <summary>
        /// 範囲 [s,e](前後に tol 広げる)に対応する書き起こしの文字を求める。
        /// 書き起こしの1区間の文字は、その区間の中の「音のある時間」に比例して並んでいるとみなして、範囲の分だけを切り出す。
        /// </summary>
        private static void RangeText(List<SegText> segs, Speech speech, long s, long e, long tol,
            StringBuilder normOut, StringBuilder rawOut, StringBuilder readOut)
        {
            long ws = s - tol;
            long we = e + tol;
            int first = FirstSegmentEndingAfter(segs, ws);
            for (int gi = first; gi < segs.Count; gi++)
            {
                SegText g = segs[gi];
                if (g.Start >= we) break;
                if (g.Norm.Length == 0) continue;

                long a = Math.Max(g.Start, ws);
                long b = Math.Min(g.End, we);
                if (b <= a) continue;

                double baseUp = speech.UpTo(g.Start);
                double total = speech.UpTo(g.End) - baseUp;
                if (total <= 0.0) continue;
                double f0 = (speech.UpTo(a) - baseUp) / total;
                double f1 = (speech.UpTo(b) - baseUp) / total;
                if (f1 <= f0) continue;

                int n = g.Norm.Length;
                int margin = (int)Math.Round(n * 0.06) + 1;
                int a0 = (int)Math.Round(f0 * n);
                int b0 = (int)Math.Round(f1 * n);
                if (f0 > 0.001) a0 = Math.Max(0, a0 - margin);
                if (f1 < 0.999) b0 = Math.Min(n, b0 + margin);
                if (b0 > a0) normOut.Append(g.Norm, a0, b0 - a0);

                if (rawOut != null && g.Raw.Length > 0)
                {
                    int rl = g.Raw.Length;
                    int ra = (int)Math.Round(f0 * rl);
                    int rb = (int)Math.Round(f1 * rl);
                    if (rb > ra) rawOut.Append(g.Raw, ra, rb - ra);
                }

                if (readOut != null && g.Read.Length > 0)
                {
                    int yn = g.Read.Length;
                    int ymargin = (int)Math.Round(yn * 0.06) + 1;
                    int ya = (int)Math.Round(f0 * yn);
                    int yb = (int)Math.Round(f1 * yn);
                    if (f0 > 0.001) ya = Math.Max(0, ya - ymargin);
                    if (f1 < 0.999) yb = Math.Min(yn, yb + ymargin);
                    if (yb > ya) readOut.Append(g.Read, ya, yb - ya);
                }
            }
        }

        /// <summary>確定済みのテイクから、話す速さ(音のある時間の、1文字あたりの秒数)を推定する。</summary>
        private static double EstimatePerChar(ProjectSession session, int fileIndex, int sampleRate)
        {
            SilenceParams sp = session.Data.Silence;
            double gaps = sp.GapBeforeSec + sp.GapAfterSec;
            List<double> speeds = new List<double>();
            foreach (Take t in session.Data.Takes)
            {
                if (t.FileIndex != fileIndex) continue;
                int li = session.LineIndexOf(t.Voice);
                if (li < 0) continue;
                int len = LineMatcher.Normalize(session.Lines.Lines[li].Text).Length;
                if (len < 8) continue;
                double sec = (double)(t.End - t.Start) / sampleRate - gaps;
                if (sec <= 0.2) continue;
                speeds.Add(sec / len);
            }
            if (speeds.Count < 3) return 0.22;
            speeds.Sort();
            double v = speeds[speeds.Count / 2];
            if (v < 0.12) v = 0.12;
            if (v > 0.45) v = 0.45;
            return v;
        }

        private static double Score(string lineNorm, double perChar, double text, double sec)
        {
            int len = lineNorm.Length;
            double expect = 0.5 + perChar * len;
            double r = Math.Log(Math.Max(0.2, sec) / expect);
            double ds = Math.Exp(-r * r / (2.0 * 0.6 * 0.6));
            double w = len <= 3 ? 0.40 : (len <= 6 ? 0.20 : 0.08);
            return (1.0 - w) * text + w * ds;
        }

        /// <summary>
        /// 選択中のセリフ(lineIndex)の、切り出し範囲の案を出す。
        /// 直前に確定した範囲(このファイルの、手前のセリフのテイクの終わり)の続きから探し、後ろのセリフのテイクがあれば、そこまでを探す範囲にする。
        /// </summary>
        public static RangeProposalResult Propose(ProjectSession session, int fileIndex, SilenceResult silence,
            int lineIndex, int maxProposals, ReadingConverter reader)
        {
            RangeProposalResult res = new RangeProposalResult();
            res.LineIndex = lineIndex;
            res.FileIndex = fileIndex;

            List<LineEntry> lines = session.Lines.Lines;
            if (lineIndex < 0 || lineIndex >= lines.Count)
            {
                res.Message = "セリフが選ばれていません。";
                return res;
            }

            int sr = Math.Max(1, silence.SampleRate);
            long[] fs = silence.FineStarts;
            long[] fe = silence.FineEnds;
            long[] fcs = silence.FineCutStarts;
            long[] fce = silence.FineCutEnds;
            int fn = fs.Length;
            if (fn == 0 || fe.Length != fn || fcs.Length != fn || fce.Length != fn)
            {
                res.Message = "無音検出の結果がありません。";
                return res;
            }

            string lineNorm = LineMatcher.Normalize(lines[lineIndex].Text);
            Dictionary<int, int> lineGrams = LineMatcher.BigramCounts(lineNorm);

            // ---- 探す範囲(直前に確定した範囲の続き ～ 後ろのセリフのテイクの手前)
            long anchor = 0;
            long limit = silence.TotalFrames;
            long upper = long.MaxValue;
            foreach (Take t in session.Data.Takes)
            {
                if (t.FileIndex != fileIndex) continue;
                int li = session.LineIndexOf(t.Voice);
                if (li < 0 || li == lineIndex) continue;
                if (li < lineIndex)
                {
                    if (t.End > anchor) anchor = t.End;
                }
                else
                {
                    if (t.Start < upper) upper = t.Start;
                }
            }
            if (upper != long.MaxValue && upper > anchor) limit = Math.Min(limit, upper);
            long maxWin = anchor + (long)(MaxWindowSec * sr);
            if (limit > maxWin) limit = maxWin;
            res.AnchorFrame = anchor;
            res.LimitFrame = limit;

            double perChar = EstimatePerChar(session, fileIndex, sr);
            res.PerChar = perChar;

            // ---- 書き起こし
            List<SegText> segs = new List<SegText>();
            IList<TranscriptSegment> tr = session.TranscriptOf(fileIndex);
            for (int i = 0; i < tr.Count; i++)
            {
                SegText st = new SegText();
                st.Start = tr[i].Start;
                st.End = tr[i].End;
                st.Raw = tr[i].Text ?? "";
                st.Norm = LineMatcher.Normalize(st.Raw);
                segs.Add(st);
            }
            res.HasTranscript = segs.Count > 0;

            // ---- 読み(ひらがな)への変換(設定でオンのとき)
            bool useReading = false;
            string lineRead = "";
            Dictionary<int, int> lineReadGrams = LineMatcher.BigramCounts("");
            if (reader != null)
            {
                try
                {
                    List<string> allTexts = new List<string>();
                    for (int d = -1; d <= 1; d++)
                    {
                        int li2 = lineIndex + d;
                        if (li2 >= 0 && li2 < lines.Count) allTexts.Add(lines[li2].Text);
                    }
                    for (int i = 0; i < segs.Count; i++) allTexts.Add(segs[i].Raw);
                    reader.Prepare(allTexts);
                    for (int i = 0; i < segs.Count; i++) segs[i].Read = reader.Read(segs[i].Raw);
                    lineRead = reader.Read(lines[lineIndex].Text);
                    lineReadGrams = LineMatcher.BigramCounts(lineRead);
                    useReading = true;
                }
                catch (Exception ex)
                {
                    res.ReadingNote = "読み仮名の変換に失敗したため、文字のまま判断しました: " + ex.Message;
                }
            }
            res.UsedReading = useReading;
            Speech speech = new Speech(fs, fe);
            long tol = (long)Math.Round(WideToleranceSec * sr);

            // ---- 探す範囲の、細かい発話区間
            int f0 = 0;
            {
                int lo = 0;
                int hi = fn;
                while (lo < hi)
                {
                    int mid = lo + (hi - lo) / 2;
                    if (fs[mid] < anchor) lo = mid + 1;
                    else hi = mid;
                }
                f0 = lo;
            }
            if (f0 >= fn || fs[f0] >= limit)
            {
                res.Message = "直前に確定した範囲より後ろに、音のある区間が見つかりません。";
                return res;
            }
            int fEnd = f0;
            while (fEnd < fn && fs[fEnd] < limit && fEnd - f0 < 400) fEnd++;

            long minGap = (long)Math.Round(BoundaryGapSec * sr);
            List<int> startBounds = new List<int>();
            List<int> endBounds = new List<int>();
            for (int k = f0; k < fEnd; k++)
            {
                if (k == f0 || (fs[k] - fe[k - 1]) >= minGap) startBounds.Add(k);
                if (k == fn - 1 || (fs[k + 1] - fe[k]) >= minGap) endBounds.Add(k);
            }

            // ---- 細かい発話区間が、どの区切り候補に入っているか
            List<SilenceSegment> cands = silence.Segments;
            int[] candOf = new int[fn];
            {
                int ci = 0;
                for (int k = 0; k < fn; k++)
                {
                    while (ci < cands.Count && cands[ci].SpeechEnd < fs[k]) ci++;
                    if (ci < cands.Count && fs[k] >= cands[ci].SpeechStart - 1 && fs[k] <= cands[ci].SpeechEnd + 1) candOf[k] = ci;
                    else candOf[k] = -1;
                }
            }

            // ---- 既存のテイク(重なる範囲は、案にしない)
            List<Take> existing = new List<Take>();
            foreach (Take t in session.Data.Takes)
            {
                if (t.FileIndex == fileIndex) existing.Add(t);
            }

            // ---- 案の評価
            List<Hypothesis> hyps = new List<Hypothesis>();
            int firstCand = candOf[f0];
            for (int si = 0; si < startBounds.Count; si++)
            {
                int a = startBounds[si];
                int skipped = 0;
                if (firstCand >= 0 && candOf[a] >= 0) skipped = candOf[a] - firstCand;
                if (skipped > MaxSkippedCandidates) break;

                for (int ei = 0; ei < endBounds.Count; ei++)
                {
                    int b = endBounds[ei];
                    if (b < a) continue;
                    double sec = (double)(fe[b] - fs[a]) / sr;
                    if (sec > MaxSpanSec) break;
                    if (sec < 0.25) continue;

                    long cutS = fcs[a];
                    long cutE = fce[b];
                    bool overlap = false;
                    for (int q = 0; q < existing.Count; q++)
                    {
                        if (existing[q].Start < cutE && cutS < existing[q].End)
                        {
                            overlap = true;
                            break;
                        }
                    }
                    if (overlap) continue;

                    if (lineNorm.Length >= 6 && sec < 0.5 * perChar * lineNorm.Length) continue;

                    Hypothesis h = new Hypothesis();
                    h.A = a;
                    h.B = b;

                    double text = 0.0;
                    if (segs.Count > 0)
                    {
                        StringBuilder nt = new StringBuilder();
                        StringBuilder rw = new StringBuilder();
                        StringBuilder yt = new StringBuilder();
                        RangeText(segs, speech, fs[a], fe[b], 0L, nt, rw, useReading ? yt : null);
                        h.Tight = nt.ToString();
                        h.Raw = rw.ToString();
                        h.TightR = yt.ToString();
                        StringBuilder nw = new StringBuilder();
                        StringBuilder yw = new StringBuilder();
                        RangeText(segs, speech, fs[a], fe[b], tol, nw, null, useReading ? yw : null);
                        h.Wide = nw.ToString();
                        h.WideR = yw.ToString();

                        double t0 = LineMatcher.TextSimilarity(h.Tight, LineMatcher.BigramCounts(h.Tight), lineNorm, lineGrams);
                        double t1 = 0.0;
                        if (h.Wide.Length > 0 && !string.Equals(h.Wide, h.Tight, StringComparison.Ordinal))
                            t1 = LineMatcher.TextSimilarity(h.Wide, LineMatcher.BigramCounts(h.Wide), lineNorm, lineGrams) - WidePenalty;
                        text = Math.Max(0.0, Math.Max(t0, t1));

                        if (useReading && lineRead.Length > 0)
                        {
                            double r0 = LineMatcher.TextSimilarity(h.TightR, LineMatcher.BigramCounts(h.TightR), lineRead, lineReadGrams);
                            double r1 = 0.0;
                            if (h.WideR.Length > 0 && !string.Equals(h.WideR, h.TightR, StringComparison.Ordinal))
                                r1 = LineMatcher.TextSimilarity(h.WideR, LineMatcher.BigramCounts(h.WideR), lineRead, lineReadGrams) - WidePenalty;
                            text = Math.Max(text, Math.Max(r0, r1));
                        }
                    }
                    h.Text = text;

                    double score = Score(lineNorm, perChar, text, sec);

                    // 区切り候補の境目に合っているか
                    int ca = candOf[a];
                    int cb = candOf[b];
                    bool startAligned = ca >= 0 && Math.Abs(fs[a] - cands[ca].SpeechStart) <= 1;
                    bool endAligned = cb >= 0 && Math.Abs(fe[b] - cands[cb].SpeechEnd) <= 1;
                    if (!startAligned) score -= SplitPenalty;
                    if (!endAligned) score -= SplitPenalty;
                    if (startAligned && endAligned)
                    {
                        if (ca == cb) h.Kind = "区切り候補1つ";
                        else if (ca >= 0 && cb > ca) h.Kind = "区切り候補" + (cb - ca + 1) + "つを結合";
                        else h.Kind = "区切り候補の組み合わせ";
                    }
                    else
                    {
                        h.Kind = "区切り候補の途中で分割";
                    }

                    score -= SkipPenalty * skipped;

                    long gapBefore = a == 0 ? 2L * sr : fs[a] - fe[a - 1];
                    long gapAfter = b == fn - 1 ? 2L * sr : fs[b + 1] - fe[b];
                    double bq = (Math.Min(gapBefore, (long)sr) + Math.Min(gapAfter, (long)sr)) / (2.0 * sr);
                    score += BoundaryBonus * bq;

                    h.Score = Math.Max(0.0, score);
                    hyps.Add(h);
                }
            }

            if (hyps.Count == 0)
            {
                res.Message = "条件に合う範囲案が見つかりません(長さが合う、既存のテイクと重ならない範囲がありません)。";
                return res;
            }

            hyps.Sort(delegate (Hypothesis x, Hypothesis y)
            {
                int cmp = y.Score.CompareTo(x.Score);
                if (cmp != 0) return cmp;
                return x.A.CompareTo(y.A);
            });

            // ---- 上位の案を、取り出す(注意の判定つき)
            int take = Math.Min(Math.Max(1, maxProposals), hyps.Count);
            for (int i = 0; i < take; i++)
            {
                Hypothesis h = hyps[i];
                RangeProposal rp = new RangeProposal();
                rp.Start = fcs[h.A];
                rp.End = fce[h.B];
                rp.SpeechStart = fs[h.A];
                rp.SpeechEnd = fe[h.B];
                rp.Score = h.Score;
                rp.TextScore = h.Text;
                rp.Transcript = h.Raw;
                rp.Kind = h.Kind;

                List<string> notes = new List<string>();
                if (!res.HasTranscript)
                {
                    notes.Add("書き起こしがないため、長さだけで判断しています");
                }
                else if (h.Tight.Length == 0 && h.Wide.Length == 0)
                {
                    notes.Add("この範囲には、書き起こしがありません");
                }
                else
                {
                    string textForCheck = h.Wide.Length > h.Tight.Length ? h.Wide : h.Tight;
                    Dictionary<int, int> grams = LineMatcher.BigramCounts(textForCheck);
                    string readForCheck = h.WideR.Length > h.TightR.Length ? h.WideR : h.TightR;
                    Dictionary<int, int> readGrams = LineMatcher.BigramCounts(readForCheck);
                    if (lineIndex + 1 < lines.Count)
                    {
                        string nn = LineMatcher.Normalize(lines[lineIndex + 1].Text);
                        double tn = LineMatcher.TextSimilarity(textForCheck, grams, nn, LineMatcher.BigramCounts(nn));
                        if (useReading)
                        {
                            string nr = reader.Read(lines[lineIndex + 1].Text);
                            double tnr = LineMatcher.TextSimilarity(readForCheck, readGrams, nr, LineMatcher.BigramCounts(nr));
                            if (tnr > tn) tn = tnr;
                        }
                        if (tn >= h.Text + 0.15 && tn >= 0.5)
                            notes.Add("次のセリフ(" + (lineIndex + 2) + ")に近い内容です。このセリフが抜けているかもしれません");
                    }
                    if (lineIndex - 1 >= 0)
                    {
                        string pn = LineMatcher.Normalize(lines[lineIndex - 1].Text);
                        double tp = LineMatcher.TextSimilarity(textForCheck, grams, pn, LineMatcher.BigramCounts(pn));
                        if (useReading)
                        {
                            string pr = reader.Read(lines[lineIndex - 1].Text);
                            double tpr = LineMatcher.TextSimilarity(readForCheck, readGrams, pr, LineMatcher.BigramCounts(pr));
                            if (tpr > tp) tp = tpr;
                        }
                        if (tp >= 0.7 && tp >= h.Text + 0.10)
                            notes.Add("前のセリフ(" + lineIndex + ")に近い内容です。リテイクかもしれません");
                    }
                    if (h.Text < 0.45) notes.Add("文字の一致度が低いため、聞いて確認してください");
                }
                rp.Note = string.Join(" / ", notes.ToArray());
                res.Proposals.Add(rp);
            }
            return res;
        }
    }
}
