using System;
using System.Text;
using System.Windows.Forms;
using AudioLineCutter.Forms;

namespace AudioLineCutter
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            // Shift_JIS(コードページ932)を使えるようにする
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            // 起動したときの作業フォルダ(カレントディレクトリ)を、最初に覚えておく
            AudioLineCutter.Core.AppPaths.Initialize();

            ApplicationConfiguration.Initialize();

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate (object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                MessageBox.Show(
                    "予期しないエラーが発生しました。\n作業内容は、自動保存されたプロジェクトファイルから再開できます。\n\n" + e.Exception,
                    "AudioLineCutter", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            string initialProject = args.Length > 0 ? args[0] : null;
            Application.Run(new MainForm(initialProject));
        }
    }
}
