using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AudioLineCutter.Core
{
    /// <summary>読み仮名の変換(MeCab)の設定。</summary>
    public sealed class ReadingSettings
    {
        /// <summary>書き起こしとセリフを、読み(ひらがな)にそろえて比べる。</summary>
        public bool Enabled { get; set; } = false;

        /// <summary>mecab.exe の場所。</summary>
        public string MeCabPath { get; set; } = "";

        /// <summary>辞書のフォルダ(mecab の -d に渡す。空なら、MeCab の既定の辞書)。</summary>
        public string DicDir { get; set; } = "";

        /// <summary>mecab に渡す追加の引数。読みを出力するための指定(既定: -Oyomi)。</summary>
        public string ExtraArgs { get; set; } = "-Oyomi";

        /// <summary>難読用語一覧(タブ区切り。用語・読み)。指定すると、用語を、先に、一覧の読みに置き換えてから変換する。</summary>
        public string RubyListPath { get; set; } = "";

        public ReadingSettings Clone()
        {
            return (ReadingSettings)MemberwiseClone();
        }

        /// <summary>設定の内容が変わったかの判定用。難読用語一覧の更新時刻も含める。</summary>
        public string Key()
        {
            long stamp = 0;
            try
            {
                string ruby = AppPaths.Resolve(RubyListPath);
                if (!string.IsNullOrWhiteSpace(ruby) && File.Exists(ruby))
                    stamp = File.GetLastWriteTimeUtc(ruby).Ticks;
            }
            catch
            {
                stamp = 0;
            }
            return (Enabled ? "1" : "0") + "|" + MeCabPath + "|" + DicDir + "|" + ExtraArgs + "|" + RubyListPath + "|" + stamp;
        }
    }

    /// <summary>難読用語一覧の1行(用語と読み)。</summary>
    public sealed class RubyTerm
    {
        public string Term = "";
        public string Reading = "";
    }

    /// <summary>
    /// 日本語の文を、読み(ひらがな)に変換する。mecab.exe を、外部のプログラムとして呼び出す。
    /// 変換した結果は、覚えておく(同じ文は、2回目からは、呼び出さない)。
    /// </summary>
    public sealed class ReadingConverter
    {
        private readonly ReadingSettings _s;
        private readonly List<RubyTerm> _terms = new List<RubyTerm>();
        private readonly Dictionary<string, string> _cache = new Dictionary<string, string>(StringComparer.Ordinal);
        private Encoding _encoding;

        public ReadingConverter(ReadingSettings settings)
        {
            _s = settings.Clone();
            _s.MeCabPath = AppPaths.Resolve(_s.MeCabPath);
            _s.DicDir = AppPaths.Resolve(_s.DicDir);
            _s.RubyListPath = AppPaths.Resolve(_s.RubyListPath);
            if (!string.IsNullOrWhiteSpace(_s.RubyListPath)) LoadRubyList(_s.RubyListPath.Trim());
        }

        /// <summary>設定の不備があれば、その内容を返す。問題なければ null。</summary>
        public static string Validate(ReadingSettings s)
        {
            string exe = AppPaths.Resolve(s.MeCabPath);
            string dic = AppPaths.Resolve(s.DicDir);
            string ruby = AppPaths.Resolve(s.RubyListPath);
            if (string.IsNullOrWhiteSpace(exe)) return "mecab.exe の場所が指定されていません。";
            if (!File.Exists(exe.Trim())) return "mecab.exe が見つかりません: " + exe;
            if (!string.IsNullOrWhiteSpace(dic) && !Directory.Exists(dic.Trim()))
                return "辞書のフォルダが見つかりません: " + dic;
            if (!string.IsNullOrWhiteSpace(ruby) && !File.Exists(ruby.Trim()))
                return "難読用語一覧のテキストが見つかりません: " + ruby;
            return null;
        }

        // ------------------------------------------------------------ 難読用語一覧

        private void LoadRubyList(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            string text;
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                text = new UTF8Encoding(false).GetString(bytes, 3, bytes.Length - 3);
            }
            else
            {
                try
                {
                    text = new UTF8Encoding(false, true).GetString(bytes);
                }
                catch (ArgumentException)
                {
                    text = Encoding.GetEncoding(932).GetString(bytes);
                }
            }

            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            string[] rows = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            bool first = true;
            foreach (string row in rows)
            {
                if (row.Trim().Length == 0) continue;
                char sep = row.IndexOf('\t') >= 0 ? '\t' : ',';
                string[] cols = row.Split(sep);
                string term = cols[0].Trim().Trim('"');
                string reading = cols.Length > 1 ? cols[1].Trim().Trim('"') : "";

                if (first)
                {
                    first = false;
                    if (term == "用語" && (reading == "読み" || reading.Length == 0)) continue; // 見出し行
                }
                // 1文字の用語は、他の語の一部と区別がつかないため、使わない
                if (term.Length <= 1 || reading.Length == 0) continue;
                if (!seen.Add(term)) continue;

                RubyTerm t = new RubyTerm();
                t.Term = term;
                t.Reading = reading;
                _terms.Add(t);
            }
            _terms.Sort(delegate (RubyTerm a, RubyTerm b)
            {
                int cmp = b.Term.Length.CompareTo(a.Term.Length);
                return cmp != 0 ? cmp : string.CompareOrdinal(a.Term, b.Term);
            });
        }

        /// <summary>難読用語一覧に載っている用語を、先に、一覧の読みに置き換える。</summary>
        private string ApplyRuby(string text)
        {
            if (_terms.Count == 0) return text;
            string s = text;
            for (int i = 0; i < _terms.Count; i++)
            {
                RubyTerm t = _terms[i];
                if (s.IndexOf(t.Term, StringComparison.Ordinal) >= 0) s = s.Replace(t.Term, t.Reading);
            }
            return s;
        }

        // ------------------------------------------------------------ 変換

        /// <summary>
        /// 1つの文を変換して、MeCab が返した読み(カタカナ)を、そのまま返す(設定の動作確認用)。
        /// 難読用語一覧の置き換えは、行う。
        /// </summary>
        public string ConvertRaw(string text)
        {
            List<string> input = new List<string>();
            input.Add(PrepareLine(ApplyRuby(text)));
            List<string> output = RunMeCab(input);
            return output[0];
        }

        /// <summary>まだ変換していない文を、まとめて変換して、覚える(MeCab の呼び出しは、1回)。</summary>
        public void Prepare(IEnumerable<string> texts)
        {
            List<string> keys = new List<string>();
            List<string> inputs = new List<string>();
            HashSet<string> added = new HashSet<string>(StringComparer.Ordinal);
            foreach (string t in texts)
            {
                if (string.IsNullOrWhiteSpace(t)) continue;
                if (_cache.ContainsKey(t)) continue;
                if (!added.Add(t)) continue;
                keys.Add(t);
                inputs.Add(PrepareLine(ApplyRuby(t)));
            }
            if (keys.Count == 0) return;

            List<string> outputs = RunMeCab(inputs);
            for (int i = 0; i < keys.Count; i++)
            {
                _cache[keys[i]] = LineMatcher.Normalize(outputs[i]);
            }
        }

        /// <summary>変換した読み(比較用に整えたもの)を返す。Prepare していない文は、文字のまま整えて返す。</summary>
        public string Read(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            string r;
            if (_cache.TryGetValue(text, out r)) return r;
            return LineMatcher.Normalize(ApplyRuby(text));
        }

        private static string PrepareLine(string text)
        {
            string s = text.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ').Trim();
            if (s.Length == 0) s = "、";
            return s;
        }

        // ------------------------------------------------------------ mecab の呼び出し

        private static List<string> SplitArgs(string s)
        {
            List<string> list = new List<string>();
            if (string.IsNullOrWhiteSpace(s)) return list;
            StringBuilder cur = new StringBuilder();
            bool inQuote = false;
            bool any = false;
            foreach (char ch in s)
            {
                if (ch == '"')
                {
                    inQuote = !inQuote;
                    any = true;
                }
                else if (char.IsWhiteSpace(ch) && !inQuote)
                {
                    if (any || cur.Length > 0)
                    {
                        list.Add(cur.ToString());
                        cur.Clear();
                        any = false;
                    }
                }
                else
                {
                    cur.Append(ch);
                    any = true;
                }
            }
            if (any || cur.Length > 0) list.Add(cur.ToString());
            return list;
        }

        private ProcessStartInfo NewStartInfo(IEnumerable<string> args, Encoding inputEncoding, Encoding outputEncoding)
        {
            ProcessStartInfo psi = new ProcessStartInfo(_s.MeCabPath.Trim());
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardInput = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.StandardInputEncoding = inputEncoding;
            psi.StandardOutputEncoding = outputEncoding;
            psi.StandardErrorEncoding = Encoding.UTF8;
            foreach (string a in args) psi.ArgumentList.Add(a);
            return psi;
        }

        private static Encoding EncodingFromCharset(string charset)
        {
            string c = (charset ?? "").Trim().ToUpperInvariant().Replace("_", "-");
            try
            {
                if (c == "SHIFT-JIS" || c == "SJIS" || c == "CP932" || c == "WINDOWS-31J" || c == "MS932")
                    return Encoding.GetEncoding(932);
                if (c == "EUC-JP" || c == "EUCJP")
                    return Encoding.GetEncoding(51932);
            }
            catch (Exception)
            {
                return new UTF8Encoding(false);
            }
            return new UTF8Encoding(false);
        }

        /// <summary>辞書の文字コードを、mecab -D の出力から調べる(調べられなければ UTF-8)。</summary>
        private Encoding DetectEncoding()
        {
            if (_encoding != null) return _encoding;

            Encoding result = new UTF8Encoding(false);
            try
            {
                List<string> args = new List<string>();
                args.Add("-D");
                if (!string.IsNullOrWhiteSpace(_s.DicDir))
                {
                    args.Add("-d");
                    args.Add(_s.DicDir.Trim());
                }
                ProcessStartInfo psi = NewStartInfo(args, Encoding.ASCII, Encoding.ASCII);
                using (Process p = Process.Start(psi))
                {
                    Task<string> errTask = Task.Run(() => p.StandardError.ReadToEnd());
                    p.StandardInput.Close();
                    string text = p.StandardOutput.ReadToEnd();
                    if (!p.WaitForExit(20000))
                    {
                        try { p.Kill(); } catch (Exception) { }
                    }
                    errTask.Wait(2000);
                    foreach (string line in text.Split('\n'))
                    {
                        string t = line.Trim();
                        if (t.StartsWith("charset:", StringComparison.OrdinalIgnoreCase))
                        {
                            result = EncodingFromCharset(t.Substring("charset:".Length));
                            break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                result = new UTF8Encoding(false);
            }
            _encoding = result;
            return result;
        }

        /// <summary>mecab に、1行ずつ文を渡して、1行ずつの読みを受け取る。</summary>
        private List<string> RunMeCab(List<string> inputs)
        {
            Encoding enc = DetectEncoding();

            List<string> args = SplitArgs(_s.ExtraArgs);
            bool hasBuffer = false;
            foreach (string a in args)
            {
                if (a == "-b" || a.StartsWith("--input-buffer-size", StringComparison.Ordinal)) hasBuffer = true;
            }
            if (!hasBuffer)
            {
                args.Add("-b");
                args.Add("65536");
            }
            if (!string.IsNullOrWhiteSpace(_s.DicDir))
            {
                args.Add("-d");
                args.Add(_s.DicDir.Trim());
            }

            ProcessStartInfo psi = NewStartInfo(args, enc, enc);
            Process proc;
            try
            {
                proc = Process.Start(psi);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("mecab.exe を起動できません: " + ex.Message);
            }

            using (proc)
            {
                Task<string> outTask = Task.Run(() => proc.StandardOutput.ReadToEnd());
                Task<string> errTask = Task.Run(() => proc.StandardError.ReadToEnd());

                try
                {
                    StreamWriter w = proc.StandardInput;
                    for (int i = 0; i < inputs.Count; i++)
                    {
                        w.Write(inputs[i]);
                        w.Write("\n");
                    }
                    w.Flush();
                    w.Close();
                }
                catch (IOException)
                {
                    // 出力側で、エラー内容を確認する
                }

                if (!outTask.Wait(180000))
                {
                    try { proc.Kill(); } catch (Exception) { }
                    throw new InvalidOperationException("mecab.exe の応答がありません(時間切れ)。");
                }
                proc.WaitForExit(5000);
                errTask.Wait(2000);

                string output = outTask.Result;
                string err = errTask.IsCompleted ? errTask.Result : "";

                string[] lines = output.Split('\n');
                List<string> result = new List<string>();
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (line.EndsWith("\r", StringComparison.Ordinal)) line = line.Substring(0, line.Length - 1);
                    result.Add(line);
                }
                if (result.Count > 0 && result[result.Count - 1].Length == 0) result.RemoveAt(result.Count - 1);

                if (result.Count != inputs.Count)
                {
                    string detail = err.Trim().Length > 0 ? " (" + err.Trim() + ")" : "";
                    throw new InvalidOperationException("mecab の出力の行数が、入力と一致しません(入力 " + inputs.Count +
                        " 行、出力 " + result.Count + " 行)。読みを出力する指定(-Oyomi)に、辞書が対応していない可能性があります。" + detail);
                }
                return result;
            }
        }
    }
}
