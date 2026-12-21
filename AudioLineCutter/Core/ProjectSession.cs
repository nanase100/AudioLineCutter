using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace AudioLineCutter.Core
{
    /// <summary>読み込み済みの音声ファイル1つ(形式情報・リーダー・波形ピーク)。</summary>
    public sealed class AudioDoc : IDisposable
    {
        public WavInfo Info { get; private set; }
        public WavReader Reader { get; private set; }
        public PeakData Peaks { get; private set; }
        public SilenceAnalyzer Analyzer { get; private set; }

        public string DisplayName
        {
            get { return System.IO.Path.GetFileName(Info.Path); }
        }

        public AudioDoc(WavInfo info)
        {
            Info = info;
            Reader = new WavReader(info);
        }

        /// <summary>波形データを用意する(キャッシュがあれば読み込み、なければ解析して保存)。</summary>
        public void EnsurePeaks(IProgress<double> progress, CancellationToken ct)
        {
            if (Peaks != null) return;

            PeakData pd = PeakData.TryLoadCache(Info);
            if (pd != null)
            {
                pd.Reader = Reader;
                Peaks = pd;
                return;
            }

            pd = PeakData.Build(Reader, progress, ct);
            pd.TrySaveCache(Info);
            Peaks = pd;
        }

        /// <summary>無音検出の準備(音量の包絡線の作成)をする。波形データができたあとに呼ぶ。</summary>
        public SilenceAnalyzer EnsureAnalyzer()
        {
            if (Analyzer == null && Peaks != null) Analyzer = new SilenceAnalyzer(Peaks, Info);
            return Analyzer;
        }

        public void Dispose()
        {
            Reader.Dispose();
        }
    }

    /// <summary>まとめて追加するテイクの指定(照合の結果の反映などで使う)。</summary>
    public sealed class NewTake
    {
        public string Voice { get; set; }
        public int FileIndex { get; set; }
        public long Start { get; set; }
        public long End { get; set; }
    }

    /// <summary>セリフごとの書き出し状態。</summary>
    public enum ExportStatus
    {
        /// <summary>切り出し範囲がない。</summary>
        None,
        /// <summary>前回の書き出しから変更がない。</summary>
        UpToDate,
        /// <summary>未書き出し、または前回の書き出し以降に変更された。</summary>
        Pending
    }

    public sealed class ExportItem
    {
        public Take Take { get; set; }
        public AudioDoc Doc { get; set; }
        public string FileName { get; set; }
        public string Path { get; set; }
        public bool IsAdopted { get; set; }
        public int RecordIndex { get; set; }
    }

    /// <summary>
    /// 1つのプロジェクト(セリフ一覧+音声ファイル+テイク)の状態と操作。
    /// 画面(WinForms)には依存しない。
    /// </summary>
    public sealed class ProjectSession : IDisposable
    {
        private sealed class Snapshot
        {
            public List<Take> Takes;
            public Dictionary<string, Guid> Adopted;
        }

        private static readonly List<Take> EmptyTakes = new List<Take>();

        private readonly List<Snapshot> _undo = new List<Snapshot>();
        private readonly List<Snapshot> _redo = new List<Snapshot>();
        private Dictionary<string, List<Take>> _byVoice = new Dictionary<string, List<Take>>();
        private Dictionary<string, int> _lineIndexByVoice = new Dictionary<string, int>();
        private bool _indexDirty = true;
        private int _assigned;
        private int _orphans;

        public ProjectData Data { get; private set; }
        public string ProjectPath { get; set; }
        public LineListData Lines { get; private set; }
        public List<AudioDoc> Audio { get; private set; }
        public List<string> LoadWarnings { get; private set; }
        public bool Dirty { get; private set; }

        /// <summary>テイクや音声ファイルの構成が変わったときに発生する。</summary>
        public event EventHandler Changed;

        /// <summary>書き起こしが変わったときに発生する。引数は、音声ファイルの番号。</summary>
        public event EventHandler<int> TranscriptChanged;

        private ProjectSession(ProjectData data, LineListData lines)
        {
            Data = data;
            Lines = lines;
            Audio = new List<AudioDoc>();
            LoadWarnings = new List<string>();
            for (int i = 0; i < lines.Lines.Count; i++)
                _lineIndexByVoice[lines.Lines[i].VoiceName] = i;
        }

        public static ProjectSession CreateNew(LineListData lines)
        {
            ProjectData data = new ProjectData();
            data.ListAbsolutePath = lines.Path;
            data.ListHash = lines.Hash;
            data.ListLineCount = lines.Lines.Count;
            ProjectSession s = new ProjectSession(data, lines);
            s.Dirty = true;
            return s;
        }

        // ------------------------------------------------------------ 参照系

        public int LineIndexOf(string voice)
        {
            int idx;
            return _lineIndexByVoice.TryGetValue(voice, out idx) ? idx : -1;
        }

        private void EnsureIndex()
        {
            if (!_indexDirty) return;
            _byVoice = new Dictionary<string, List<Take>>();
            foreach (Take t in Data.Takes)
            {
                List<Take> list;
                if (!_byVoice.TryGetValue(t.Voice, out list))
                {
                    list = new List<Take>();
                    _byVoice[t.Voice] = list;
                }
                list.Add(t);
            }
            _assigned = 0;
            _orphans = 0;
            foreach (KeyValuePair<string, List<Take>> kv in _byVoice)
            {
                kv.Value.Sort(delegate (Take a, Take b)
                {
                    int c = a.FileIndex.CompareTo(b.FileIndex);
                    if (c != 0) return c;
                    c = a.Start.CompareTo(b.Start);
                    if (c != 0) return c;
                    return a.End.CompareTo(b.End);
                });
                if (_lineIndexByVoice.ContainsKey(kv.Key)) _assigned++;
                else _orphans += kv.Value.Count;
            }
            _indexDirty = false;
        }

        /// <summary>そのセリフのテイクを、録音順(音声ファイルの順→開始位置の順)で返す。</summary>
        public IList<Take> TakesFor(string voice)
        {
            EnsureIndex();
            List<Take> list;
            return _byVoice.TryGetValue(voice, out list) ? list : EmptyTakes;
        }

        /// <summary>採用テイク。明示指定があればそれ、なければ最後のテイク。</summary>
        public Take AdoptedTake(string voice)
        {
            IList<Take> list = TakesFor(voice);
            if (list.Count == 0) return null;
            Guid g;
            if (Data.Adopted.TryGetValue(voice, out g))
            {
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Id == g) return list[i];
            }
            return list[list.Count - 1];
        }

        public int AssignedLineCount
        {
            get { EnsureIndex(); return _assigned; }
        }

        /// <summary>セリフ一覧に存在しないボイス名を持つテイクの数。</summary>
        public int OrphanTakeCount
        {
            get { EnsureIndex(); return _orphans; }
        }

        public Take FindTake(Guid id)
        {
            foreach (Take t in Data.Takes)
                if (t.Id == id) return t;
            return null;
        }

        /// <summary>同じ音声ファイル内で、指定範囲と重なる既存テイクを返す。</summary>
        public List<Take> FindOverlaps(int fileIndex, long start, long end, Guid excludeId)
        {
            List<Take> result = new List<Take>();
            foreach (Take t in Data.Takes)
            {
                if (t.FileIndex != fileIndex) continue;
                if (t.Id == excludeId) continue;
                if (t.Start < end && start < t.End) result.Add(t);
            }
            return result;
        }

        // ------------------------------------------------------------ 変更系(元に戻す対象)

        private void PushUndo()
        {
            _undo.Add(MakeSnapshot());
            if (_undo.Count > 200) _undo.RemoveAt(0);
            _redo.Clear();
        }

        private Snapshot MakeSnapshot()
        {
            Snapshot s = new Snapshot();
            s.Takes = new List<Take>(Data.Takes.Count);
            foreach (Take t in Data.Takes) s.Takes.Add(t.Clone());
            s.Adopted = new Dictionary<string, Guid>(Data.Adopted);
            return s;
        }

        private void Restore(Snapshot s)
        {
            Data.Takes = s.Takes;
            Data.Adopted = s.Adopted;
        }

        private void MarkChanged()
        {
            Dirty = true;
            _indexDirty = true;
            EventHandler h = Changed;
            if (h != null) h(this, EventArgs.Empty);
        }

        public bool CanUndo { get { return _undo.Count > 0; } }
        public bool CanRedo { get { return _redo.Count > 0; } }

        public bool Undo()
        {
            if (_undo.Count == 0) return false;
            Snapshot s = _undo[_undo.Count - 1];
            _undo.RemoveAt(_undo.Count - 1);
            _redo.Add(MakeSnapshot());
            Restore(s);
            MarkChanged();
            return true;
        }

        public bool Redo()
        {
            if (_redo.Count == 0) return false;
            Snapshot s = _redo[_redo.Count - 1];
            _redo.RemoveAt(_redo.Count - 1);
            _undo.Add(MakeSnapshot());
            Restore(s);
            MarkChanged();
            return true;
        }

        public Take AddTake(string voice, int fileIndex, long start, long end)
        {
            PushUndo();
            Take t = new Take();
            t.Id = Guid.NewGuid();
            t.Voice = voice;
            t.FileIndex = fileIndex;
            t.Start = start;
            t.End = end;
            Data.Takes.Add(t);
            MarkChanged();
            return t;
        }

        /// <summary>複数のテイクを、まとめて追加する(元に戻す操作は、1回で戻る)。追加したテイクを返す。</summary>
        public List<Take> AddTakes(IList<NewTake> specs)
        {
            List<Take> added = new List<Take>();
            if (specs == null || specs.Count == 0) return added;

            PushUndo();
            foreach (NewTake spec in specs)
            {
                Take t = new Take();
                t.Id = Guid.NewGuid();
                t.Voice = spec.Voice;
                t.FileIndex = spec.FileIndex;
                t.Start = spec.Start;
                t.End = spec.End;
                Data.Takes.Add(t);
                added.Add(t);
            }
            MarkChanged();
            return added;
        }

        public bool UpdateTakeRange(Guid id, long start, long end)
        {
            Take t = FindTake(id);
            if (t == null) return false;
            PushUndo();
            // PushUndo後はスナップショットとは別オブジェクトなので、そのまま更新してよい
            t.Start = start;
            t.End = end;
            MarkChanged();
            return true;
        }

        public bool DeleteTake(Guid id)
        {
            Take t = FindTake(id);
            if (t == null) return false;
            PushUndo();
            Data.Takes.Remove(t);
            Guid g;
            if (Data.Adopted.TryGetValue(t.Voice, out g) && g == id) Data.Adopted.Remove(t.Voice);
            MarkChanged();
            return true;
        }

        /// <summary>指定したボイス名のセリフの、すべてのテイクをまとめて削除する(元に戻す操作は、1回で戻る)。削除したテイクの数を返す。</summary>
        public int DeleteTakesOfVoices(ICollection<string> voices)
        {
            int count = 0;
            foreach (Take t in Data.Takes)
            {
                if (voices.Contains(t.Voice)) count++;
            }
            if (count == 0) return 0;

            PushUndo();
            Data.Takes.RemoveAll(delegate (Take t) { return voices.Contains(t.Voice); });
            foreach (string v in voices) Data.Adopted.Remove(v);
            MarkChanged();
            return count;
        }

        /// <summary>採用テイクを指定する。最後のテイクを指定した場合は「指定なし(=最後)」に戻す。</summary>
        public void SetAdopted(string voice, Guid takeId)
        {
            IList<Take> list = TakesFor(voice);
            if (list.Count == 0) return;
            PushUndo();
            if (list[list.Count - 1].Id == takeId) Data.Adopted.Remove(voice);
            else Data.Adopted[voice] = takeId;
            MarkChanged();
        }

        // ------------------------------------------------------------ 音声ファイル

        public int AddAudio(WavInfo info)
        {
            for (int i = 0; i < Audio.Count; i++)
            {
                if (string.Equals(Audio[i].Info.Path, info.Path, StringComparison.OrdinalIgnoreCase)) return i;
            }

            Audio.Add(new AudioDoc(info));
            AudioRef r = new AudioRef();
            r.AbsolutePath = info.Path;
            r.FrameCount = info.FrameCount;
            r.FileSize = info.FileSize;
            r.LastWriteUtcTicks = info.LastWriteUtc.Ticks;
            Data.Audio.Add(r);
            MarkChanged();
            return Audio.Count - 1;
        }

        /// <summary>テイクが1つもない音声ファイルだけ、プロジェクトから外せる。</summary>
        public bool RemoveAudio(int index)
        {
            if (index < 0 || index >= Audio.Count) return false;
            foreach (Take t in Data.Takes)
                if (t.FileIndex == index) return false;

            foreach (Take t in Data.Takes)
                if (t.FileIndex > index) t.FileIndex--;

            Audio[index].Dispose();
            Audio.RemoveAt(index);
            Data.Audio.RemoveAt(index);
            _undo.Clear();
            _redo.Clear();
            MarkChanged();
            return true;
        }

        // ------------------------------------------------------------ 書き出し計画

        private static string Sanitize(string name)
        {
            char[] invalid = System.IO.Path.GetInvalidFileNameChars();
            StringBuilder sb = new StringBuilder(name.Length);
            foreach (char c in name)
                sb.Append(Array.IndexOf(invalid, c) >= 0 ? '_' : c);
            return sb.ToString();
        }

        /// <summary>
        /// 書き出し対象の一覧を作る。採用テイクは「ボイス名.wav」、それ以外は録音順の番号で「ボイス名_take番号.wav」。
        /// </summary>
        /// <param name="onlyVoices">指定すると、そのボイス名のセリフだけを対象にする(nullなら全部)。</param>
        public List<ExportItem> BuildExportPlan(string outDir, ICollection<string> onlyVoices = null)
        {
            List<ExportItem> items = new List<ExportItem>();
            HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> collisions = new List<string>();
            List<string> invalid = new List<string>();

            foreach (LineEntry line in Lines.Lines)
            {
                if (onlyVoices != null && !onlyVoices.Contains(line.VoiceName)) continue;
                IList<Take> list = TakesFor(line.VoiceName);
                if (list.Count == 0) continue;
                Take adopted = AdoptedTake(line.VoiceName);

                for (int i = 0; i < list.Count; i++)
                {
                    Take t = list[i];
                    bool isAdopted = ReferenceEquals(t, adopted);
                    string baseName = isAdopted ? line.VoiceName : line.VoiceName + "_take" + (i + 1);
                    string fileName = Sanitize(baseName) + ".wav";
                    string path = System.IO.Path.Combine(outDir, fileName);

                    if (t.FileIndex < 0 || t.FileIndex >= Audio.Count)
                    {
                        invalid.Add(baseName + ": 音声ファイルの参照が不正です");
                        continue;
                    }
                    AudioDoc doc = Audio[t.FileIndex];
                    if (t.Start < 0 || t.End > doc.Info.FrameCount || t.End <= t.Start)
                    {
                        invalid.Add(baseName + ": 範囲が音声ファイルの長さを超えています");
                        continue;
                    }
                    if (!used.Add(path)) collisions.Add(fileName);

                    ExportItem item = new ExportItem();
                    item.Take = t;
                    item.Doc = doc;
                    item.FileName = fileName;
                    item.Path = path;
                    item.IsAdopted = isAdopted;
                    item.RecordIndex = i + 1;
                    items.Add(item);
                }
            }

            if (invalid.Count > 0)
                throw new InvalidOperationException("書き出せないテイクがあります:\n" + string.Join("\n", invalid.GetRange(0, Math.Min(10, invalid.Count))));
            if (collisions.Count > 0)
                throw new InvalidOperationException("出力ファイル名が重複します:\n" + string.Join("\n", collisions.GetRange(0, Math.Min(10, collisions.Count))));
            return items;
        }

        /// <summary>テイク以外の設定(無音検出の設定など)を変更したときに呼ぶ。未保存の状態にする。</summary>
        public void TouchSettings()
        {
            Dirty = true;
        }

        // ------------------------------------------------------------ 書き起こし

        public IList<TranscriptSegment> TranscriptOf(int fileIndex)
        {
            if (fileIndex < 0 || fileIndex >= Data.Audio.Count) return new List<TranscriptSegment>();
            return Data.Audio[fileIndex].Transcript;
        }

        public long TranscribedUpTo(int fileIndex)
        {
            if (fileIndex < 0 || fileIndex >= Data.Audio.Count) return 0;
            return Data.Audio[fileIndex].TranscribedUpTo;
        }

        /// <summary>文字起こしの結果(1区間ぶん)を追加し、「ここまで済み」の位置を進める。</summary>
        public void AppendTranscript(int fileIndex, List<TranscriptSegment> segments, long upTo)
        {
            if (fileIndex < 0 || fileIndex >= Data.Audio.Count) return;
            AudioRef r = Data.Audio[fileIndex];
            if (segments != null) r.Transcript.AddRange(segments);
            if (upTo > r.TranscribedUpTo) r.TranscribedUpTo = upTo;
            Dirty = true;
            EventHandler<int> h = TranscriptChanged;
            if (h != null) h(this, fileIndex);
        }

        public void ClearTranscript(int fileIndex)
        {
            if (fileIndex < 0 || fileIndex >= Data.Audio.Count) return;
            AudioRef r = Data.Audio[fileIndex];
            r.Transcript.Clear();
            r.TranscribedUpTo = 0;
            Dirty = true;
            EventHandler<int> h = TranscriptChanged;
            if (h != null) h(this, fileIndex);
        }

        public void SetOutputFolder(string folder)
        {
            Data.OutputFolder = folder;
            MarkChanged();
        }

        // ------------------------------------------------------------ 書き出し状態(変更分の判定)

        /// <summary>そのセリフの「範囲と採用の組み合わせ」を表す文字列。変わっていれば、書き出し直しが必要。</summary>
        public string VoiceSignature(string voice)
        {
            IList<Take> takes = TakesFor(voice);
            Take adopted = AdoptedTake(voice);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < takes.Count; i++)
            {
                Take t = takes[i];
                sb.Append(t.FileIndex).Append(':').Append(t.Start).Append('-').Append(t.End);
                if (ReferenceEquals(t, adopted)) sb.Append('*');
                sb.Append(';');
            }
            return sb.ToString();
        }

        public ExportStatus GetExportStatus(string voice)
        {
            if (TakesFor(voice).Count == 0) return ExportStatus.None;
            if (string.IsNullOrEmpty(Data.OutputFolder) ||
                !string.Equals(Data.ExportedFolder, Data.OutputFolder, StringComparison.OrdinalIgnoreCase))
                return ExportStatus.Pending;

            string sig;
            if (Data.ExportedSignatures.TryGetValue(voice, out sig) && sig == VoiceSignature(voice))
                return ExportStatus.UpToDate;
            return ExportStatus.Pending;
        }

        /// <summary>指定したセリフを「書き出し済み」として記録する(出力先が変わっていたら、それまでの記録は破棄する)。</summary>
        public void MarkExported(IEnumerable<string> voices, string outDir)
        {
            if (!string.Equals(Data.ExportedFolder, outDir, StringComparison.OrdinalIgnoreCase))
            {
                Data.ExportedSignatures.Clear();
                Data.ExportedFolder = outDir;
            }
            foreach (string v in voices)
                Data.ExportedSignatures[v] = VoiceSignature(v);
            MarkChanged();
        }

        // ------------------------------------------------------------ 保存・読み込み

        private static string Rel(string baseDir, string full)
        {
            try { return System.IO.Path.GetRelativePath(baseDir, full); }
            catch { return full; }
        }

        public void Save(string path)
        {
            string full = System.IO.Path.GetFullPath(path);
            string dir = System.IO.Path.GetDirectoryName(full);

            Data.ListAbsolutePath = Lines.Path;
            Data.ListRelativePath = Rel(dir, Lines.Path);
            Data.ListHash = Lines.Hash;
            Data.ListLineCount = Lines.Lines.Count;

            for (int i = 0; i < Audio.Count && i < Data.Audio.Count; i++)
            {
                WavInfo info = Audio[i].Info;
                AudioRef r = Data.Audio[i];
                r.AbsolutePath = info.Path;
                r.RelativePath = Rel(dir, info.Path);
                r.FrameCount = info.FrameCount;
                r.FileSize = info.FileSize;
                r.LastWriteUtcTicks = info.LastWriteUtc.Ticks;
            }

            JsonSerializerOptions opt = new JsonSerializerOptions();
            opt.WriteIndented = true;
            string json = JsonSerializer.Serialize(Data, opt);

            string tmp = full + ".tmp";
            File.WriteAllText(tmp, json, new UTF8Encoding(false));
            if (File.Exists(full)) File.Replace(tmp, full, full + ".bak");
            else File.Move(tmp, full);

            ProjectPath = full;
            Dirty = false;
        }

        /// <param name="resolveMissing">ファイルが見つからないときに呼ばれる。(種別, 以前のパス) → 新しいパス(キャンセルならnull)</param>
        public static ProjectSession Load(string path, Func<string, string, string> resolveMissing)
        {
            string full = System.IO.Path.GetFullPath(path);
            string dir = System.IO.Path.GetDirectoryName(full);
            string json = File.ReadAllText(full, Encoding.UTF8);
            ProjectData data = JsonSerializer.Deserialize<ProjectData>(json);
            if (data == null) throw new InvalidDataException("プロジェクトファイルを読み込めませんでした。");
            if (data.Audio == null) data.Audio = new List<AudioRef>();
            if (data.Takes == null) data.Takes = new List<Take>();
            if (data.Adopted == null) data.Adopted = new Dictionary<string, Guid>();
            if (data.ExportedSignatures == null) data.ExportedSignatures = new Dictionary<string, string>();
            if (data.Silence == null) data.Silence = new SilenceParams();

            string listPath = ResolvePath(dir, data.ListRelativePath, data.ListAbsolutePath, "セリフ一覧", resolveMissing);
            if (listPath == null) throw new OperationCanceledException();
            LineListData lines = LineListLoader.Load(listPath);

            ProjectSession s = new ProjectSession(data, lines);
            s.ProjectPath = full;
            s.LoadWarnings.AddRange(lines.Warnings);

            if (!string.IsNullOrEmpty(data.ListHash) && data.ListHash != lines.Hash)
                s.LoadWarnings.Add("セリフ一覧が、前回保存したときから変更されています。ボイス名が変わっているセリフは、範囲が対応しなくなる場合があります。");

            for (int i = 0; i < data.Audio.Count; i++)
            {
                AudioRef r = data.Audio[i];
                if (r.Transcript == null) r.Transcript = new List<TranscriptSegment>();
                string audioPath = ResolvePath(dir, r.RelativePath, r.AbsolutePath, "音声ファイル", resolveMissing);
                if (audioPath == null)
                {
                    s.Dispose();
                    throw new OperationCanceledException();
                }
                WavInfo info = WavParser.Parse(audioPath);
                if (r.FrameCount != 0 && info.FrameCount != r.FrameCount)
                {
                    s.LoadWarnings.Add("音声ファイル「" + System.IO.Path.GetFileName(audioPath) +
                        "」の長さが、保存時と異なります。別のファイルに差し替えられていないか確認してください(範囲がずれる可能性があります)。");
                }
                s.Audio.Add(new AudioDoc(info));
                r.AbsolutePath = info.Path;
            }

            int orphan = 0;
            foreach (Take t in data.Takes)
                if (s.LineIndexOf(t.Voice) < 0) orphan++;
            if (orphan > 0)
                s.LoadWarnings.Add("セリフ一覧に存在しないボイス名のテイクが " + orphan + " 件あります(書き出し対象外になります)。");

            s.Dirty = false;
            return s;
        }

        private static string ResolvePath(string baseDir, string relative, string absolute, string kind, Func<string, string, string> resolveMissing)
        {
            if (!string.IsNullOrEmpty(relative))
            {
                try
                {
                    string p = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, relative));
                    if (File.Exists(p)) return p;
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(absolute) && File.Exists(absolute)) return absolute;
            if (resolveMissing == null) return null;
            return resolveMissing(kind, !string.IsNullOrEmpty(absolute) ? absolute : relative);
        }

        public void Dispose()
        {
            foreach (AudioDoc d in Audio) d.Dispose();
            Audio.Clear();
        }
    }
}
