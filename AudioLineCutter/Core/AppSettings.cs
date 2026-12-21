using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace AudioLineCutter.Core
{
    /// <summary>
    /// アプリ全体の設定(プロジェクトとは別)。作業フォルダ(なければ、exe と同じフォルダ)に settings.json があれば、それを使い、
    /// なければ、%AppData%\AudioLineCutter\settings.json に保存する。
    /// </summary>
    public sealed class AppSettings
    {
        public DisplaySettings Display { get; set; } = new DisplaySettings();
        public WhisperSettings Whisper { get; set; } = new WhisperSettings();
        public ReadingSettings Reading { get; set; } = new ReadingSettings();

        /// <summary>波形上を中クリックしたら、その位置から再生する。</summary>
        public bool MiddleClickPlay { get; set; } = true;

        /// <summary>再生速度(1.0～2.0倍。音の高さも、その分、変わる)。</summary>
        public double PlaybackSpeed { get; set; } = 1.0;

        /// <summary>速くして再生するとき、音の高さを保つ(声が高くならない)。</summary>
        public bool PitchHold { get; set; } = true;

        /// <summary>範囲案のあとで範囲を確定したとき、結果を、採用ログ(proposal_log.tsv)に記録する。</summary>
        public bool LogProposals { get; set; } = true;

        /// <summary>波形上のクリックで範囲を指定するモード(左クリック: 開始 / 右クリック: 終了)。</summary>
        public bool ClickSelectMode { get; set; } = false;

        /// <summary>各画面(ウインドウ・ダイアログ)の、位置・大きさ。キーは、画面の名前。</summary>
        public Dictionary<string, WindowBounds> Windows { get; set; } = new Dictionary<string, WindowBounds>();

        /// <summary>いま使っている設定(画面の位置・大きさの記録が、参照する)。</summary>
        public static AppSettings Current { get; set; }

        public static string FilePath
        {
            get
            {
                // 作業フォルダ(起動したときのカレントディレクトリ)の settings.json を優先し、なければ、exe と同じフォルダの
                // settings.json を使う(設定ごと、ツールを渡すとき用)
                string local = Path.Combine(AppPaths.StartDirectory, "settings.json");
                if (File.Exists(local)) return local;
                string besideExe = Path.Combine(AppPaths.ExeDirectory, "settings.json");
                if (File.Exists(besideExe)) return besideExe;
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "AudioLineCutter", "settings.json");
            }
        }

        public static AppSettings Load()
        {
            AppSettings s = LoadCore();
            if (s.Windows == null) s.Windows = new Dictionary<string, WindowBounds>();
            Current = s;
            return s;
        }

        private static AppSettings LoadCore()
        {
            try
            {
                string path = FilePath;
                if (File.Exists(path))
                {
                    AppSettings s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path, Encoding.UTF8));
                    if (s != null)
                    {
                        if (s.Display == null) s.Display = new DisplaySettings();
                        if (s.Whisper == null) s.Whisper = new WhisperSettings();
                        if (s.Reading == null) s.Reading = new ReadingSettings();
                        return s;
                    }
                }
            }
            catch
            {
                // 壊れた設定ファイルは無視して、既定値で起動する
            }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                string path = FilePath;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                JsonSerializerOptions opt = new JsonSerializerOptions();
                opt.WriteIndented = true;
                File.WriteAllText(path, JsonSerializer.Serialize(this, opt), new UTF8Encoding(false));
            }
            catch
            {
                // 設定の保存失敗は、動作に影響しないため無視する
            }
        }
    }
}
