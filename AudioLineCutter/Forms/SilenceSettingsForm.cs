using System;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>
    /// 無音検出・区切り候補・スナップの設定ダイアログ。
    /// 値を変えるたびに、波形上の候補にすぐ反映される(プレビュー)。キャンセルすると元に戻る。
    /// </summary>
    public partial class SilenceSettingsForm : Form
    {
        private readonly Func<SilenceParams, string> _preview;
        private readonly SilenceParams _working;
        private bool _loading;

        /// <param name="initial">現在の設定(この中の検出関連の項目を、画面に表示する)</param>
        /// <param name="preview">設定を受け取り、波形へ反映して、結果の説明文を返す</param>
        public SilenceSettingsForm(SilenceParams initial, Func<SilenceParams, string> preview)
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "SilenceSettingsForm");
            _preview = preview;
            _working = initial.Clone();
            LoadToControls(_working);
        }

        private static decimal Clamp(NumericUpDown n, double value)
        {
            decimal d = (decimal)value;
            if (d < n.Minimum) d = n.Minimum;
            if (d > n.Maximum) d = n.Maximum;
            return d;
        }

        private void LoadToControls(SilenceParams p)
        {
            _loading = true;
            try
            {
                checkBoxAuto.Checked = p.AutoThreshold;
                numMargin.Value = Clamp(numMargin, p.MarginDb);
                numThreshold.Value = Clamp(numThreshold, p.ThresholdDb);
                numMinSilence.Value = Clamp(numMinSilence, p.MinSilenceSec);
                numMinSpeech.Value = Clamp(numMinSpeech, p.MinSpeechSec);
                numGapBefore.Value = Clamp(numGapBefore, p.GapBeforeSec);
                numGapAfter.Value = Clamp(numGapAfter, p.GapAfterSec);
                numSnapMin.Value = Clamp(numSnapMin, p.SnapMinSilenceSec);
                UpdateEnabledState();
            }
            finally
            {
                _loading = false;
            }
        }

        private void UpdateEnabledState()
        {
            bool auto = checkBoxAuto.Checked;
            labelMargin.Enabled = auto;
            numMargin.Enabled = auto;
            labelThreshold.Enabled = !auto;
            numThreshold.Enabled = !auto;
        }

        private SilenceParams ReadParams()
        {
            _working.AutoThreshold = checkBoxAuto.Checked;
            _working.MarginDb = (double)numMargin.Value;
            _working.ThresholdDb = (double)numThreshold.Value;
            _working.MinSilenceSec = (double)numMinSilence.Value;
            _working.MinSpeechSec = (double)numMinSpeech.Value;
            _working.GapBeforeSec = (double)numGapBefore.Value;
            _working.GapAfterSec = (double)numGapAfter.Value;
            _working.SnapMinSilenceSec = (double)numSnapMin.Value;
            return _working;
        }

        private void RefreshPreview()
        {
            if (_loading || _preview == null) return;
            labelInfo.Text = _preview(ReadParams());
        }

        private void SilenceSettingsForm_Shown(object sender, EventArgs e)
        {
            RefreshPreview();
        }

        private void checkBoxAuto_CheckedChanged(object sender, EventArgs e)
        {
            UpdateEnabledState();
            RefreshPreview();
        }

        private void numeric_ValueChanged(object sender, EventArgs e)
        {
            RefreshPreview();
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            SilenceParams d = new SilenceParams();
            LoadToControls(d);
            RefreshPreview();
        }
    }
}
