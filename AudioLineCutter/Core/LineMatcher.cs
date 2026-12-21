using System;
using System.Collections.Generic;
using System.Text;

namespace AudioLineCutter.Core
{
    /// <summary>照合の結果、1つの区切り候補に付ける区分。</summary>
    public enum MatchRole
    {
        /// <summary>該当するセリフがない(物音・雑談・NGの断片など)。</summary>
        None,
        /// <summary>そのセリフの、最後の(採用の候補になる)テイク。</summary>
        Main,
        /// <summary>同じセリフの、前のテイク(NG・録り直し前)。</summary>
        Earlier,
        /// <summary>そのセリフの断片(途中で止めたNGなど)らしいもの。</summary>
        Fragment,
        /// <summary>すでに、プロジェクトにテイクとして登録されている範囲。</summary>
        Existing
    }

    /// <summary>照合の設定。</summary>
    public sealed class MatchParams
    {
        /// <summary>既存のテイクを無視して、すべての候補を照合する(検証用。既存との一致を比べられる)。</summary>
        public bool IgnoreExisting = false;

        /// <summary>前のテイク(NG・録り直し前)も、既定で登録の対象(チェックあり)にする。</summary>
        public bool RegisterEarlier = true;

        /// <summary>これ以上の一致度なら、既定で登録の対象(チェックあり)にする。</summary>
        public double ApplyMinScore = 0.70;

        /// <summary>前のテイクのうち、これ未満の一致度のものは、断片として扱う。</summary>
        public double FragmentMinScore = 0.50;

        /// <summary>
        /// 一定の文字数以上のセリフが、話す速さから見てありえない短さの音(ページめくり・物音など)に当たらないようにする。
        /// 音のある長さが、(1文字あたりの秒数 x 文字数)のこの割合を下回ると、そのセリフには割り当てない。
        /// </summary>
        public double ShortGateRatio = 0.50;

        /// <summary>上の判定を行う、セリフの最小の文字数。</summary>
        public int ShortGateMinChars = 6;

        /// <summary>「最後のテイク」と同じセリフの前のテイクのうち、この割合(最高の一致度に対して)に満たないものは、断片として扱う。</summary>
        public double FragmentRatio = 0.60;

        // ---- 探索の細かい設定(通常は変更しない) ----
        public double Theta = 0.40;
        public double NextBonus = 0.18;
        public double SkipPenalty = 0.25;
        public double SkipCap = 1.5;
        public int MaxSkip = 8;
        public double RetakePenalty = 0.12;
        public double DistancePenalty = 0.03;
        public int RetakeLookback = 40;
        public double FarJumpMinScore = 0.70;
        public int BeamWidth = 80;
        /// <summary>書き起こしの時刻のずれを見込んで、候補の前後に、この秒数だけ広げた範囲の書き起こしも照合に使う。</summary>
        public double WideToleranceSec = 2.0;
        public double WidePenalty = 0.05;

        /// <summary>1つのセリフが、無音で分かれた複数の区切り候補になっているとき、つなげる候補の最大数(1にすると、結合しない)。</summary>
        public int MaxMergeSpan = 4;
        /// <summary>つなげる候補どうしの、音と音の間の最大の長さ(秒)。</summary>
        public double MaxMergeGapSec = 3.5;
        /// <summary>候補を1つつなげるごとに、評価から引く値(つなげなくても同じ評価なら、つなげない)。</summary>
        public double MergePenalty = 0.04;
    }

    /// <summary>照合の結果の1行(区切り候補1つ)。</summary>
    public sealed class MatchItem
    {
        public int CandidateIndex;
        public int FileIndex;

        /// <summary>切り出し範囲(ギャップ付き)。</summary>
        public long Start;
        public long End;

        /// <summary>音のある区間。</summary>
        public long SpeechStart;
        public long SpeechEnd;

        /// <summary>この候補に割り当てた書き起こし(表示用)。</summary>
        public string Transcript = "";

        public MatchRole Role = MatchRole.None;

        /// <summary>割り当てたセリフの番号(0始まり)。なければ-1。</summary>
        public int LineIndex = -1;

        /// <summary>一致度(0～1)。</summary>
        public double Score;

        /// <summary>登録の対象にするか(チェック)。</summary>
        public bool Apply;

        /// <summary>既存のテイクと重なる候補のとき、そのテイクのボイス名。</summary>
        public string ExistingVoice;

        /// <summary>「既存を無視」で照合したとき、既存のテイクのボイス名(比較用)。</summary>
        public string CompareVoice;

        /// <summary>補足(表示用)。</summary>
        public string Note = "";

        /// <summary>複数の区切り候補を結合した行のとき、元の候補(結合を解除するときに使う)。結合していなければ null。</summary>
        public List<MatchItem> Parts;

        public bool IsAssigned
        {
            get { return LineIndex >= 0 && (Role == MatchRole.Main || Role == MatchRole.Earlier || Role == MatchRole.Fragment); }
        }
    }

    /// <summary>照合の全体の結果。</summary>
    public sealed class MatchResult
    {
        public int FileIndex;
        public List<MatchItem> Items = new List<MatchItem>();
        public double RatePerChar;
        public int CandidateCount;
        public int SegmentCount;
        public int AnchorCount;
        public bool IgnoredExisting;
        /// <summary>読み仮名の変換について、利用者に知らせる内容(失敗したときなど)。</summary>
        public string ReadingNote = "";
        /// <summary>読み(ひらがな)にそろえた比較を、使ったか。</summary>
        public bool UsedReading;
        /// <summary>自動で結合した行の数。</summary>
        public int MergedCount;
        /// <summary>first 番目から len 個の、連続する区切り候補を、1つのセリフとみなしたときの評価(0～1)を返す(手動で結合したあとの再評価に使う)。</summary>
        public Func<int, int, int, double> SpanScorer;
        /// <summary>first 番目から len 個の、連続する区切り候補に、いちばん合うセリフの番号を返す(合うものがなければ -1)。</summary>
        public Func<int, int, int> BestLineForSpan;
    }

    /// <summary>
    /// 書き起こし(Whisper)の文字と、セリフ一覧を照合して、区切り候補ごとに、「どのセリフか」を判定する。
    /// 切り出しの位置は、無音検出の区切り候補(ギャップ付き)を、そのまま使う。
    /// </summary>
    public static class LineMatcher
    {
        // ------------------------------------------------------------ 文字の正規化・類似度

        /// <summary>
        /// 比較用に、文字を整える。全角・半角をそろえ、カタカナをひらがなにして、記号・空白を取り除く。
        /// (Whisperは、漢字をかな書きにすることがあるため、文字の種類の違いは、ある程度、そのまま残る)
        /// </summary>
        public static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string t;
            try
            {
                t = s.Normalize(NormalizationForm.FormKC);
            }
            catch (ArgumentException)
            {
                t = s;
            }

            StringBuilder sb = new StringBuilder(t.Length);
            for (int i = 0; i < t.Length; i++)
            {
                char ch = t[i];
                if (ch >= '\u30A1' && ch <= '\u30F6') ch = (char)(ch - 0x60);
                if (char.IsLetterOrDigit(ch) || ch == '\u30FC')
                    sb.Append(char.ToLowerInvariant(ch));
            }
            return sb.ToString();
        }

        internal static Dictionary<int, int> BigramCounts(string s)
        {
            Dictionary<int, int> d = new Dictionary<int, int>();
            if (s.Length == 0) return d;
            if (s.Length == 1)
            {
                d[s[0]] = 1;
                return d;
            }
            for (int i = 0; i + 1 < s.Length; i++)
            {
                int key = (s[i] << 16) | s[i + 1];
                int c;
                d.TryGetValue(key, out c);
                d[key] = c + 1;
            }
            return d;
        }

        private static int Lcs(string a, string b)
        {
            if (a.Length == 0 || b.Length == 0) return 0;
            int[] prev = new int[b.Length + 1];
            int[] cur = new int[b.Length + 1];
            for (int i = 0; i < a.Length; i++)
            {
                cur[0] = 0;
                char ca = a[i];
                for (int j = 0; j < b.Length; j++)
                {
                    if (ca == b[j]) cur[j + 1] = prev[j] + 1;
                    else cur[j + 1] = Math.Max(prev[j + 1], cur[j]);
                }
                int[] tmp = prev;
                prev = cur;
                cur = tmp;
            }
            return prev[b.Length];
        }

        /// <summary>2つの文字列の類似度(0～1)。2文字組のDice係数と、最長共通部分列の割合の平均。</summary>
        internal static double TextSimilarity(string a, Dictionary<int, int> ga, string b, Dictionary<int, int> gb)
        {
            if (a.Length == 0 || b.Length == 0) return 0.0;

            int inter = 0;
            int totalA = 0;
            int totalB = 0;
            foreach (KeyValuePair<int, int> kv in ga) totalA += kv.Value;
            foreach (KeyValuePair<int, int> kv in gb) totalB += kv.Value;
            foreach (KeyValuePair<int, int> kv in ga)
            {
                int cb;
                if (gb.TryGetValue(kv.Key, out cb)) inter += Math.Min(kv.Value, cb);
            }
            double dice = (totalA + totalB) > 0 ? 2.0 * inter / (totalA + totalB) : 0.0;

            int l = Lcs(a, b);
            double lcsF = 2.0 * l / (a.Length + b.Length);
            return 0.5 * (dice + lcsF);
        }

        // ------------------------------------------------------------ 書き起こしを、区切り候補に割り当てる

        /// <summary>書き起こしの1区間を、重なる候補に、音のある時間の割合で配る。</summary>
        private sealed class SegText
        {
            public long Start;
            public long End;
            public string Raw;
            public string Norm;
            public string Read = "";
        }

        private static int FirstCandidateEndingAfter(List<SilenceSegment> cands, long frame)
        {
            int lo = 0;
            int hi = cands.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (cands[mid].SpeechEnd <= frame) lo = mid + 1;
                else hi = mid;
            }
            return lo;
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

        private sealed class Share
        {
            public int Cand;
            public double Overlap;
        }

        /// <summary>
        /// 候補 k に割り当てる書き起こしを求める。tol(フレーム)だけ、候補の音のある区間を前後に広げて、重なる区間を拾う。
        /// 1つの区間が複数の候補にまたがるときは、音のある時間の割合で、文字を配る(境目は、少し重ねる)。
        /// </summary>
        private static void WindowText(List<SilenceSegment> cands, List<SegText> segs, int k, long tol,
            StringBuilder normOut, StringBuilder rawOut, StringBuilder readOut)
        {
            SilenceSegment c = cands[k];
            long ws = c.SpeechStart - tol;
            long we = c.SpeechEnd + tol;

            int first = FirstSegmentEndingAfter(segs, ws);
            for (int gi = first; gi < segs.Count; gi++)
            {
                SegText g = segs[gi];
                if (g.Start >= we) break;
                if (g.Norm.Length == 0) continue;

                // この区間と重なる候補(自分以外は、音のある区間そのもの。自分は、広げた範囲)
                List<Share> shares = new List<Share>();
                bool selfAdded = false;
                int lo = FirstCandidateEndingAfter(cands, g.Start);
                if (lo > k) lo = k;
                for (int kk = lo; kk < cands.Count; kk++)
                {
                    SilenceSegment cc = cands[kk];
                    long a;
                    long b;
                    if (kk == k)
                    {
                        a = ws;
                        b = we;
                    }
                    else
                    {
                        a = cc.SpeechStart;
                        b = cc.SpeechEnd;
                    }
                    if (a >= g.End && kk > k) break;
                    long ov = Math.Min(g.End, b) - Math.Max(g.Start, a);
                    if (ov > 0)
                    {
                        Share sh = new Share();
                        sh.Cand = kk;
                        sh.Overlap = ov;
                        shares.Add(sh);
                        if (kk == k) selfAdded = true;
                    }
                    else if (kk > k && cc.SpeechStart >= g.End)
                    {
                        break;
                    }
                }
                if (!selfAdded) continue;

                double total = 0.0;
                for (int s = 0; s < shares.Count; s++) total += shares[s].Overlap;
                if (total <= 0.0) continue;

                int n = g.Norm.Length;
                int rawLen = g.Raw.Length;
                bool multi = shares.Count > 1;
                int margin = multi ? (int)Math.Round(n * 0.06) + 1 : 0;
                double acc = 0.0;
                for (int s = 0; s < shares.Count; s++)
                {
                    double f0 = acc / total;
                    acc += shares[s].Overlap;
                    double f1 = acc / total;
                    if (shares[s].Cand != k) continue;

                    int a0 = (int)Math.Round(f0 * n);
                    int b0 = (int)Math.Round(f1 * n);
                    if (multi)
                    {
                        if (s > 0) a0 = Math.Max(0, a0 - margin);
                        if (s < shares.Count - 1) b0 = Math.Min(n, b0 + margin);
                    }
                    if (b0 > a0) normOut.Append(g.Norm, a0, b0 - a0);

                    if (rawOut != null && rawLen > 0)
                    {
                        int ra = (int)Math.Round(f0 * rawLen);
                        int rb = (int)Math.Round(f1 * rawLen);
                        if (rb > ra) rawOut.Append(g.Raw, ra, rb - ra);
                    }

                    if (readOut != null && g.Read.Length > 0)
                    {
                        int yn = g.Read.Length;
                        int ymargin = multi ? (int)Math.Round(yn * 0.06) + 1 : 0;
                        int ya = (int)Math.Round(f0 * yn);
                        int yb = (int)Math.Round(f1 * yn);
                        if (multi)
                        {
                            if (s > 0) ya = Math.Max(0, ya - ymargin);
                            if (s < shares.Count - 1) yb = Math.Min(yn, yb + ymargin);
                        }
                        if (yb > ya) readOut.Append(g.Read, ya, yb - ya);
                    }
                }
            }
        }

        // ------------------------------------------------------------ 探索(DP)

        private sealed class DpNode
        {
            public DpNode Prev;
            public int Cand;   // 先頭の候補の番号
            public int Len;    // つなげた候補の数(1 = 結合なし)
            public int Kind; // 0=該当なし 1=新しいセリフ 2=リテイク(前に出たセリフ) 3=既存テイクと重なる
            public int Line;
        }

        /// <summary>つなげた候補の、書き起こし(文字・読み)。</summary>
        private sealed class SpanData
        {
            public string Tight = "";
            public string ReadTight = "";
            public Dictionary<int, int> Grams;
            public Dictionary<int, int> ReadGrams;
        }

        private struct DpState
        {
            public double Score;
            public DpNode Node;
        }

        private struct Pending
        {
            public double Score;
            public DpNode Prev;
            public int Cand;
            public int Len;
            public int Kind;
            public int Line;
        }

        /// <summary>
        /// 区切り候補(silence.Segments)と書き起こしを、セリフ一覧と照合する。
        /// startHint: この音声ファイルの最初のセリフとして期待する番号(前の音声ファイルの続きなど)。わからなければ-1。
        /// </summary>
        public static MatchResult Run(ProjectSession session, int fileIndex, SilenceResult silence, MatchParams p, int startHint,
            ReadingConverter reader)
        {
            MatchResult result = new MatchResult();
            result.FileIndex = fileIndex;
            result.IgnoredExisting = p.IgnoreExisting;

            List<SilenceSegment> cands = silence.Segments;
            int n = cands.Count;
            result.CandidateCount = n;
            List<LineEntry> lines = session.Lines.Lines;
            int L = lines.Count;
            int rate = Math.Max(1, silence.SampleRate);

            // ---- 書き起こし
            List<SegText> segs = new List<SegText>();
            IList<TranscriptSegment> tr = session.TranscriptOf(fileIndex);
            for (int i = 0; i < tr.Count; i++)
            {
                SegText st = new SegText();
                st.Start = tr[i].Start;
                st.End = tr[i].End;
                st.Raw = tr[i].Text ?? "";
                st.Norm = Normalize(st.Raw);
                segs.Add(st);
            }
            result.SegmentCount = segs.Count;

            // ---- 読み(ひらがな)への変換(設定でオンのとき)
            bool useReading = false;
            if (reader != null)
            {
                try
                {
                    List<string> allTexts = new List<string>();
                    for (int j = 0; j < L; j++) allTexts.Add(lines[j].Text);
                    for (int i = 0; i < segs.Count; i++) allTexts.Add(segs[i].Raw);
                    reader.Prepare(allTexts);
                    for (int i = 0; i < segs.Count; i++) segs[i].Read = reader.Read(segs[i].Raw);
                    useReading = true;
                }
                catch (Exception ex)
                {
                    result.ReadingNote = "読み仮名の変換に失敗したため、文字のまま照合しました: " + ex.Message;
                }
            }
            result.UsedReading = useReading;

            // ---- セリフ(正規化・2文字組)
            string[] lineNorm = new string[L];
            Dictionary<int, int>[] lineGrams = new Dictionary<int, int>[L];
            Dictionary<int, List<int>> inverted = new Dictionary<int, List<int>>();
            for (int j = 0; j < L; j++)
            {
                lineNorm[j] = Normalize(lines[j].Text);
                lineGrams[j] = BigramCounts(lineNorm[j]);
                foreach (int key in lineGrams[j].Keys)
                {
                    List<int> post;
                    if (!inverted.TryGetValue(key, out post))
                    {
                        post = new List<int>();
                        inverted[key] = post;
                    }
                    post.Add(j);
                }
            }

            // ---- セリフの読み(2文字組つき)
            string[] lineRead = new string[L];
            Dictionary<int, int>[] lineReadGrams = new Dictionary<int, int>[L];
            Dictionary<int, List<int>> invertedRead = new Dictionary<int, List<int>>();
            for (int j = 0; j < L; j++)
            {
                lineRead[j] = useReading ? reader.Read(lines[j].Text) : "";
                lineReadGrams[j] = BigramCounts(lineRead[j]);
                if (!useReading) continue;
                foreach (int key in lineReadGrams[j].Keys)
                {
                    List<int> post;
                    if (!invertedRead.TryGetValue(key, out post))
                    {
                        post = new List<int>();
                        invertedRead[key] = post;
                    }
                    post.Add(j);
                }
            }

            // ---- 候補ごとの書き起こし(音のある区間のみ / 前後に広げた範囲)
            long tolFrames = (long)Math.Round(p.WideToleranceSec * rate);
            string[] textTight = new string[n];
            string[] textWide = new string[n];
            string[] textRaw = new string[n];
            Dictionary<int, int>[] gramsTight = new Dictionary<int, int>[n];
            Dictionary<int, int>[] gramsWide = new Dictionary<int, int>[n];
            string[] readTight = new string[n];
            string[] readWide = new string[n];
            Dictionary<int, int>[] gramsReadTight = new Dictionary<int, int>[n];
            Dictionary<int, int>[] gramsReadWide = new Dictionary<int, int>[n];
            for (int i = 0; i < n; i++)
            {
                StringBuilder nb = new StringBuilder();
                StringBuilder rb = new StringBuilder();
                StringBuilder yb = new StringBuilder();
                WindowText(cands, segs, i, 0L, nb, rb, useReading ? yb : null);
                textTight[i] = nb.ToString();
                textRaw[i] = rb.ToString();
                readTight[i] = yb.ToString();

                StringBuilder nw = new StringBuilder();
                StringBuilder yw = new StringBuilder();
                WindowText(cands, segs, i, tolFrames, nw, null, useReading ? yw : null);
                textWide[i] = nw.ToString();
                readWide[i] = yw.ToString();

                gramsTight[i] = BigramCounts(textTight[i]);
                gramsWide[i] = BigramCounts(textWide[i]);
                gramsReadTight[i] = BigramCounts(readTight[i]);
                gramsReadWide[i] = BigramCounts(readWide[i]);
            }

            // ---- 既存テイクとの対応(固定する候補)
            int[] anchorLine = new int[n]; // -1=固定なし, -2=一覧にないボイス名のテイクと重なる, 0以上=そのセリフ
            string[] anchorVoice = new string[n];
            Guid[] anchorTake = new Guid[n];
            for (int i = 0; i < n; i++) anchorLine[i] = -1;
            for (int i = 0; i < n; i++)
            {
                SilenceSegment c = cands[i];
                long speechLen = Math.Max(1L, c.SpeechEnd - c.SpeechStart);
                long bestOv = 0;
                Take bestTake = null;
                foreach (Take t in session.Data.Takes)
                {
                    if (t.FileIndex != fileIndex) continue;
                    long ov = Math.Min(t.End, c.SpeechEnd) - Math.Max(t.Start, c.SpeechStart);
                    if (ov > bestOv)
                    {
                        bestOv = ov;
                        bestTake = t;
                    }
                }
                if (bestTake != null && bestOv * 2 >= speechLen)
                {
                    anchorVoice[i] = bestTake.Voice;
                    anchorTake[i] = bestTake.Id;
                    int li = session.LineIndexOf(bestTake.Voice);
                    anchorLine[i] = li >= 0 ? li : -2;
                }
            }

            // ---- 類似度(キャッシュ付き)
            Dictionary<long, double> textSimCache = new Dictionary<long, double>();
            Func<int, int, double> textSim = delegate (int i, int j)
            {
                long key = (long)i * L + j;
                double v;
                if (textSimCache.TryGetValue(key, out v)) return v;
                double t0 = TextSimilarity(textTight[i], gramsTight[i], lineNorm[j], lineGrams[j]);
                double t1 = 0.0;
                if (textWide[i].Length > 0 && !string.Equals(textWide[i], textTight[i], StringComparison.Ordinal))
                    t1 = TextSimilarity(textWide[i], gramsWide[i], lineNorm[j], lineGrams[j]) - p.WidePenalty;
                v = Math.Max(0.0, Math.Max(t0, t1));
                if (useReading && lineRead[j].Length > 0)
                {
                    double r0 = TextSimilarity(readTight[i], gramsReadTight[i], lineRead[j], lineReadGrams[j]);
                    double r1 = 0.0;
                    if (readWide[i].Length > 0 && !string.Equals(readWide[i], readTight[i], StringComparison.Ordinal))
                        r1 = TextSimilarity(readWide[i], gramsReadWide[i], lineRead[j], lineReadGrams[j]) - p.WidePenalty;
                    v = Math.Max(v, Math.Max(r0, r1));
                }
                textSimCache[key] = v;
                return v;
            };

            // ---- 各候補の「文字が近いセリフ」の上位(遠いセリフへ飛ぶとき・開始位置の探索用)
            List<int>[] strong = new List<int>[n];
            for (int i = 0; i < n; i++)
            {
                strong[i] = new List<int>();
                if (textTight[i].Length < 4 && textWide[i].Length < 4 && readTight[i].Length < 4 && readWide[i].Length < 4) continue;
                Dictionary<int, int> counts = new Dictionary<int, int>();
                Dictionary<int, int> src = gramsWide[i].Count >= gramsTight[i].Count ? gramsWide[i] : gramsTight[i];
                AccumulateCounts(src, inverted, L, counts);
                if (useReading)
                {
                    Dictionary<int, int> srcRead = gramsReadWide[i].Count >= gramsReadTight[i].Count ? gramsReadWide[i] : gramsReadTight[i];
                    AccumulateCounts(srcRead, invertedRead, L, counts);
                }
                List<KeyValuePair<int, int>> ranked = new List<KeyValuePair<int, int>>(counts);
                ranked.Sort(delegate (KeyValuePair<int, int> x, KeyValuePair<int, int> y)
                {
                    int cmp = y.Value.CompareTo(x.Value);
                    return cmp != 0 ? cmp : x.Key.CompareTo(y.Key);
                });
                int take = Math.Min(6, ranked.Count);
                for (int q = 0; q < take; q++)
                {
                    int j = ranked[q].Key;
                    if (lineNorm[j].Length < 6) continue;
                    if (textSim(i, j) >= p.FarJumpMinScore) strong[i].Add(j);
                }
            }

            // ---- 話す速さ(1文字あたりの秒数)を、確かな一致から推定
            List<double> speeds = new List<double>();
            for (int i = 0; i < n; i++)
            {
                double sec = (double)(cands[i].SpeechEnd - cands[i].SpeechStart) / rate;
                int j = -1;
                if (anchorLine[i] >= 0) j = anchorLine[i];
                else if (strong[i].Count > 0) j = strong[i][0];
                if (j < 0 || lineNorm[j].Length < 10) continue;
                if (anchorLine[i] < 0 && textSim(i, j) < 0.80) continue;
                speeds.Add(Math.Max(0.0, sec - 0.3) / lineNorm[j].Length);
            }
            double perChar = 0.22;
            if (speeds.Count >= 5)
            {
                speeds.Sort();
                perChar = speeds[speeds.Count / 2];
                if (perChar < 0.12) perChar = 0.12;
                if (perChar > 0.45) perChar = 0.45;
            }
            result.RatePerChar = perChar;

            Dictionary<long, double> scoreCache = new Dictionary<long, double>();
            Func<int, int, double> score = delegate (int i, int j)
            {
                long key = (long)i * L + j;
                double v;
                if (scoreCache.TryGetValue(key, out v)) return v;
                double t = textSim(i, j);
                double sec = (double)(cands[i].SpeechEnd - cands[i].SpeechStart) / rate;
                if (lineNorm[j].Length >= p.ShortGateMinChars && sec < p.ShortGateRatio * perChar * lineNorm[j].Length)
                {
                    scoreCache[key] = 0.0;
                    return 0.0;
                }
                double expect = 0.5 + perChar * lineNorm[j].Length;
                double r = Math.Log(Math.Max(0.2, sec) / expect);
                double ds = Math.Exp(-r * r / (2.0 * 0.6 * 0.6));
                int len = lineNorm[j].Length;
                double w = len <= 3 ? 0.40 : (len <= 6 ? 0.20 : 0.08);
                v = (1.0 - w) * t + w * ds;
                scoreCache[key] = v;
                return v;
            };

            // ---- 結合できる区切り候補(連続する候補を、1つのセリフとして扱う)
            bool[] anchored = new bool[n];
            for (int i = 0; i < n; i++) anchored[i] = anchorLine[i] != -1 && !p.IgnoreExisting;
            int[] spanMax = new int[n];
            long maxGapFrames = (long)Math.Round(p.MaxMergeGapSec * rate);
            for (int i = 0; i < n; i++)
            {
                int m = 1;
                if (!anchored[i])
                {
                    while (m < p.MaxMergeSpan && i + m < n && !anchored[i + m] &&
                           cands[i + m].SpeechStart - cands[i + m - 1].SpeechEnd <= maxGapFrames) m++;
                }
                spanMax[i] = m;
            }

            Dictionary<long, SpanData> spanCache = new Dictionary<long, SpanData>();
            Func<int, int, SpanData> getSpan = delegate (int i, int len)
            {
                long key = (long)i * 16 + len;
                SpanData sd;
                if (spanCache.TryGetValue(key, out sd)) return sd;
                StringBuilder tb = new StringBuilder();
                StringBuilder yb = new StringBuilder();
                for (int q = i; q < i + len; q++)
                {
                    tb.Append(textTight[q]);
                    yb.Append(readTight[q]);
                }
                sd = new SpanData();
                sd.Tight = tb.ToString();
                sd.ReadTight = yb.ToString();
                sd.Grams = BigramCounts(sd.Tight);
                sd.ReadGrams = BigramCounts(sd.ReadTight);
                spanCache[key] = sd;
                return sd;
            };

            Dictionary<long, double> spanScoreCache = new Dictionary<long, double>();
            Func<int, int, int, double> spanScore = delegate (int i, int len, int j)
            {
                if (len == 1) return score(i, j);
                long key = ((long)i * 16 + len) * L + j;
                double v;
                if (spanScoreCache.TryGetValue(key, out v)) return v;
                SpanData sd = getSpan(i, len);
                double t = TextSimilarity(sd.Tight, sd.Grams, lineNorm[j], lineGrams[j]);
                if (useReading && lineRead[j].Length > 0)
                    t = Math.Max(t, TextSimilarity(sd.ReadTight, sd.ReadGrams, lineRead[j], lineReadGrams[j]));
                double sec = (double)(cands[i + len - 1].SpeechEnd - cands[i].SpeechStart) / rate;
                int lineLen = lineNorm[j].Length;
                if (lineLen >= p.ShortGateMinChars && sec < p.ShortGateRatio * perChar * lineLen)
                {
                    spanScoreCache[key] = 0.0;
                    return 0.0;
                }
                double expect = 0.5 + perChar * lineLen;
                double r = Math.Log(Math.Max(0.2, sec) / expect);
                double ds = Math.Exp(-r * r / (2.0 * 0.6 * 0.6));
                double w = lineLen <= 3 ? 0.40 : (lineLen <= 6 ? 0.20 : 0.08);
                v = (1.0 - w) * t + w * ds - p.MergePenalty * (len - 1);
                if (v < 0.0) v = 0.0;
                spanScoreCache[key] = v;
                return v;
            };

            result.SpanScorer = spanScore;
            result.BestLineForSpan = delegate (int first, int len)
            {
                int bestLine = -1;
                double best = p.Theta;
                for (int j = 0; j < L; j++)
                {
                    double v = spanScore(first, len, j);
                    if (v > best)
                    {
                        best = v;
                        bestLine = j;
                    }
                }
                return bestLine;
            };

            // ---- 探索
            Dictionary<int, Pending>[] pend = new Dictionary<int, Pending>[n + 1];
            for (int i = 0; i <= n; i++) pend[i] = new Dictionary<int, Pending>();
            Offer(pend[0], -1, 0.0, null, 0, -1, 0, 0);
            if (startHint >= 1 && startHint < L) Offer(pend[0], startHint - 1, 0.0, null, 0, -1, 0, 0);

            Dictionary<int, DpState> layer = new Dictionary<int, DpState>();
            for (int i = 0; i <= n; i++)
            {
                // 上位だけを残して、経路の記録(ノード)を作る
                List<KeyValuePair<int, Pending>> list = new List<KeyValuePair<int, Pending>>(pend[i]);
                list.Sort(delegate (KeyValuePair<int, Pending> x, KeyValuePair<int, Pending> y)
                {
                    int cmp = y.Value.Score.CompareTo(x.Value.Score);
                    return cmp != 0 ? cmp : x.Key.CompareTo(y.Key);
                });
                int keep = Math.Min(list.Count, Math.Max(10, p.BeamWidth));
                layer = new Dictionary<int, DpState>();
                for (int q = 0; q < keep; q++)
                {
                    Pending pd = list[q].Value;
                    DpNode node = null;
                    if (pd.Len > 0)
                    {
                        node = new DpNode();
                        node.Prev = pd.Prev;
                        node.Cand = pd.Cand;
                        node.Len = pd.Len;
                        node.Kind = pd.Kind;
                        node.Line = pd.Line;
                    }
                    DpState ns;
                    ns.Score = pd.Score;
                    ns.Node = node;
                    layer[list[q].Key] = ns;
                }
                pend[i] = null;
                if (i == n) break;

                Dictionary<int, Pending> next = pend[i + 1];
                foreach (KeyValuePair<int, DpState> kv in layer)
                {
                    int ptr = kv.Key;
                    DpState st = kv.Value;

                    if (anchorLine[i] >= 0 && !p.IgnoreExisting)
                    {
                        int np = Math.Max(ptr, anchorLine[i]);
                        Offer(next, np, st.Score, st.Node, 3, anchorLine[i], i, 1);
                        continue;
                    }
                    if (anchorLine[i] == -2 && !p.IgnoreExisting)
                    {
                        // 一覧にないボイス名のテイクと重なる候補は、照合の対象にしない
                        Offer(next, ptr, st.Score, st.Node, 3, -1, i, 1);
                        continue;
                    }

                    // 該当なし
                    Offer(next, ptr, st.Score, st.Node, 0, -1, i, 1);

                    for (int len = 1; len <= spanMax[i]; len++)
                    {
                        Dictionary<int, Pending> target = pend[i + len];

                        // 新しいセリフ
                        int hiLine;
                        if (ptr >= 0) hiLine = Math.Min(L - 1, ptr + 1 + p.MaxSkip);
                        else hiLine = Math.Min(L - 1, p.MaxSkip);
                        for (int j = ptr + 1; j <= hiLine; j++)
                        {
                            double sc = spanScore(i, len, j) - p.Theta;
                            if (ptr >= 0)
                            {
                                if (j == ptr + 1) sc += p.NextBonus;
                                else sc -= p.SkipPenalty * (j - ptr - 1);
                            }
                            else if (startHint >= 0 && j == startHint)
                            {
                                sc += p.NextBonus;
                            }
                            Offer(target, j, st.Score + sc, st.Node, 1, j, i, len);
                        }
                        if (len == 1)
                        {
                            for (int q = 0; q < strong[i].Count; q++)
                            {
                                int j = strong[i][q];
                                if (j <= hiLine || j <= ptr) continue;
                                double skip = ptr >= 0 ? Math.Min(p.SkipCap, p.SkipPenalty * (j - ptr - 1)) : 0.0;
                                double sc = score(i, j) - p.Theta - skip;
                                Offer(target, j, st.Score + sc, st.Node, 1, j, i, 1);
                            }
                        }

                        // リテイク(前に出たセリフの録り直し)
                        if (ptr >= 0)
                        {
                            int loLine = Math.Max(0, ptr - p.RetakeLookback);
                            for (int j = loLine; j <= ptr; j++)
                            {
                                double sc = spanScore(i, len, j) - p.Theta - p.RetakePenalty - p.DistancePenalty * (ptr - j);
                                Offer(target, ptr, st.Score + sc, st.Node, 2, j, i, len);
                            }
                        }
                    }
                }
            }

            // ---- 最良の経路をたどる
            DpNode last = null;
            double bestScore = double.NegativeInfinity;
            foreach (KeyValuePair<int, DpState> kv in layer)
            {
                if (kv.Value.Score > bestScore)
                {
                    bestScore = kv.Value.Score;
                    last = kv.Value.Node;
                }
            }
            int[] kind = new int[n];
            int[] line = new int[n];
            int[] spanLen = new int[n];
            for (int i = 0; i < n; i++)
            {
                kind[i] = 0;
                line[i] = -1;
                spanLen[i] = 1;
            }
            for (DpNode nd = last; nd != null; nd = nd.Prev)
            {
                kind[nd.Cand] = nd.Kind;
                line[nd.Cand] = nd.Line;
                spanLen[nd.Cand] = nd.Len;
            }

            // ---- 候補ごとの行(結合する前)
            MatchItem[] baseItems = new MatchItem[n];
            for (int i = 0; i < n; i++)
            {
                SilenceSegment c = cands[i];
                MatchItem it = new MatchItem();
                it.CandidateIndex = i;
                it.FileIndex = fileIndex;
                it.Start = c.CutStart;
                it.End = c.CutEnd;
                it.SpeechStart = c.SpeechStart;
                it.SpeechEnd = c.SpeechEnd;
                it.Transcript = textRaw[i];

                if (anchored[i])
                {
                    it.Role = MatchRole.Existing;
                    it.ExistingVoice = anchorVoice[i];
                    it.LineIndex = anchorLine[i] >= 0 ? anchorLine[i] : -1;
                    it.Apply = false;
                    result.AnchorCount++;
                }
                else if (anchorLine[i] != -1)
                {
                    it.CompareVoice = anchorVoice[i];
                }
                baseItems[i] = it;
            }

            // ---- 結果の行を作る(結合した候補は、1行にまとめる)
            for (int i = 0; i < n; )
            {
                MatchItem it = baseItems[i];
                int len = spanLen[i];
                bool assigned = !anchored[i] && (kind[i] == 1 || kind[i] == 2);

                if (assigned && len > 1)
                {
                    List<MatchItem> parts = new List<MatchItem>();
                    for (int q = i; q < i + len; q++) parts.Add(baseItems[q]);
                    MatchItem merged = JoinParts(parts);
                    merged.LineIndex = line[i];
                    merged.Score = spanScore(i, len, line[i]);
                    merged.Role = MatchRole.Earlier; // あとで、セリフごとに決め直す
                    result.Items.Add(merged);
                    result.MergedCount++;
                    i += len;
                    continue;
                }

                if (assigned)
                {
                    it.LineIndex = line[i];
                    it.Score = score(i, line[i]);
                    it.Role = MatchRole.Earlier; // あとで、セリフごとに決め直す
                }
                result.Items.Add(it);
                i++;
            }

            Classify(session, result, p);
            return result;
        }

        /// <summary>複数の区切り候補(連続しているもの)を、1つの行にまとめる。元の候補は、Parts に残す(結合の解除に使う)。</summary>
        private static MatchItem JoinParts(List<MatchItem> parts)
        {
            MatchItem first = parts[0];
            MatchItem last = parts[parts.Count - 1];
            MatchItem m = new MatchItem();
            m.CandidateIndex = first.CandidateIndex;
            m.FileIndex = first.FileIndex;
            m.Start = first.Start;
            m.End = last.End;
            m.SpeechStart = first.SpeechStart;
            m.SpeechEnd = last.SpeechEnd;

            StringBuilder tb = new StringBuilder();
            for (int q = 0; q < parts.Count; q++)
            {
                if (parts[q].Transcript.Length == 0) continue;
                if (tb.Length > 0) tb.Append(' ');
                tb.Append(parts[q].Transcript);
                if (m.CompareVoice == null && parts[q].CompareVoice != null) m.CompareVoice = parts[q].CompareVoice;
            }
            m.Transcript = tb.ToString();
            if (m.CompareVoice == null)
            {
                for (int q = 0; q < parts.Count; q++)
                {
                    if (parts[q].CompareVoice != null)
                    {
                        m.CompareVoice = parts[q].CompareVoice;
                        break;
                    }
                }
            }
            m.Parts = parts;
            return m;
        }

        /// <summary>
        /// 手動で、連続する行を、1行に結合する(結果の画面から使う)。結合済みの行を含むときは、元の候補にほどいてから、まとめる。
        /// セリフの割り当ては、含まれる行のうち、一致度が最も高いものを引き継ぐ(なければ、割り当てなし)。
        /// </summary>
        public static MatchItem MergeItems(List<MatchItem> items, MatchResult result, MatchParams p)
        {
            List<MatchItem> flat = new List<MatchItem>();
            MatchItem best = null;
            foreach (MatchItem it in items)
            {
                if (it.IsAssigned && (best == null || it.Score > best.Score)) best = it;
                if (it.Parts != null) flat.AddRange(it.Parts);
                else flat.Add(it);
            }
            MatchItem merged = JoinParts(flat);

            // 結合した範囲(連続する区切り候補)で、あらためて、セリフと一致度を求める
            bool contiguous = flat.Count <= 12;
            for (int k = 1; k < flat.Count && contiguous; k++)
            {
                if (flat[k].CandidateIndex != flat[0].CandidateIndex + k) contiguous = false;
            }
            if (contiguous && result != null && result.SpanScorer != null && result.BestLineForSpan != null)
            {
                int first = flat[0].CandidateIndex;
                int len = flat.Count;
                int chosen = -1;
                double chosenScore = -1.0;
                foreach (MatchItem it in items)
                {
                    if (!it.IsAssigned) continue;
                    double v = result.SpanScorer(first, len, it.LineIndex);
                    if (v > chosenScore)
                    {
                        chosenScore = v;
                        chosen = it.LineIndex;
                    }
                }
                if (chosen < 0)
                {
                    chosen = result.BestLineForSpan(first, len);
                    if (chosen >= 0) chosenScore = result.SpanScorer(first, len, chosen);
                }
                if (chosen >= 0)
                {
                    merged.LineIndex = chosen;
                    merged.Score = chosenScore;
                    merged.Role = MatchRole.Earlier;
                    merged.Apply = chosenScore >= p.ApplyMinScore;
                }
            }
            else if (best != null)
            {
                merged.LineIndex = best.LineIndex;
                merged.Score = Math.Max(best.Score, 0.75);
                merged.Role = MatchRole.Earlier;
                merged.Apply = true;
            }
            merged.Note = "手動で結合(候補 " + flat.Count + " 件)";
            return merged;
        }

        /// <summary>結合した行を、元の区切り候補の行にほどく。</summary>
        public static List<MatchItem> UnmergeItem(MatchItem merged)
        {
            List<MatchItem> list = new List<MatchItem>();
            if (merged.Parts == null)
            {
                list.Add(merged);
                return list;
            }
            foreach (MatchItem part in merged.Parts)
            {
                part.Role = part.ExistingVoice != null ? MatchRole.Existing : MatchRole.None;
                part.LineIndex = -1;
                part.Score = 0.0;
                part.Apply = false;
                part.Note = "";
                list.Add(part);
            }
            return list;
        }

        /// <summary>候補の2文字組が、どのセリフに、いくつ含まれるかを、数える。</summary>
        private static void AccumulateCounts(Dictionary<int, int> src, Dictionary<int, List<int>> inverted, int lineCount,
            Dictionary<int, int> counts)
        {
            foreach (int key in src.Keys)
            {
                List<int> post;
                if (!inverted.TryGetValue(key, out post)) continue;
                if (post.Count > lineCount / 3 + 20) continue; // どこにでもある文字の並びは、手がかりにしない
                for (int q = 0; q < post.Count; q++)
                {
                    int c0;
                    counts.TryGetValue(post[q], out c0);
                    counts[post[q]] = c0 + 1;
                }
            }
        }

        private static void Offer(Dictionary<int, Pending> next, int ptr, double score, DpNode prev, int kind, int line,
            int cand, int len)
        {
            Pending cur;
            if (next.TryGetValue(ptr, out cur) && cur.Score >= score) return;
            Pending pd;
            pd.Score = score;
            pd.Prev = prev;
            pd.Cand = cand;
            pd.Len = len;
            pd.Kind = kind;
            pd.Line = line;
            next[ptr] = pd;
        }

        /// <summary>
        /// 同じセリフに割り当てられた候補のうち、最後の(一致度が十分な)ものを「最後のテイク」とし、
        /// それより前のものを「前のテイク」、一致度が低いものを「断片」にする。登録の対象(チェック)の既定も、ここで決める。
        /// </summary>
        public static void Classify(ProjectSession session, MatchResult result, MatchParams p)
        {
            Dictionary<int, List<MatchItem>> byLine = new Dictionary<int, List<MatchItem>>();
            foreach (MatchItem it in result.Items)
            {
                if (it.Role == MatchRole.Existing || it.Role == MatchRole.None) continue;
                if (it.LineIndex < 0) continue;
                List<MatchItem> list;
                if (!byLine.TryGetValue(it.LineIndex, out list))
                {
                    list = new List<MatchItem>();
                    byLine[it.LineIndex] = list;
                }
                list.Add(it);
            }

            foreach (KeyValuePair<int, List<MatchItem>> kv in byLine)
            {
                ClassifyLineItems(session, result, p, kv.Key, kv.Value, true);
            }

            foreach (MatchItem it in result.Items)
            {
                if (it.Role == MatchRole.None || it.Role == MatchRole.Existing) it.Apply = false;
            }
        }

        /// <summary>
        /// 手動でセリフの割り当てを変えたあとに、そのセリフ1つぶんだけ、区分を付け直す。
        /// 登録の対象(チェック)は、変えない。
        /// </summary>
        public static void ReclassifyLine(ProjectSession session, MatchResult result, MatchParams p, int lineIndex)
        {
            if (lineIndex < 0) return;
            List<MatchItem> list = new List<MatchItem>();
            foreach (MatchItem it in result.Items)
            {
                if (it.LineIndex != lineIndex) continue;
                if (it.Role == MatchRole.Main || it.Role == MatchRole.Earlier || it.Role == MatchRole.Fragment) list.Add(it);
            }
            if (list.Count == 0) return;
            ClassifyLineItems(session, result, p, lineIndex, list, false);
        }

        private static void ClassifyLineItems(ProjectSession session, MatchResult result, MatchParams p,
            int lineIndex, List<MatchItem> list, bool resetApply)
        {
            list.Sort(delegate (MatchItem a, MatchItem b) { return a.Start.CompareTo(b.Start); });

            double maxScore = 0.0;
            foreach (MatchItem it in list)
            {
                if (it.Score > maxScore) maxScore = it.Score;
            }

            int mainIdx = -1;
            for (int q = list.Count - 1; q >= 0; q--)
            {
                if (list[q].Score >= p.FragmentRatio * maxScore)
                {
                    mainIdx = q;
                    break;
                }
            }

            string voice = session.Lines.Lines[lineIndex].VoiceName;
            bool hasExisting = session.TakesFor(voice).Count > 0 && !result.IgnoredExisting;

            for (int q = 0; q < list.Count; q++)
            {
                MatchItem it = list[q];
                if (q == mainIdx) it.Role = MatchRole.Main;
                else if (it.Score < p.FragmentRatio * maxScore || it.Score < p.FragmentMinScore) it.Role = MatchRole.Fragment;
                else it.Role = MatchRole.Earlier;

                if (!resetApply) continue;

                bool apply;
                if (it.Role == MatchRole.Main) apply = it.Score >= p.ApplyMinScore;
                else if (it.Role == MatchRole.Earlier) apply = p.RegisterEarlier && it.Score >= p.ApplyMinScore;
                else apply = false;

                it.Note = it.Parts != null ? "候補 " + it.Parts.Count + " 件を結合" : "";
                if (hasExisting)
                {
                    apply = false;
                    it.Note = (it.Note.Length > 0 ? it.Note + " / " : "") + "このセリフには既存のテイクがあります";
                }
                it.Apply = apply;
            }
        }
    }
}
