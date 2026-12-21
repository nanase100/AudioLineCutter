using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>文字起こし(whisper.cpp)の設定ダイアログ。</summary>
    public partial class WhisperSettingsForm : Form
    {
        private readonly WhisperSettings _initial;

        public WhisperSettingsForm(WhisperSettings initial)
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "WhisperSettingsForm");
            _initial = initial.Clone();
            txtExe.Text = initial.ExePath ?? "";
            txtModel.Text = initial.ModelPath ?? "";
            txtLang.Text = string.IsNullOrWhiteSpace(initial.Language) ? "ja" : initial.Language;
            numThreads.Value = Clamp(numThreads, initial.Threads);
            numChunk.Value = Clamp(numChunk, initial.ChunkSeconds);
            txtExtra.Text = initial.ExtraArgs ?? "";
            txtPrompt.Text = initial.Prompt ?? "";
            UpdatePathWarning();
        }

        /// <summary>パスに、日本語などの文字が含まれていると、whisper-cli が失敗することがあるため、警告を表示する。</summary>
        private void UpdatePathWarning()
        {
            bool bad = !WhisperRunner.IsAscii(txtExe.Text) || !WhisperRunner.IsAscii(txtModel.Text);
            labelPathWarning.Visible = bad;
        }

        private void txtPath_TextChanged(object sender, EventArgs e)
        {
            UpdatePathWarning();
        }

        private static decimal Clamp(NumericUpDown n, int v)
        {
            decimal d = v;
            if (d < n.Minimum) d = n.Minimum;
            if (d > n.Maximum) d = n.Maximum;
            return d;
        }

        /// <summary>画面の内容を、設定として取り出す(OKで閉じたあとに呼ぶ)。</summary>
        public WhisperSettings GetSettings()
        {
            WhisperSettings s = _initial.Clone();
            s.ExePath = txtExe.Text.Trim();
            s.ModelPath = txtModel.Text.Trim();
            s.Language = string.IsNullOrWhiteSpace(txtLang.Text) ? "ja" : txtLang.Text.Trim();
            s.Threads = (int)numThreads.Value;
            s.ChunkSeconds = (int)numChunk.Value;
            s.ExtraArgs = txtExtra.Text.Trim();
            s.Prompt = txtPrompt.Text.Trim();
            return s;
        }

        private void btnExe_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "whisper-cli.exe(または main.exe)を選択";
                ofd.Filter = "実行ファイル (*.exe)|*.exe|すべてのファイル (*.*)|*.*";
                if (File.Exists(txtExe.Text)) ofd.InitialDirectory = Path.GetDirectoryName(txtExe.Text);
                if (ofd.ShowDialog(this) == DialogResult.OK) txtExe.Text = ofd.FileName;
            }
        }

        private void btnModel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "モデルファイル(ggml-*.bin)を選択";
                ofd.Filter = "ggmlモデル (*.bin)|*.bin|すべてのファイル (*.*)|*.*";
                if (File.Exists(txtModel.Text)) ofd.InitialDirectory = Path.GetDirectoryName(txtModel.Text);
                if (ofd.ShowDialog(this) == DialogResult.OK) txtModel.Text = ofd.FileName;
            }
        }

        /// <summary>whisper-cli を、ヘルプ表示(-h)で起動して、実行できるかを確かめる。</summary>
        private void buttonTest_Click(object sender, EventArgs e)
        {
            string exe = txtExe.Text.Trim();
            if (!File.Exists(exe))
            {
                MessageBox.Show(this, "whisper-cli.exe が見つかりません。", "起動テスト", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StringBuilder sb = new StringBuilder();
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = exe;
                psi.ArgumentList.Add("-h");
                psi.WorkingDirectory = Path.GetDirectoryName(exe);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;

                using (Process p = new Process())
                {
                    p.StartInfo = psi;
                    p.OutputDataReceived += delegate (object s, DataReceivedEventArgs ev)
                    {
                        if (ev.Data != null) lock (sb) { if (sb.Length < 4000) sb.AppendLine(ev.Data); }
                    };
                    p.ErrorDataReceived += delegate (object s, DataReceivedEventArgs ev)
                    {
                        if (ev.Data != null) lock (sb) { if (sb.Length < 4000) sb.AppendLine(ev.Data); }
                    };
                    p.Start();
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    if (!p.WaitForExit(15000))
                    {
                        try { p.Kill(true); } catch { }
                        MessageBox.Show(this, "15秒以内に終了しませんでした。", "起動テスト", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    p.WaitForExit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "起動できませんでした。\n\n" + ex.Message, "起動テスト", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string text;
            lock (sb) { text = sb.ToString(); }
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            StringBuilder head = new StringBuilder();
            for (int i = 0; i < Math.Min(8, lines.Length); i++) head.AppendLine(lines[i]);

            string model = txtModel.Text.Trim();
            string modelInfo = File.Exists(model)
                ? "モデルファイル: あり(" + (new FileInfo(model).Length / (1024 * 1024)) + " MB)"
                : "モデルファイル: 見つかりません";
            MessageBox.Show(this, "whisper-cli を起動できました。\n" + modelInfo + "\n\n" + head, "起動テスト",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
