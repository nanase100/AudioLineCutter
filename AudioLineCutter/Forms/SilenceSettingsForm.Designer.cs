namespace AudioLineCutter.Forms
{
    partial class SilenceSettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.checkBoxAuto = new System.Windows.Forms.CheckBox();
            this.labelMargin = new System.Windows.Forms.Label();
            this.numMargin = new System.Windows.Forms.NumericUpDown();
            this.labelThreshold = new System.Windows.Forms.Label();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.labelMinSilence = new System.Windows.Forms.Label();
            this.numMinSilence = new System.Windows.Forms.NumericUpDown();
            this.labelMinSilenceHint = new System.Windows.Forms.Label();
            this.labelMinSpeech = new System.Windows.Forms.Label();
            this.numMinSpeech = new System.Windows.Forms.NumericUpDown();
            this.labelGapBefore = new System.Windows.Forms.Label();
            this.numGapBefore = new System.Windows.Forms.NumericUpDown();
            this.labelGapAfter = new System.Windows.Forms.Label();
            this.numGapAfter = new System.Windows.Forms.NumericUpDown();
            this.labelGapHint = new System.Windows.Forms.Label();
            this.labelSnapMin = new System.Windows.Forms.Label();
            this.numSnapMin = new System.Windows.Forms.NumericUpDown();
            this.labelSnapMinHint = new System.Windows.Forms.Label();
            this.labelInfo = new System.Windows.Forms.Label();
            this.buttonReset = new System.Windows.Forms.Button();
            this.buttonOk = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMargin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSilence)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSpeech)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGapBefore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSnapMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGapAfter)).BeginInit();
            this.SuspendLayout();
            // 
            // checkBoxAuto
            // 
            this.checkBoxAuto.AutoSize = true;
            this.checkBoxAuto.Checked = true;
            this.checkBoxAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAuto.Location = new System.Drawing.Point(16, 16);
            this.checkBoxAuto.Name = "checkBoxAuto";
            this.checkBoxAuto.Size = new System.Drawing.Size(300, 19);
            this.checkBoxAuto.TabIndex = 0;
            this.checkBoxAuto.Text = "しきい値を、音声全体の雑音レベルから自動で決める";
            this.checkBoxAuto.UseVisualStyleBackColor = true;
            this.checkBoxAuto.CheckedChanged += new System.EventHandler(this.checkBoxAuto_CheckedChanged);
            // 
            // labelMargin
            // 
            this.labelMargin.AutoSize = true;
            this.labelMargin.Location = new System.Drawing.Point(32, 52);
            this.labelMargin.Name = "labelMargin";
            this.labelMargin.Size = new System.Drawing.Size(180, 15);
            this.labelMargin.TabIndex = 1;
            this.labelMargin.Text = "雑音レベルからの上乗せ (dB)";
            // 
            // numMargin
            // 
            this.numMargin.DecimalPlaces = 1;
            this.numMargin.Location = new System.Drawing.Point(440, 48);
            this.numMargin.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            this.numMargin.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMargin.Name = "numMargin";
            this.numMargin.Size = new System.Drawing.Size(90, 23);
            this.numMargin.TabIndex = 2;
            this.numMargin.Value = new decimal(new int[] { 9, 0, 0, 0 });
            this.numMargin.ValueChanged += new System.EventHandler(this.numeric_ValueChanged);
            // 
            // labelThreshold
            // 
            this.labelThreshold.AutoSize = true;
            this.labelThreshold.Location = new System.Drawing.Point(32, 86);
            this.labelThreshold.Name = "labelThreshold";
            this.labelThreshold.Size = new System.Drawing.Size(260, 15);
            this.labelThreshold.TabIndex = 3;
            this.labelThreshold.Text = "手動のしきい値 (dBFS)  ※自動をオフにしたとき";
            // 
            // numThreshold
            // 
            this.numThreshold.DecimalPlaces = 1;
            this.numThreshold.Location = new System.Drawing.Point(440, 82);
            this.numThreshold.Maximum = new decimal(new int[] { 3, 0, 0, -2147483648 });
            this.numThreshold.Minimum = new decimal(new int[] { 100, 0, 0, -2147483648 });
            this.numThreshold.Name = "numThreshold";
            this.numThreshold.Size = new System.Drawing.Size(90, 23);
            this.numThreshold.TabIndex = 4;
            this.numThreshold.Value = new decimal(new int[] { 45, 0, 0, -2147483648 });
            this.numThreshold.ValueChanged += new System.EventHandler(this.numeric_ValueChanged);
            // 
            // labelMinSilence
            // 
            this.labelMinSilence.AutoSize = true;
            this.labelMinSilence.Location = new System.Drawing.Point(16, 126);
            this.labelMinSilence.Name = "labelMinSilence";
            this.labelMinSilence.Size = new System.Drawing.Size(200, 15);
            this.labelMinSilence.TabIndex = 5;
            this.labelMinSilence.Text = "セリフを区切る無音の長さ (秒)";
            // 
            // numMinSilence
            // 
            this.numMinSilence.DecimalPlaces = 2;
            this.numMinSilence.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            this.numMinSilence.Location = new System.Drawing.Point(440, 122);
            this.numMinSilence.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numMinSilence.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
            this.numMinSilence.Name = "numMinSilence";
            this.numMinSilence.Size = new System.Drawing.Size(90, 23);
            this.numMinSilence.TabIndex = 6;
            this.numMinSilence.Value = new decimal(new int[] { 10, 0, 0, 65536 });
            this.numMinSilence.ValueChanged += new System.EventHandler(this.numeric_ValueChanged);
            // 
            // labelMinSilenceHint
            // 
            this.labelMinSilenceHint.AutoSize = true;
            this.labelMinSilenceHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelMinSilenceHint.Location = new System.Drawing.Point(32, 146);
            this.labelMinSilenceHint.Name = "labelMinSilenceHint";
            this.labelMinSilenceHint.Size = new System.Drawing.Size(400, 15);
            this.labelMinSilenceHint.TabIndex = 7;
            this.labelMinSilenceHint.Text = "これより短い無音は、同じ発話(セリフの途中の間)として扱います。";
            // 
            // labelMinSpeech
            // 
            this.labelMinSpeech.AutoSize = true;
            this.labelMinSpeech.Location = new System.Drawing.Point(16, 178);
            this.labelMinSpeech.Name = "labelMinSpeech";
            this.labelMinSpeech.Size = new System.Drawing.Size(220, 15);
            this.labelMinSpeech.TabIndex = 8;
            this.labelMinSpeech.Text = "発話として扱う最小の長さ (秒)";
            // 
            // numMinSpeech
            // 
            this.numMinSpeech.DecimalPlaces = 2;
            this.numMinSpeech.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            this.numMinSpeech.Location = new System.Drawing.Point(440, 174);
            this.numMinSpeech.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numMinSpeech.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numMinSpeech.Name = "numMinSpeech";
            this.numMinSpeech.Size = new System.Drawing.Size(90, 23);
            this.numMinSpeech.TabIndex = 9;
            this.numMinSpeech.Value = new decimal(new int[] { 15, 0, 0, 131072 });
            this.numMinSpeech.ValueChanged += new System.EventHandler(this.numeric_ValueChanged);
            // 
            // labelGapBefore
            // 
            this.labelGapBefore.AutoSize = true;
            this.labelGapBefore.Location = new System.Drawing.Point(16, 214);
            this.labelGapBefore.Name = "labelGapBefore";
            this.labelGapBefore.Size = new System.Drawing.Size(220, 15);
            this.labelGapBefore.TabIndex = 10;
            this.labelGapBefore.Text = "ボイスの前のギャップ (秒)";
            // 
            // numGapBefore
            // 
            this.numGapBefore.DecimalPlaces = 2;
            this.numGapBefore.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            this.numGapBefore.Location = new System.Drawing.Point(440, 210);
            this.numGapBefore.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numGapBefore.Name = "numGapBefore";
            this.numGapBefore.Size = new System.Drawing.Size(90, 23);
            this.numGapBefore.TabIndex = 11;
            this.numGapBefore.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            this.numGapBefore.ValueChanged += new System.EventHandler(this.numeric_ValueChanged);
            // 
            // labelGapAfter
            // 
            this.labelGapAfter.AutoSize = true;
            this.labelGapAfter.Location = new System.Drawing.Point(16, 250);
            this.labelGapAfter.Name = "labelGapAfter";
            this.labelGapAfter.Size = new System.Drawing.Size(220, 15);
            this.labelGapAfter.TabIndex = 20;
            this.labelGapAfter.Text = "ボイスの後ろのギャップ (秒)";
            // 
            // numGapAfter
            // 
            this.numGapAfter.DecimalPlaces = 2;
            this.numGapAfter.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            this.numGapAfter.Location = new System.Drawing.Point(440, 246);
            this.numGapAfter.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numGapAfter.Name = "numGapAfter";
            this.numGapAfter.Size = new System.Drawing.Size(90, 23);
            this.numGapAfter.TabIndex = 21;
            this.numGapAfter.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            this.numGapAfter.ValueChanged += new System.EventHandler(this.numeric_ValueChanged);
            // 
            // labelGapHint
            // 
            this.labelGapHint.AutoSize = true;
            this.labelGapHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelGapHint.Location = new System.Drawing.Point(32, 272);
            this.labelGapHint.Name = "labelGapHint";
            this.labelGapHint.Size = new System.Drawing.Size(520, 15);
            this.labelGapHint.TabIndex = 12;
            this.labelGapHint.Text = "切り出し位置を、発話からこの距離だけ離した、無音の中に置きます。後ろを長めにすると、リバーブなどの余韻が切れにくくなります。";
            // 
            // labelSnapMin
            // 
            this.labelSnapMin.AutoSize = true;
            this.labelSnapMin.Location = new System.Drawing.Point(16, 302);
            this.labelSnapMin.Name = "labelSnapMin";
            this.labelSnapMin.Size = new System.Drawing.Size(280, 15);
            this.labelSnapMin.TabIndex = 13;
            this.labelSnapMin.Text = "スナップ対象にする無音の最小の長さ (秒)";
            // 
            // numSnapMin
            // 
            this.numSnapMin.DecimalPlaces = 2;
            this.numSnapMin.Increment = new decimal(new int[] { 2, 0, 0, 131072 });
            this.numSnapMin.Location = new System.Drawing.Point(440, 298);
            this.numSnapMin.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numSnapMin.Minimum = new decimal(new int[] { 2, 0, 0, 131072 });
            this.numSnapMin.Name = "numSnapMin";
            this.numSnapMin.Size = new System.Drawing.Size(90, 23);
            this.numSnapMin.TabIndex = 14;
            this.numSnapMin.Value = new decimal(new int[] { 12, 0, 0, 131072 });
            this.numSnapMin.ValueChanged += new System.EventHandler(this.numeric_ValueChanged);
            // 
            // labelSnapMinHint
            // 
            this.labelSnapMinHint.AutoSize = true;
            this.labelSnapMinHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelSnapMinHint.Location = new System.Drawing.Point(32, 322);
            this.labelSnapMinHint.Name = "labelSnapMinHint";
            this.labelSnapMinHint.Size = new System.Drawing.Size(520, 15);
            this.labelSnapMinHint.TabIndex = 15;
            this.labelSnapMinHint.Text = "小さくすると、セリフ内の短い間にも吸着します。(「セリフを区切る無音の長さ」より大きい値は、そちらに合わせます)";
            // 
            // labelInfo
            // 
            this.labelInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelInfo.Location = new System.Drawing.Point(16, 358);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Padding = new System.Windows.Forms.Padding(6);
            this.labelInfo.Size = new System.Drawing.Size(568, 72);
            this.labelInfo.TabIndex = 16;
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(16, 446);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(130, 30);
            this.buttonReset.TabIndex = 17;
            this.buttonReset.Text = "既定値に戻す";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // buttonOk
            // 
            this.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOk.Location = new System.Drawing.Point(394, 446);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(90, 30);
            this.buttonOk.TabIndex = 18;
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(494, 446);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(90, 30);
            this.buttonCancel.TabIndex = 19;
            this.buttonCancel.Text = "キャンセル";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // SilenceSettingsForm
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(600, 492);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.labelSnapMinHint);
            this.Controls.Add(this.numSnapMin);
            this.Controls.Add(this.labelSnapMin);
            this.Controls.Add(this.labelGapHint);
            this.Controls.Add(this.numGapAfter);
            this.Controls.Add(this.labelGapAfter);
            this.Controls.Add(this.numGapBefore);
            this.Controls.Add(this.labelGapBefore);
            this.Controls.Add(this.numMinSpeech);
            this.Controls.Add(this.labelMinSpeech);
            this.Controls.Add(this.labelMinSilenceHint);
            this.Controls.Add(this.numMinSilence);
            this.Controls.Add(this.labelMinSilence);
            this.Controls.Add(this.numThreshold);
            this.Controls.Add(this.labelThreshold);
            this.Controls.Add(this.numMargin);
            this.Controls.Add(this.labelMargin);
            this.Controls.Add(this.checkBoxAuto);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SilenceSettingsForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "無音検出の設定";
            this.Shown += new System.EventHandler(this.SilenceSettingsForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.numMargin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSilence)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSpeech)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGapBefore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSnapMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGapAfter)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBoxAuto;
        private System.Windows.Forms.Label labelMargin;
        private System.Windows.Forms.NumericUpDown numMargin;
        private System.Windows.Forms.Label labelThreshold;
        private System.Windows.Forms.NumericUpDown numThreshold;
        private System.Windows.Forms.Label labelMinSilence;
        private System.Windows.Forms.NumericUpDown numMinSilence;
        private System.Windows.Forms.Label labelMinSilenceHint;
        private System.Windows.Forms.Label labelMinSpeech;
        private System.Windows.Forms.NumericUpDown numMinSpeech;
        private System.Windows.Forms.Label labelGapBefore;
        private System.Windows.Forms.NumericUpDown numGapBefore;
        private System.Windows.Forms.Label labelGapAfter;
        private System.Windows.Forms.NumericUpDown numGapAfter;
        private System.Windows.Forms.Label labelGapHint;
        private System.Windows.Forms.Label labelSnapMin;
        private System.Windows.Forms.NumericUpDown numSnapMin;
        private System.Windows.Forms.Label labelSnapMinHint;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
    }
}
