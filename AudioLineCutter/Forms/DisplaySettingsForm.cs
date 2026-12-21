using System;
using System.Drawing;
using System.Windows.Forms;
using AudioLineCutter.Controls;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>
    /// 波形の色(波線・背景・各種範囲)と、範囲の濃さを設定するダイアログ。
    /// 変更はすぐに波形へ反映される(プレビュー)。キャンセルすると元に戻る。
    /// 各種範囲の表示/非表示は、メイン画面の、波形の上のツールバーで切り替える。
    /// </summary>
    public partial class DisplaySettingsForm : Form
    {
        private readonly DisplaySettings _working;
        private readonly Action<DisplaySettings> _apply;
        private bool _loading;

        public DisplaySettings Result
        {
            get { return _working; }
        }

        public DisplaySettingsForm(DisplaySettings initial, Action<DisplaySettings> apply)
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "DisplaySettingsForm");
            _working = initial.Clone();
            _apply = apply;
            LoadToControls(_working);
        }

        private static decimal ClampPercent(int v)
        {
            if (v < 0) v = 0;
            if (v > 100) v = 100;
            return v;
        }

        private static void SetSwatch(Button b, int rgb)
        {
            b.BackColor = ColorUtil.FromRgb(rgb, 255);
            // 色が明るいときは黒、暗いときは白の文字にする
            b.ForeColor = ColorUtil.IsLight(rgb) ? Color.Black : Color.White;
            b.Text = "#" + rgb.ToString("X6");
            b.Tag = rgb;
        }

        private void LoadToControls(DisplaySettings d)
        {
            _loading = true;
            try
            {
                SetSwatch(btnAdoptedColor, d.AdoptedColor);
                numAdopted.Value = ClampPercent(d.AdoptedOpacity);

                SetSwatch(btnOtherColor, d.OtherColor);
                numOther.Value = ClampPercent(d.OtherOpacity);

                SetSwatch(btnCutColor, d.CandidateCutColor);
                numCut.Value = ClampPercent(d.CandidateCutOpacity);

                SetSwatch(btnSpeechColor, d.CandidateSpeechColor);
                numSpeech.Value = ClampPercent(d.CandidateSpeechOpacity);

                SetSwatch(btnSelColor, d.SelectionColor);
                numSel.Value = ClampPercent(d.SelectionOpacity);

                SetSwatch(btnTranscriptColor, d.TranscriptColor);
                SetSwatch(btnWaveColor, d.WaveColor);
                SetSwatch(btnBgColor, d.BackgroundColor);
            }
            finally
            {
                _loading = false;
            }
        }

        private DisplaySettings ReadFromControls()
        {
            _working.AdoptedColor = (int)btnAdoptedColor.Tag;
            _working.AdoptedOpacity = (int)numAdopted.Value;

            _working.OtherColor = (int)btnOtherColor.Tag;
            _working.OtherOpacity = (int)numOther.Value;

            _working.CandidateCutColor = (int)btnCutColor.Tag;
            _working.CandidateCutOpacity = (int)numCut.Value;

            _working.CandidateSpeechColor = (int)btnSpeechColor.Tag;
            _working.CandidateSpeechOpacity = (int)numSpeech.Value;

            _working.SelectionColor = (int)btnSelColor.Tag;
            _working.SelectionOpacity = (int)numSel.Value;

            _working.TranscriptColor = (int)btnTranscriptColor.Tag;
            _working.WaveColor = (int)btnWaveColor.Tag;
            _working.BackgroundColor = (int)btnBgColor.Tag;
            return _working;
        }

        private void NotifyChanged()
        {
            if (_loading || _apply == null) return;
            _apply(ReadFromControls());
        }

        private void anyValue_Changed(object sender, EventArgs e)
        {
            NotifyChanged();
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            colorDialog1.Color = ColorUtil.FromRgb((int)b.Tag, 255);
            colorDialog1.FullOpen = true;
            if (colorDialog1.ShowDialog(this) != DialogResult.OK) return;
            SetSwatch(b, ColorUtil.ToRgb(colorDialog1.Color));
            NotifyChanged();
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            // 色と濃さだけを、既定値に戻す(表示のOn/Offは、この画面の対象外)
            DisplaySettings d = new DisplaySettings();
            LoadToControls(d);
            NotifyChanged();
        }
    }
}
