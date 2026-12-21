using System;

namespace AudioLineCutter.Core
{
    /// <summary>書き起こしの1区間(Whisperが返す、時刻つきの文章)。位置は、音声ファイルの先頭からのフレーム数。</summary>
    public sealed class TranscriptSegment
    {
        public long Start { get; set; }
        public long End { get; set; }
        public string Text { get; set; }
    }

    /// <summary>
    /// 文字起こし(Whisper)の設定。アプリ全体の設定として保存される。
    /// whisper.cpp のコマンドライン版(whisper-cli.exe など)と、ggml形式のモデルファイルを、別途用意して指定する。
    /// </summary>
    public sealed class WhisperSettings
    {
        /// <summary>whisper-cli.exe(古いバージョンでは main.exe)のパス。</summary>
        public string ExePath { get; set; } = "";
        /// <summary>ggml形式のモデルファイル(例: ggml-medium.bin)のパス。</summary>
        public string ModelPath { get; set; } = "";
        public string Language { get; set; } = "ja";
        /// <summary>スレッド数。0なら、whisper.cppの既定値に任せる。</summary>
        public int Threads { get; set; } = 0;
        /// <summary>whisper-cli に、そのまま渡す追加の引数。</summary>
        public string ExtraArgs { get; set; } = "-mc 0";
        /// <summary>初期プロンプト(固有名詞や言い回しの手がかり)。空なら指定しない。</summary>
        public string Prompt { get; set; } = "";
        /// <summary>音声を、この長さ(秒)ごとに区切って文字起こしする。区切りごとに保存されるので、中断しても再開できる。</summary>
        public int ChunkSeconds { get; set; } = 240;

        public WhisperSettings Clone()
        {
            return (WhisperSettings)MemberwiseClone();
        }

        /// <summary>実行・確認に使う設定。パスが相対パスのときは、exe のあるフォルダを基準にした、フルパスにする。</summary>
        public WhisperSettings Resolved()
        {
            WhisperSettings c = Clone();
            c.ExePath = AppPaths.Resolve(c.ExePath);
            c.ModelPath = AppPaths.Resolve(c.ModelPath);
            return c;
        }
    }
}
