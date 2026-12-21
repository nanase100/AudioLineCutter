using System;
using System.IO;

namespace AudioLineCutter.Core
{
    /// <summary>設定に書かれたパスの扱い。</summary>
    public static class AppPaths
    {
        // 起動したときの作業フォルダ(カレントディレクトリ)。ファイルを選ぶダイアログで、あとから変わってしまうため、最初に覚えておく。
        private static readonly string _startDirectory = Environment.CurrentDirectory;

        /// <summary>アプリの起動直後に呼んで、作業フォルダを覚えさせる。</summary>
        public static void Initialize()
        {
        }

        /// <summary>起動したときの作業フォルダ(カレントディレクトリ)。</summary>
        public static string StartDirectory
        {
            get { return _startDirectory; }
        }

        /// <summary>exe があるフォルダ。</summary>
        public static string ExeDirectory
        {
            get { return AppContext.BaseDirectory; }
        }

        /// <summary>
        /// 設定に書かれたパスを、実際に使うフルパスにする。
        /// 相対パスのときは、起動したときの作業フォルダを基準にする。そこに、ファイルもフォルダもなく、
        /// exe のあるフォルダを基準にした場所にはあるときは、そちらを使う。空のときは、そのまま返す。
        /// </summary>
        public static string Resolve(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return path;
            string p = path.Trim().Trim('"');
            if (Path.IsPathRooted(p)) return p;
            try
            {
                string a = Path.GetFullPath(Path.Combine(_startDirectory, p));
                if (File.Exists(a) || Directory.Exists(a)) return a;
                string b = Path.GetFullPath(Path.Combine(ExeDirectory, p));
                if (File.Exists(b) || Directory.Exists(b)) return b;
                return a;
            }
            catch (Exception)
            {
                return p;
            }
        }
    }
}
