using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace AudioLineCutter.Core
{
    /// <summary>範囲案(G キー)のあとで、範囲を確定したときの記録1件。</summary>
    public sealed class ProposalLogEntry
    {
        public DateTime Time = DateTime.Now;
        public string Project = "";
        public int FileIndex;
        public string Voice = "";
        public int LineNumber;
        /// <summary>採用 / 手直し / 別の範囲 / 案なし / 案の提示なし</summary>
        public string Outcome = "";
        /// <summary>採用した(または、基にした)案の番号(1始まり)。なければ 0。</summary>
        public int AdoptedIndex;
        public int ProposalCount;
        /// <summary>確定の直前に、表示していた案の番号(1始まり)。</summary>
        public int ShownIndex;
        public double FirstScore = -1.0;
        public double FirstTextScore = -1.0;
        public string FirstKind = "";
        public string FirstNote = "";
        /// <summary>確定した範囲と、1つ目の案の、開始・終了のずれ(秒。確定 - 案)。</summary>
        public double StartDiffSec;
        public double EndDiffSec;
        public double StartSec;
        public double EndSec;
        public bool UsedReading;
    }

    /// <summary>
    /// 範囲案の採用ログ。確定のたびに、タブ区切りのテキストに、1行ずつ追記する。
    /// 設定ファイル(settings.json)と同じフォルダの proposal_log.tsv に、保存する。
    /// </summary>
    public static class ProposalLog
    {
        private static readonly string[] Columns = new string[]
        {
            "日時", "プロジェクト", "ファイル番号", "ボイス名", "セリフ番号", "結果", "採用した案の番号", "案の数", "確定直前に表示していた案の番号",
            "1つ目の案_総合", "1つ目の案_文字", "1つ目の案_種類", "1つ目の案_注意",
            "開始のずれ(秒)", "終了のずれ(秒)", "確定範囲の開始(秒)", "確定範囲の終了(秒)", "確定範囲の長さ(秒)", "読み仮名を使用"
        };

        public static string FilePath
        {
            get
            {
                string dir = null;
                try
                {
                    dir = Path.GetDirectoryName(AppSettings.FilePath);
                }
                catch (Exception)
                {
                    dir = null;
                }
                if (string.IsNullOrEmpty(dir)) dir = AppPaths.StartDirectory;
                return Path.Combine(dir, "proposal_log.tsv");
            }
        }

        private static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }

        private static string Num(double v)
        {
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }

        public static void Append(ProposalLogEntry e)
        {
            string path = FilePath;
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            bool isNew = !File.Exists(path);
            StringBuilder sb = new StringBuilder();
            if (isNew) sb.Append(string.Join("\t", Columns)).Append("\r\n");

            string[] v = new string[]
            {
                e.Time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                Clean(e.Project),
                e.FileIndex.ToString(CultureInfo.InvariantCulture),
                Clean(e.Voice),
                e.LineNumber.ToString(CultureInfo.InvariantCulture),
                e.Outcome,
                e.AdoptedIndex.ToString(CultureInfo.InvariantCulture),
                e.ProposalCount.ToString(CultureInfo.InvariantCulture),
                e.ShownIndex.ToString(CultureInfo.InvariantCulture),
                e.FirstScore >= 0.0 ? Num(e.FirstScore) : "",
                e.FirstTextScore >= 0.0 ? Num(e.FirstTextScore) : "",
                Clean(e.FirstKind),
                Clean(e.FirstNote),
                Num(e.StartDiffSec),
                Num(e.EndDiffSec),
                Num(e.StartSec),
                Num(e.EndSec),
                Num(e.EndSec - e.StartSec),
                e.UsedReading ? "1" : "0"
            };
            sb.Append(string.Join("\t", v)).Append("\r\n");

            // 新規のときだけ BOM を付ける(Excel で、文字化けしないため)
            using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                byte[] bytes = new UTF8Encoding(isNew).GetBytes(sb.ToString());
                byte[] preamble = isNew ? new UTF8Encoding(true).GetPreamble() : new byte[0];
                if (preamble.Length > 0) fs.Write(preamble, 0, preamble.Length);
                fs.Write(bytes, 0, bytes.Length);
            }
        }

        public static void Clear()
        {
            string path = FilePath;
            if (File.Exists(path)) File.Delete(path);
        }

        private static int Col(string name)
        {
            for (int i = 0; i < Columns.Length; i++)
            {
                if (Columns[i] == name) return i;
            }
            return -1;
        }

        /// <summary>ログの内容を、集計して、読みやすい文章にする。</summary>
        public static string Summarize()
        {
            string path = FilePath;
            if (!File.Exists(path)) return "まだ、記録がありません。\r\n(範囲案を出して、範囲を確定すると、記録されます)";

            List<string[]> rows = new List<string[]>();
            string text;
            using (StreamReader sr = new StreamReader(path, new UTF8Encoding(false), true))
            {
                text = sr.ReadToEnd();
            }
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] cols = lines[i].Split('\t');
                if (cols.Length >= Columns.Length - 1) rows.Add(cols);
            }
            if (rows.Count == 0) return "まだ、記録がありません。";

            int cOutcome = Col("結果");
            int cAdopt = Col("採用した案の番号");
            int cScore = Col("1つ目の案_総合");
            int cSd = Col("開始のずれ(秒)");
            int cEd = Col("終了のずれ(秒)");

            int total = rows.Count;
            int none = 0;      // 案の提示なし
            int empty = 0;     // 案なし
            int adopt1 = 0;    // 1つ目の案を、そのまま採用
            int adoptN = 0;    // 2つ目以降の案を採用
            int tweak = 0;     // 手直し
            int other = 0;     // 別の範囲
            double sumStart = 0.0;
            double sumEnd = 0.0;
            int tweakN = 0;

            // 1つ目の案の総合評価ごとの、採用された割合
            int[] bucketTotal = new int[3];
            int[] bucketAdopt = new int[3];
            string[] bucketName = new string[] { "80%以上", "60～80%", "60%未満" };

            foreach (string[] r in rows)
            {
                string outcome = r[cOutcome];
                int adoptIdx = 0;
                int.TryParse(r[cAdopt], NumberStyles.Integer, CultureInfo.InvariantCulture, out adoptIdx);
                double score = -1.0;
                if (!string.IsNullOrEmpty(r[cScore])) double.TryParse(r[cScore], NumberStyles.Float, CultureInfo.InvariantCulture, out score);

                if (outcome == "案の提示なし") { none++; continue; }
                if (outcome == "案なし") { empty++; continue; }

                bool adoptedFirst = outcome == "採用" && adoptIdx == 1;
                if (adoptedFirst) adopt1++;
                else if (outcome == "採用") adoptN++;
                else if (outcome == "手直し")
                {
                    tweak++;
                    double sd, ed;
                    if (double.TryParse(r[cSd], NumberStyles.Float, CultureInfo.InvariantCulture, out sd) &&
                        double.TryParse(r[cEd], NumberStyles.Float, CultureInfo.InvariantCulture, out ed))
                    {
                        sumStart += Math.Abs(sd);
                        sumEnd += Math.Abs(ed);
                        tweakN++;
                    }
                }
                else other++;

                if (score >= 0.0)
                {
                    int b = score >= 0.8 ? 0 : (score >= 0.6 ? 1 : 2);
                    bucketTotal[b]++;
                    if (adoptedFirst) bucketAdopt[b]++;
                }
            }

            int shown = adopt1 + adoptN + tweak + other;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("確定した回数: " + total + " 回");
            sb.AppendLine("  範囲案を出さずに確定: " + none + " 回  /  案が見つからなかった: " + empty + " 回");
            sb.AppendLine("  範囲案を出して確定: " + shown + " 回");
            if (shown > 0)
            {
                sb.AppendLine("    1つ目の案を、そのまま採用: " + adopt1 + " 回 (" + (100.0 * adopt1 / shown).ToString("0.0", CultureInfo.InvariantCulture) + "%)");
                sb.AppendLine("    2つ目以降の案を、採用: " + adoptN + " 回 (" + (100.0 * adoptN / shown).ToString("0.0", CultureInfo.InvariantCulture) + "%)");
                sb.AppendLine("    案を、手直しして確定: " + tweak + " 回 (" + (100.0 * tweak / shown).ToString("0.0", CultureInfo.InvariantCulture) + "%)");
                sb.AppendLine("    案とは別の範囲で確定: " + other + " 回 (" + (100.0 * other / shown).ToString("0.0", CultureInfo.InvariantCulture) + "%)");
                if (tweakN > 0)
                {
                    sb.AppendLine("  手直しのずれの平均(1つ目の案との差): 開始 " + (sumStart / tweakN).ToString("0.00", CultureInfo.InvariantCulture) +
                                  " 秒 / 終了 " + (sumEnd / tweakN).ToString("0.00", CultureInfo.InvariantCulture) + " 秒");
                }
                sb.AppendLine();
                sb.AppendLine("1つ目の案の総合評価ごとの、「そのまま採用」された割合:");
                for (int b = 0; b < 3; b++)
                {
                    if (bucketTotal[b] == 0) continue;
                    sb.AppendLine("  " + bucketName[b] + ": " + bucketAdopt[b] + " / " + bucketTotal[b] + " (" +
                                  (100.0 * bucketAdopt[b] / bucketTotal[b]).ToString("0.0", CultureInfo.InvariantCulture) + "%)");
                }
            }
            sb.AppendLine();
            sb.AppendLine("保存先: " + path);
            return sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
        }
    }
}
