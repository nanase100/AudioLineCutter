using System;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>位置(サンプル数または時間)を入力して移動するためのダイアログ。</summary>
    public partial class GoToForm : Form
    {
        private readonly int _sampleRate;
        private readonly long _totalFrames;

        /// <summary>入力された位置(フレーム)。</summary>
        public long ResultFrame { get; private set; }

        public GoToForm(int sampleRate, long totalFrames, long currentFrame)
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "GoToForm");
            _sampleRate = sampleRate;
            _totalFrames = totalFrames;
            //labelHint.Text = "サンプル数(例: 123456)または時間(例: 1:02:03.456 / 12.5 = 12.5秒)\r\n" +                             "全体の長さ: " + TimeFormat.Both(totalFrames, sampleRate);
            textBoxPosition.Text = TimeFormat.Time(Math.Max(0L, currentFrame), sampleRate);
        }

        private void GoToForm_Shown(object sender, EventArgs e)
        {
            textBoxPosition.SelectAll();
            textBoxPosition.Focus();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            long frame;
            if (!TimeFormat.TryParse(textBoxPosition.Text, _sampleRate, out frame))
            {
                MessageBox.Show(this, "位置を解釈できません。サンプル数、または「1:02:03.456」のような時間で入力してください。",
                    "位置へ移動", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (frame > _totalFrames) frame = _totalFrames;
            ResultFrame = frame;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
