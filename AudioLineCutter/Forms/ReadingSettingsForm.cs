using System;
using System.IO;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>読み仮名の変換(MeCab)の設定ダイアログ。</summary>
    public partial class ReadingSettingsForm : Form
    {
        public ReadingSettingsForm(ReadingSettings initial)
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "ReadingSettingsForm");
            checkEnabled.Checked = initial.Enabled;
            txtMeCab.Text = initial.MeCabPath ?? "";
            txtDic.Text = initial.DicDir ?? "";
            txtArgs.Text = string.IsNullOrWhiteSpace(initial.ExtraArgs) ? "-Oyomi" : initial.ExtraArgs;
            txtRuby.Text = initial.RubyListPath ?? "";
            txtSample.Text = "弾正少弼さまのお力添えを頂きたく存じまする";

            labelNote.Text =
                "・書き起こしとセリフの、両方を、MeCab で読み(ひらがな)に変換して、漢字の違いに関係なく、読みの近さで比べます。" +
                "文字のままの比較と、読みの比較の、よい方を使います。\n" +
                "・辞書は、UTF-8 / Shift_JIS などを、自動で判別します(mecab -D の出力から)。\n" +
                "・難読用語一覧(1列目: 用語、2列目: 読みの、タブ区切り)を指定すると、MeCab が間違えやすい語を、一覧の読みで補えます" +
                "(1文字の用語は、他の語の一部と区別がつかないため、使いません)。\n" +
                "・設定は、照合([照合]メニュー)と、範囲案の提示(G キー)に使われます。";
        }

        /// <summary>入力された内容を、設定として返す。</summary>
        public ReadingSettings GetSettings()
        {
            ReadingSettings s = new ReadingSettings();
            s.Enabled = checkEnabled.Checked;
            s.MeCabPath = txtMeCab.Text.Trim();
            s.DicDir = txtDic.Text.Trim();
            s.ExtraArgs = string.IsNullOrWhiteSpace(txtArgs.Text) ? "-Oyomi" : txtArgs.Text.Trim();
            s.RubyListPath = txtRuby.Text.Trim();
            return s;
        }

        private void btnMeCab_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "mecab.exe を選択";
                ofd.Filter = "mecab.exe|mecab.exe|実行ファイル (*.exe)|*.exe|すべてのファイル (*.*)|*.*";
                string current = txtMeCab.Text.Trim();
                if (File.Exists(current)) ofd.InitialDirectory = Path.GetDirectoryName(current);
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                txtMeCab.Text = ofd.FileName;
            }
        }

        private void btnDic_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "MeCab の辞書のフォルダ(dicrc があるフォルダ)を選択してください。";
                string current = txtDic.Text.Trim();
                if (Directory.Exists(current)) fbd.SelectedPath = current;
                if (fbd.ShowDialog(this) != DialogResult.OK) return;
                txtDic.Text = fbd.SelectedPath;
            }
        }

        private void btnRuby_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "難読用語一覧のテキストを選択";
                ofd.Filter = "テキスト (*.txt;*.tsv;*.csv)|*.txt;*.tsv;*.csv|すべてのファイル (*.*)|*.*";
                string current = txtRuby.Text.Trim();
                if (File.Exists(current)) ofd.InitialDirectory = Path.GetDirectoryName(current);
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                txtRuby.Text = ofd.FileName;
            }
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            ReadingSettings s = GetSettings();
            s.Enabled = true;
            string problem = ReadingConverter.Validate(s);
            if (problem != null)
            {
                txtResult.Text = problem;
                return;
            }
            string sample = txtSample.Text.Trim();
            if (sample.Length == 0)
            {
                txtResult.Text = "変換する文を入力してください。";
                return;
            }

            Cursor previous = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                ReadingConverter rc = new ReadingConverter(s);
                string raw = rc.ConvertRaw(sample);
                txtResult.Text = "MeCab の出力: " + raw + "\r\n比較に使う形(ひらがな): " + LineMatcher.Normalize(raw);
            }
            catch (Exception ex)
            {
                txtResult.Text = "変換に失敗しました: " + ex.Message;
            }
            finally
            {
                Cursor.Current = previous;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            ReadingSettings s = GetSettings();
            if (s.Enabled)
            {
                string problem = ReadingConverter.Validate(s);
                if (problem != null)
                {
                    MessageBox.Show(this, problem, "読み仮名の設定", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
