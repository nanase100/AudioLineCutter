using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>範囲案の採用ログの、集計を表示するダイアログ。</summary>
    public partial class ProposalLogForm : Form
    {
        public ProposalLogForm()
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "ProposalLogForm");
            Reload();
        }

        private void Reload()
        {
            try
            {
                txtSummary.Text = ProposalLog.Summarize();
            }
            catch (Exception ex)
            {
                txtSummary.Text = "ログを読み込めませんでした: " + ex.Message;
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            string path = ProposalLog.FilePath;
            try
            {
                if (File.Exists(path))
                {
                    Process.Start("explorer.exe", "/select,\"" + path + "\"");
                }
                else
                {
                    string dir = Path.GetDirectoryName(path);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) Process.Start("explorer.exe", "\"" + dir + "\"");
                    else MessageBox.Show(this, "まだ、ログのファイルがありません。", "範囲案の採用ログ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "フォルダを開けませんでした。\n\n" + ex.Message, "範囲案の採用ログ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "記録したログを、すべて消去します。よろしいですか?", "範囲案の採用ログ",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                ProposalLog.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "消去できませんでした。\n\n" + ex.Message, "範囲案の採用ログ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Reload();
        }
    }
}
