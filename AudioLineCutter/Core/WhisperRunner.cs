using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace AudioLineCutter.Core
{
    /// <summary>1区間(チャンク)の文字起こしが終わったときの結果。</summary>
    public sealed class ChunkResult
    {
        public int Index;
        public int Count;
        /// <summary>この区間の範囲(フレーム)。End までが、文字起こし済みになる。</summary>
        public long Start;
        public long End;
        public List<TranscriptSegment> Segments = new List<TranscriptSegment>();
        /// <summary>ほぼ無音のため、文字起こしをしなかった。</summary>
        public bool Skipped;
    }

    /// <summary>
    /// whisper.cpp のコマンドライン版(whisper-cli.exe など)を呼び出して、音声を文字起こしする。
    /// 音声は、無音に近い位置で、一定の長さごとに区切り、16kHzのWAVにして、順に処理する。
    /// 1区間ごとに結果を通知するので、中断しても、そこまでの結果は残り、続きから再開できる。
    /// </summary>
    public static class WhisperRunner
    {
        /// <summary>半角(ASCII)の文字だけでできているか。whisper.cpp は、日本語などを含むパスを、うまく扱えないことがある。</summary>
        public static bool IsAscii(string text)
        {
            if (text == null) return true;
            foreach (char c in text)
            {
                if (c > 127) return false;
            }
            return true;
        }

        /// <summary>
        /// 一時ファイル(16kHzのWAVなど)の置き場所を決める。
        /// 通常の一時フォルダのパスに、日本語(ユーザー名など)が含まれる場合は、半角のパスの場所を使う。
        /// </summary>
        private static string PrepareTempDir()
        {
            string tmp = Path.GetTempPath();
            List<string> candidates = new List<string>();
            if (IsAscii(tmp))
            {
                candidates.Add(Path.Combine(tmp, "AudioLineCutter", "whisper"));
            }
            else
            {
                string common = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                if (!string.IsNullOrEmpty(common) && IsAscii(common))
                    candidates.Add(Path.Combine(common, "AudioLineCutter", "whisper"));
                candidates.Add(Path.Combine(tmp, "AudioLineCutter", "whisper"));
            }

            foreach (string dir in candidates)
            {
                try
                {
                    Directory.CreateDirectory(dir);
                    // 書き込めるかを確かめる
                    string probe = Path.Combine(dir, "probe_" + Guid.NewGuid().ToString("N") + ".tmp");
                    File.WriteAllText(probe, "x");
                    File.Delete(probe);
                    return dir;
                }
                catch (Exception)
                {
                    // 次の候補を試す
                }
            }
            string fallback = Path.Combine(tmp, "AudioLineCutter", "whisper");
            Directory.CreateDirectory(fallback);
            return fallback;
        }

        /// <summary>設定に問題があれば、その説明を返す。問題がなければ null。</summary>
        public static string Validate(WhisperSettings st)
        {
            if (st != null) st = st.Resolved();
            if (st == null || string.IsNullOrWhiteSpace(st.ExePath))
                return "whisper-cli.exe(whisper.cpp)のパスが設定されていません。";
            if (!File.Exists(st.ExePath))
                return "whisper-cli.exe が見つかりません: " + st.ExePath;
            if (string.IsNullOrWhiteSpace(st.ModelPath))
                return "モデルファイル(ggml-*.bin)のパスが設定されていません。";
            if (!File.Exists(st.ModelPath))
                return "モデルファイルが見つかりません: " + st.ModelPath;
            return null;
        }

        /// <summary>
        /// 追加の引数を、実際に渡す形にする。初期プロンプトを使うときは、「-mc 0」(前の文章を使わない設定)を外す。
        /// (whisper.cpp では、-mc 0 だと、初期プロンプトも使われなくなるため)
        /// </summary>
        public static List<string> BuildExtraArgs(WhisperSettings st, out bool droppedMc)
        {
            droppedMc = false;
            List<string> extras = SplitArgs(st.ExtraArgs);
            if (string.IsNullOrWhiteSpace(st.Prompt)) return extras;
            for (int i = 0; i + 1 < extras.Count; i++)
            {
                if ((extras[i] == "-mc" || extras[i] == "--max-context") && extras[i + 1] == "0")
                {
                    extras.RemoveRange(i, 2);
                    droppedMc = true;
                    break;
                }
            }
            return extras;
        }

        /// <summary>引数の文字列を、空白で区切る(ダブルクォートで囲んだ部分は、1つの引数として扱う)。</summary>
        public static List<string> SplitArgs(string text)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return result;

            StringBuilder cur = new StringBuilder();
            bool inQuote = false;
            bool started = false;
            foreach (char c in text)
            {
                if (c == '"')
                {
                    inQuote = !inQuote;
                    started = true;
                    continue;
                }
                if (char.IsWhiteSpace(c) && !inQuote)
                {
                    if (started || cur.Length > 0)
                    {
                        result.Add(cur.ToString());
                        cur.Clear();
                        started = false;
                    }
                    continue;
                }
                cur.Append(c);
            }
            if (started || cur.Length > 0) result.Add(cur.ToString());
            return result;
        }

        /// <summary>
        /// 音声ファイルを、startFrame から最後まで、文字起こしする(呼び出し側で、別スレッドで実行すること)。
        /// 1区間終わるたびに onChunk が呼ばれる(呼び出しは、このメソッドを実行しているスレッド)。
        /// 中止されたときは、OperationCanceledException を投げる。
        /// </summary>
        public static void Run(WhisperSettings st, AudioDoc doc, long startFrame,
            Action<ChunkResult> onChunk, Action<string> log, CancellationToken ct)
        {
            st = st.Resolved();
            WavInfo info = doc.Info;
            long total = info.FrameCount;
            int rate = info.SampleRate;
            SilenceAnalyzer analyzer = doc.Analyzer;

            // 区切りの計画: 目安の長さの近くで、いちばん静かな位置で区切る
            long chunkFrames = (long)Math.Max(30, st.ChunkSeconds) * rate;
            List<long[]> chunks = new List<long[]>();
            long pos = Math.Max(0L, startFrame);
            while (pos < total)
            {
                long target = pos + chunkFrames;
                long end;
                if (target >= total - chunkFrames / 4)
                {
                    end = total;
                }
                else
                {
                    long radius = Math.Min(chunkFrames / 4, 10L * rate);
                    end = analyzer != null ? analyzer.FindQuietFrame(target, radius) : target;
                    if (end <= pos + rate) end = Math.Min(total, pos + chunkFrames);
                }
                chunks.Add(new long[] { pos, end });
                pos = end;
            }

            double noiseDb = analyzer != null ? analyzer.EstimateNoiseDb() : -100.0;
            Resampler16k resampler = new Resampler16k(rate);
            string tempDir = PrepareTempDir();

            // 使用する引数を、ログに残す(初期プロンプトが、実際に渡されているかの確認用)
            if (log != null)
            {
                bool droppedMc;
                List<string> usedExtras = BuildExtraArgs(st, out droppedMc);
                if (!string.IsNullOrWhiteSpace(st.Prompt))
                    log("初期プロンプトを使用します(" + st.Prompt.Length + " 文字): " + st.Prompt);
                if (droppedMc)
                    log("初期プロンプトを使うため、追加の引数の「-mc 0」は、外して実行します(-mc 0 があると、初期プロンプトが効かないため)。");
                log("追加の引数: " + (usedExtras.Count > 0 ? string.Join(" ", usedExtras.ToArray()) : "(なし)"));
            }

            for (int i = 0; i < chunks.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                long a = chunks[i][0];
                long b = chunks[i][1];

                ChunkResult result = new ChunkResult();
                result.Index = i;
                result.Count = chunks.Count;
                result.Start = a;
                result.End = b;

                // ほぼ無音の区間は、飛ばす(無音に対して、Whisperが、ありもしない文章を出力するのを防ぐ)
                if (analyzer != null && analyzer.MaxDb(a, b) < noiseDb + 8.0)
                {
                    result.Skipped = true;
                    if (log != null) log("区間 " + (i + 1) + "/" + chunks.Count + ": ほぼ無音のため、飛ばしました。");
                    onChunk(result);
                    continue;
                }

                // 音声を読み込み、16kHzへ変換する(フィルタ用に、前後に余白を付けて読む)
                int margin = resampler.HalfTaps + 8;
                long readStart = Math.Max(0L, a - margin);
                long readEnd = Math.Min(total, b + margin);
                int count = (int)(readEnd - readStart);
                float[] buf = new float[count];
                int got = doc.Reader.ReadMono(readStart, count, buf, 0);
                float[] pcm = resampler.Convert(buf, got, (int)(a - readStart), (int)(b - a));

                // 小さい音声は、少し持ち上げる(上げすぎて、雑音を強調しないよう、上限あり)
                float peak = 0f;
                for (int k = 0; k < pcm.Length; k++)
                {
                    float v = Math.Abs(pcm[k]);
                    if (v > peak) peak = v;
                }
                if (peak > 0.02f)
                {
                    float gain = Math.Min(8f, 0.8f / peak);
                    if (gain > 1.05f)
                    {
                        for (int k = 0; k < pcm.Length; k++) pcm[k] *= gain;
                    }
                }

                string baseName = Path.Combine(tempDir, "chunk_" + Guid.NewGuid().ToString("N"));
                string wavPath = baseName + ".wav";
                string jsonPath = baseName + ".json";
                try
                {
                    Wav16kWriter.Write(wavPath, pcm);
                    result.Segments = RunProcess(st, wavPath, baseName, a, rate, log, ct);
                }
                finally
                {
                    TryDelete(wavPath);
                    TryDelete(jsonPath);
                }

                if (log != null)
                    log("区間 " + (i + 1) + "/" + chunks.Count + ": " + result.Segments.Count + " 区間の文章を取得しました。");
                onChunk(result);
            }
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
        }

        private static List<TranscriptSegment> RunProcess(WhisperSettings st, string wavPath, string outPrefix,
            long chunkStartFrame, int rate, Action<string> log, CancellationToken ct)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = st.ExePath;
            string workDir = Path.GetDirectoryName(st.ExePath);
            if (!string.IsNullOrEmpty(workDir)) psi.WorkingDirectory = workDir;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding = Encoding.UTF8;

            psi.ArgumentList.Add("-m");
            psi.ArgumentList.Add(st.ModelPath);
            psi.ArgumentList.Add("-f");
            psi.ArgumentList.Add(wavPath);
            psi.ArgumentList.Add("-l");
            psi.ArgumentList.Add(string.IsNullOrWhiteSpace(st.Language) ? "ja" : st.Language.Trim());
            psi.ArgumentList.Add("-oj");
            psi.ArgumentList.Add("-of");
            psi.ArgumentList.Add(outPrefix);
            if (st.Threads > 0)
            {
                psi.ArgumentList.Add("-t");
                psi.ArgumentList.Add(st.Threads.ToString());
            }
            if (!string.IsNullOrWhiteSpace(st.Prompt))
            {
                psi.ArgumentList.Add("--prompt");
                psi.ArgumentList.Add(st.Prompt);
            }
            bool dropped;
            foreach (string extra in BuildExtraArgs(st, out dropped)) psi.ArgumentList.Add(extra);

            StringBuilder output = new StringBuilder();
            int exitCode;
            using (Process proc = new Process())
            {
                proc.StartInfo = psi;
                proc.OutputDataReceived += delegate (object s, DataReceivedEventArgs e)
                {
                    if (e.Data == null) return;
                    lock (output) { if (output.Length < 200000) output.AppendLine(e.Data); }
                };
                proc.ErrorDataReceived += delegate (object s, DataReceivedEventArgs e)
                {
                    if (e.Data == null) return;
                    lock (output) { if (output.Length < 200000) output.AppendLine(e.Data); }
                };

                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();

                using (ct.Register(delegate
                {
                    try { if (!proc.HasExited) proc.Kill(true); } catch { }
                }))
                {
                    proc.WaitForExit();
                }
                exitCode = proc.ExitCode;
            }

            ct.ThrowIfCancellationRequested();

            string jsonPath = outPrefix + ".json";
            if (exitCode != 0 || !File.Exists(jsonPath))
            {
                string tail;
                lock (output)
                {
                    string all = output.ToString();
                    tail = all.Length > 1500 ? all.Substring(all.Length - 1500) : all;
                }
                if (log != null) log("whisper の出力:\n" + tail);
                string pathHint = "";
                if (!IsAscii(st.ExePath) || !IsAscii(st.ModelPath) || !IsAscii(wavPath))
                    pathHint = "\n\n※ whisper-cli や、モデルファイル、一時ファイルのパスに、日本語などの文字が含まれていると、" +
                               "失敗することがあります。半角英数字だけのフォルダ(例: C:\\whisper)に移して、設定し直してみてください。";
                throw new InvalidOperationException(
                    "whisper の実行に失敗しました(終了コード " + exitCode + (File.Exists(jsonPath) ? "" : "、結果ファイルなし") + ")。\n\n" + tail + pathHint);
            }

            return ParseJson(File.ReadAllText(jsonPath, Encoding.UTF8), chunkStartFrame, rate);
        }

        /// <summary>whisper.cpp の -oj で出力される JSON から、時刻つきの文章を取り出す。</summary>
        public static List<TranscriptSegment> ParseJson(string json, long chunkStartFrame, int rate)
        {
            List<TranscriptSegment> list = new List<TranscriptSegment>();
            using (JsonDocument jd = JsonDocument.Parse(json))
            {
                JsonElement arr;
                if (!jd.RootElement.TryGetProperty("transcription", out arr) || arr.ValueKind != JsonValueKind.Array)
                    return list;

                foreach (JsonElement el in arr.EnumerateArray())
                {
                    string text = "";
                    JsonElement te;
                    if (el.TryGetProperty("text", out te) && te.ValueKind == JsonValueKind.String) text = te.GetString();
                    text = (text ?? "").Trim();
                    if (text.Length == 0 || IsAnnotation(text)) continue;

                    long fromMs;
                    long toMs;
                    if (!ReadOffsets(el, out fromMs, out toMs)) continue;

                    TranscriptSegment seg = new TranscriptSegment();
                    seg.Start = chunkStartFrame + fromMs * rate / 1000;
                    seg.End = chunkStartFrame + toMs * rate / 1000;
                    if (seg.End <= seg.Start) seg.End = seg.Start + 1;
                    seg.Text = text;
                    list.Add(seg);
                }
            }
            return list;
        }

        private static bool ReadOffsets(JsonElement el, out long fromMs, out long toMs)
        {
            fromMs = 0;
            toMs = 0;
            JsonElement off;
            JsonElement f;
            JsonElement t;
            if (el.TryGetProperty("offsets", out off) && off.ValueKind == JsonValueKind.Object &&
                off.TryGetProperty("from", out f) && off.TryGetProperty("to", out t) &&
                f.ValueKind == JsonValueKind.Number && t.ValueKind == JsonValueKind.Number)
            {
                fromMs = f.GetInt64();
                toMs = t.GetInt64();
                return true;
            }

            JsonElement ts;
            if (el.TryGetProperty("timestamps", out ts) && ts.ValueKind == JsonValueKind.Object &&
                ts.TryGetProperty("from", out f) && ts.TryGetProperty("to", out t) &&
                f.ValueKind == JsonValueKind.String && t.ValueKind == JsonValueKind.String)
            {
                return TryParseTimestamp(f.GetString(), out fromMs) && TryParseTimestamp(t.GetString(), out toMs);
            }
            return false;
        }

        /// <summary>"00:01:02,345" 形式を、ミリ秒にする。</summary>
        private static bool TryParseTimestamp(string text, out long ms)
        {
            ms = 0;
            if (string.IsNullOrEmpty(text)) return false;
            string[] parts = text.Replace(',', ':').Replace('.', ':').Split(':');
            if (parts.Length != 4) return false;
            long h;
            long m;
            long s;
            long milli;
            if (!long.TryParse(parts[0], out h) || !long.TryParse(parts[1], out m) ||
                !long.TryParse(parts[2], out s) || !long.TryParse(parts[3], out milli)) return false;
            ms = ((h * 60 + m) * 60 + s) * 1000 + milli;
            return true;
        }

        /// <summary>「[BLANK_AUDIO]」「(音楽)」のような、文章ではない注釈か(これらは書き起こしに含めない)。</summary>
        private static bool IsAnnotation(string text)
        {
            char first = text[0];
            char last = text[text.Length - 1];
            if (first == '[' && last == ']') return true;
            if (first == '(' && last == ')') return true;
            if (first == '\uFF08' && last == '\uFF09') return true; // （ ）
            if (first == '\uFF3B' && last == '\uFF3D') return true; // ［ ］
            if (first == '\u3010' && last == '\u3011') return true; // 【 】

            // 音符だけの区間
            foreach (char c in text)
            {
                if (c != '\u266A' && c != '\u266B' && !char.IsWhiteSpace(c)) return false;
            }
            return true;
        }
    }
}
