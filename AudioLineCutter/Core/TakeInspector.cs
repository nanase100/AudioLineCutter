using System;
using System.Collections.Generic;
using System.Text;

namespace AudioLineCutter.Core
{
    /// <summary>検品で見つかった、確認したほうがよい点の種類。</summary>
    public enum InspectionKind
    {
        NoTake,
        TextMismatch,
        TooShort,
        TooLong,
        OrderInversion
    }

    /// <summary>検品の結果の1件。</summary>
    public sealed class InspectionItem
    {
        public InspectionKind Kind;
        public int LineIndex = -1;
        public string Voice = "";
        /// <summary>対象のテイク(テイクのないセリフでは、Guid.Empty)。</summary>
        public Guid TakeId = Guid.Empty;
        public int FileIndex = -1;
        public long Start;
        public long End;
        public string Detail = "";
        public string LineText = "";
        public string Transcript = "";
        /// <summary>書き起こしとセリフの一致度(0～1)。該当しない種類では -1。</summary>
        public double Score = -1.0;

        public string KindText
        {
            get
            {
                switch (Kind)
                {
                    case InspectionKind.NoTake: return "テイクなし";
                    case InspectionKind.TextMismatch: return "文字の不一致?";
                    case InspectionKind.TooShort: return "短すぎ?";
                    case InspectionKind.TooLong: return "長すぎ?";
                    case InspectionKind.OrderInversion: return "順序の逆転?";
                    default: return "";
                }
            }
        }
    }

    /// <summary>
    /// 確定したテイク(採用テイク)を、あらためて点検して、取り違えや抜けの疑いがあるものを一覧にする。
    /// 点検するもの: テイクのないセリフ / 書き起こしとセリフの文字の不一致 / 長さの異常 / セリフ順の逆転。
    /// 音声ファイルを開かなくても、プロジェクトの内容(確定した範囲と、書き起こし)だけで、動く。
    /// </summary>
    public static class TakeInspector
    {
        /// <summary>これ未満の一致度のテイクを、「文字の不一致」として知らせる。</summary>
        public const double TextThreshold = 0.50;
        /// <summary>文字数の少ないセリフは、書き起こしでの判定が不安定なため、点検しない。</summary>
        public const int MinCharsForText = 4;
        public const int MinCharsForLength = 8;
        public const double ShortRatio = 0.45;
        public const double LongRatio = 2.5;

        private sealed class SegInfo
        {
            public long Start;
            public long End;
            public string Raw = "";
            public string Norm = "";
            public string Read = "";
        }

        private static void AppendSlice(StringBuilder sb, string text, double f0, double f1, bool margin)
        {
            if (sb == null || string.IsNullOrEmpty(text)) return;
            int n = text.Length;
            int m = margin ? (int)Math.Round(n * 0.06) + 1 : 0;
            int a = (int)Math.Round(f0 * n);
            int b = (int)Math.Round(f1 * n);
            if (f0 > 0.001) a = Math.Max(0, a - m);
            if (f1 < 0.999) b = Math.Min(n, b + m);
            if (b > a) sb.Append(text, a, b - a);
        }

        /// <summary>範囲 [s, e](前後に tol 広げる)に対応する書き起こしの文字を、時間に比例して切り出す。</summary>
        private static void Slice(List<SegInfo> segs, long s, long e, long tol, StringBuilder norm, StringBuilder read, StringBuilder raw)
        {
            long ws = s - tol;
            long we = e + tol;
            for (int i = 0; i < segs.Count; i++)
            {
                SegInfo g = segs[i];
                if (g.End <= ws || g.Start >= we) continue;
                long len = g.End - g.Start;
                if (len <= 0) continue;
                long a = Math.Max(g.Start, ws);
                long b = Math.Min(g.End, we);
                double f0 = (double)(a - g.Start) / len;
                double f1 = (double)(b - g.Start) / len;
                AppendSlice(norm, g.Norm, f0, f1, true);
                AppendSlice(read, g.Read, f0, f1, true);
                AppendSlice(raw, g.Raw, f0, f1, false);
            }
        }

        private static double Similarity(string a, string b)
        {
            if (a.Length == 0 || b.Length == 0) return 0.0;
            return LineMatcher.TextSimilarity(a, LineMatcher.BigramCounts(a), b, LineMatcher.BigramCounts(b));
        }

        /// <param name="sampleRate">範囲の前後の許容(約2秒)を、フレームにするための値。</param>
        /// <param name="reader">読み仮名の変換(使わないときは null)。</param>
        public static List<InspectionItem> Inspect(ProjectSession session, int sampleRate, ReadingConverter reader, out string note)
        {
            note = "";
            List<InspectionItem> items = new List<InspectionItem>();
            List<LineEntry> lines = session.Lines.Lines;
            int L = lines.Count;
            int rate = sampleRate > 0 ? sampleRate : 44100;

            string[] lineNorm = new string[L];
            string[] lineRead = new string[L];
            for (int j = 0; j < L; j++) lineNorm[j] = LineMatcher.Normalize(lines[j].Text);

            // ---- 書き起こし(ファイルごと)
            int fileCount = session.Data.Audio.Count;
            List<SegInfo>[] segsByFile = new List<SegInfo>[fileCount];
            for (int f = 0; f < fileCount; f++)
            {
                segsByFile[f] = new List<SegInfo>();
                IList<TranscriptSegment> tr = session.TranscriptOf(f);
                for (int i = 0; i < tr.Count; i++)
                {
                    SegInfo g = new SegInfo();
                    g.Start = tr[i].Start;
                    g.End = tr[i].End;
                    g.Raw = tr[i].Text ?? "";
                    g.Norm = LineMatcher.Normalize(g.Raw);
                    segsByFile[f].Add(g);
                }
            }

            bool useReading = false;
            if (reader != null)
            {
                try
                {
                    List<string> all = new List<string>();
                    for (int j = 0; j < L; j++) all.Add(lines[j].Text);
                    for (int f = 0; f < fileCount; f++)
                        for (int i = 0; i < segsByFile[f].Count; i++) all.Add(segsByFile[f][i].Raw);
                    reader.Prepare(all);
                    for (int j = 0; j < L; j++) lineRead[j] = reader.Read(lines[j].Text);
                    for (int f = 0; f < fileCount; f++)
                        for (int i = 0; i < segsByFile[f].Count; i++) segsByFile[f][i].Read = reader.Read(segsByFile[f][i].Raw);
                    useReading = true;
                }
                catch (Exception ex)
                {
                    note = "読み仮名の変換に失敗したため、文字のまま点検しました: " + ex.Message;
                }
            }
            if (!useReading)
            {
                for (int j = 0; j < L; j++) lineRead[j] = "";
            }

            // ---- 採用テイクを集める
            Take[] adopted = new Take[L];
            for (int j = 0; j < L; j++) adopted[j] = session.AdoptedTake(lines[j].VoiceName);

            // 1) テイクのないセリフ
            for (int j = 0; j < L; j++)
            {
                if (session.TakesFor(lines[j].VoiceName).Count > 0) continue;
                InspectionItem it = new InspectionItem();
                it.Kind = InspectionKind.NoTake;
                it.LineIndex = j;
                it.Voice = lines[j].VoiceName;
                it.LineText = lines[j].Text ?? "";
                it.Detail = "このセリフには、テイクがありません。";
                items.Add(it);
            }

            // 2) 書き起こしとセリフの不一致
            long tol = (long)rate * 2;
            for (int j = 0; j < L; j++)
            {
                Take t = adopted[j];
                if (t == null) continue;
                if (lineNorm[j].Length < MinCharsForText) continue;
                if (t.FileIndex < 0 || t.FileIndex >= fileCount) continue;
                List<SegInfo> segs = segsByFile[t.FileIndex];
                if (segs.Count == 0) continue;

                StringBuilder nt = new StringBuilder();
                StringBuilder rt = new StringBuilder();
                StringBuilder raw = new StringBuilder();
                Slice(segs, t.Start, t.End, 0L, nt, rt, raw);
                StringBuilder nw = new StringBuilder();
                StringBuilder rw = new StringBuilder();
                Slice(segs, t.Start, t.End, tol, nw, rw, null);

                string tightN = nt.ToString();
                string wideN = nw.ToString();
                string tightR = rt.ToString();
                string wideR = rw.ToString();

                double score = Math.Max(Similarity(tightN, lineNorm[j]), Similarity(wideN, lineNorm[j]) - 0.05);
                if (useReading && lineRead[j].Length > 0)
                    score = Math.Max(score, Math.Max(Similarity(tightR, lineRead[j]), Similarity(wideR, lineRead[j]) - 0.05));
                if (score < 0.0) score = 0.0;
                if (score >= TextThreshold) continue;

                string detail = "書き起こしとセリフの一致度が低い(" + (int)Math.Round(score * 100.0) + "%)";

                // 近くのセリフのほうが、よく合うときは、取り違えの可能性を知らせる
                int bestOther = -1;
                double bestOtherScore = score + 0.20;
                for (int d = -3; d <= 3; d++)
                {
                    int k = j + d;
                    if (d == 0 || k < 0 || k >= L) continue;
                    if (lineNorm[k].Length < MinCharsForText) continue;
                    double sk = Math.Max(Similarity(tightN, lineNorm[k]), Similarity(wideN, lineNorm[k]) - 0.05);
                    if (useReading && lineRead[k].Length > 0)
                        sk = Math.Max(sk, Math.Max(Similarity(tightR, lineRead[k]), Similarity(wideR, lineRead[k]) - 0.05));
                    if (sk > bestOtherScore)
                    {
                        bestOtherScore = sk;
                        bestOther = k;
                    }
                }
                if (bestOther >= 0)
                    detail += "。セリフ " + (bestOther + 1) + "(" + lines[bestOther].VoiceName + ")のほうが近い(" +
                              (int)Math.Round(bestOtherScore * 100.0) + "%)ため、取り違えの可能性があります";

                InspectionItem it = new InspectionItem();
                it.Kind = InspectionKind.TextMismatch;
                it.LineIndex = j;
                it.Voice = lines[j].VoiceName;
                it.TakeId = t.Id;
                it.FileIndex = t.FileIndex;
                it.Start = t.Start;
                it.End = t.End;
                it.Detail = detail;
                it.LineText = lines[j].Text ?? "";
                it.Transcript = raw.ToString();
                it.Score = score;
                items.Add(it);
            }

            // 3) 長さの異常(文字数に対する長さが、同じファイルの、ほかのテイクと比べて、極端なもの)
            for (int f = 0; f < fileCount; f++)
            {
                List<double> ratios = new List<double>();
                for (int j = 0; j < L; j++)
                {
                    Take t = adopted[j];
                    if (t == null || t.FileIndex != f) continue;
                    if (lineNorm[j].Length < MinCharsForLength) continue;
                    ratios.Add((double)(t.End - t.Start) / lineNorm[j].Length);
                }
                if (ratios.Count < 5) continue;
                ratios.Sort();
                double median = ratios[ratios.Count / 2];
                if (median <= 0.0) continue;

                for (int j = 0; j < L; j++)
                {
                    Take t = adopted[j];
                    if (t == null || t.FileIndex != f) continue;
                    if (lineNorm[j].Length < MinCharsForLength) continue;
                    double r = (double)(t.End - t.Start) / lineNorm[j].Length;
                    InspectionKind kind;
                    string detail;
                    if (r < median * ShortRatio)
                    {
                        kind = InspectionKind.TooShort;
                        detail = "文字数に対して、長さが短い(このファイルの中央値の " + (int)Math.Round(100.0 * r / median) + "%)。セリフの途中で、切れていないか確認してください。";
                    }
                    else if (r > median * LongRatio)
                    {
                        kind = InspectionKind.TooLong;
                        detail = "文字数に対して、長さが長い(このファイルの中央値の " + (int)Math.Round(100.0 * r / median) + "%)。長い無音や、ほかのセリフを、含んでいないか確認してください。";
                    }
                    else
                    {
                        continue;
                    }
                    InspectionItem it = new InspectionItem();
                    it.Kind = kind;
                    it.LineIndex = j;
                    it.Voice = lines[j].VoiceName;
                    it.TakeId = t.Id;
                    it.FileIndex = t.FileIndex;
                    it.Start = t.Start;
                    it.End = t.End;
                    it.Detail = detail;
                    it.LineText = lines[j].Text ?? "";
                    items.Add(it);
                }
            }

            // 4) セリフ順の逆転(採用テイクの位置が、セリフ番号の順と、逆になっているところ)
            int prev = -1;
            for (int j = 0; j < L; j++)
            {
                Take t = adopted[j];
                if (t == null) continue;
                if (prev >= 0)
                {
                    Take p = adopted[prev];
                    bool inverted = t.FileIndex < p.FileIndex || (t.FileIndex == p.FileIndex && t.Start < p.Start);
                    if (inverted)
                    {
                        InspectionItem it = new InspectionItem();
                        it.Kind = InspectionKind.OrderInversion;
                        it.LineIndex = j;
                        it.Voice = lines[j].VoiceName;
                        it.TakeId = t.Id;
                        it.FileIndex = t.FileIndex;
                        it.Start = t.Start;
                        it.End = t.End;
                        it.Detail = "採用テイクの位置が、セリフ " + (prev + 1) + "(" + lines[prev].VoiceName + ")より前にあります(録り直しの可能性もあります)。";
                        it.LineText = lines[j].Text ?? "";
                        items.Add(it);
                    }
                }
                prev = j;
            }

            items.Sort(delegate (InspectionItem x, InspectionItem y)
            {
                int cmp = ((int)x.Kind).CompareTo((int)y.Kind);
                return cmp != 0 ? cmp : x.LineIndex.CompareTo(y.LineIndex);
            });
            return items;
        }
    }
}
