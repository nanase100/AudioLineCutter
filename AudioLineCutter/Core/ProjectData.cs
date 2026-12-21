using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AudioLineCutter.Core
{
    /// <summary>プロジェクトに登録した音声ファイルの参照情報。</summary>
    public sealed class AudioRef
    {
        public string RelativePath { get; set; }
        public string AbsolutePath { get; set; }
        public long FrameCount { get; set; }
        public long FileSize { get; set; }
        public long LastWriteUtcTicks { get; set; }

        /// <summary>この音声ファイルの書き起こし(開始位置の昇順)。</summary>
        public List<TranscriptSegment> Transcript { get; set; } = new List<TranscriptSegment>();

        /// <summary>ここまで(フレーム)は、文字起こし済み。中断したときは、ここから再開する。</summary>
        public long TranscribedUpTo { get; set; }
    }

    /// <summary>セリフ1件ぶんの切り出し範囲(1回の録音=1テイク)。End は含まない。</summary>
    public sealed class Take
    {
        public Guid Id { get; set; }
        public string Voice { get; set; }
        public int FileIndex { get; set; }
        public long Start { get; set; }
        public long End { get; set; }

        [JsonIgnore]
        public long Length { get { return End - Start; } }

        public Take Clone()
        {
            Take t = new Take();
            t.Id = Id;
            t.Voice = Voice;
            t.FileIndex = FileIndex;
            t.Start = Start;
            t.End = End;
            return t;
        }
    }

    /// <summary>プロジェクトファイル(JSON)の内容。</summary>
    public sealed class ProjectData
    {
        public int Version { get; set; } = 1;

        public string ListRelativePath { get; set; }
        public string ListAbsolutePath { get; set; }
        public string ListHash { get; set; }
        public int ListLineCount { get; set; }

        public List<AudioRef> Audio { get; set; } = new List<AudioRef>();
        public List<Take> Takes { get; set; } = new List<Take>();

        /// <summary>ユーザーが明示的に採用を指定したテイク(ボイス名→テイクID)。未指定なら最後のテイクが採用。</summary>
        public Dictionary<string, Guid> Adopted { get; set; } = new Dictionary<string, Guid>();

        public int CurrentLineIndex { get; set; }
        public int CurrentFileIndex { get; set; }
        public long ViewStart { get; set; }
        public double FramesPerPixel { get; set; }
        public string OutputFolder { get; set; }

        /// <summary>最後に書き出したときの、セリフごとの状態(範囲・採用の組み合わせ)。「変更分だけ書き出し」の判定に使う。</summary>
        public Dictionary<string, string> ExportedSignatures { get; set; } = new Dictionary<string, string>();

        /// <summary>上の状態を記録したときの出力先フォルダ。出力先が変わると、すべて未書き出し扱いになる。</summary>
        public string ExportedFolder { get; set; }

        /// <summary>無音検出・区切り候補・スナップの設定。</summary>
        public SilenceParams Silence { get; set; } = new SilenceParams();
    }
}
