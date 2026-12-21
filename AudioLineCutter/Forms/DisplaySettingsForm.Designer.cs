namespace AudioLineCutter.Forms
{
    partial class DisplaySettingsForm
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
            this.labelHdrColor = new System.Windows.Forms.Label();
            this.labelHdrOpacity = new System.Windows.Forms.Label();
            this.labelAdopted = new System.Windows.Forms.Label();
            this.btnAdoptedColor = new System.Windows.Forms.Button();
            this.numAdopted = new System.Windows.Forms.NumericUpDown();
            this.labelOther = new System.Windows.Forms.Label();
            this.btnOtherColor = new System.Windows.Forms.Button();
            this.numOther = new System.Windows.Forms.NumericUpDown();
            this.labelCut = new System.Windows.Forms.Label();
            this.btnCutColor = new System.Windows.Forms.Button();
            this.numCut = new System.Windows.Forms.NumericUpDown();
            this.labelSpeech = new System.Windows.Forms.Label();
            this.btnSpeechColor = new System.Windows.Forms.Button();
            this.numSpeech = new System.Windows.Forms.NumericUpDown();
            this.labelSel = new System.Windows.Forms.Label();
            this.btnSelColor = new System.Windows.Forms.Button();
            this.numSel = new System.Windows.Forms.NumericUpDown();
            this.labelTranscript = new System.Windows.Forms.Label();
            this.btnTranscriptColor = new System.Windows.Forms.Button();
            this.labelWave = new System.Windows.Forms.Label();
            this.btnWaveColor = new System.Windows.Forms.Button();
            this.labelBg = new System.Windows.Forms.Label();
            this.btnBgColor = new System.Windows.Forms.Button();
            this.labelNote = new System.Windows.Forms.Label();
            this.buttonReset = new System.Windows.Forms.Button();
            this.buttonOk = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            ((System.ComponentModel.ISupportInitialize)(this.numAdopted)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOther)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeech)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSel)).BeginInit();
            this.SuspendLayout();
            // 
            // labelHdrColor
            // 
            this.labelHdrColor.AutoSize = true;
            this.labelHdrColor.Location = new System.Drawing.Point(372, 16);
            this.labelHdrColor.Name = "labelHdrColor";
            this.labelHdrColor.Size = new System.Drawing.Size(50, 15);
            this.labelHdrColor.TabIndex = 0;
            this.labelHdrColor.Text = "色";
            // 
            // labelHdrOpacity
            // 
            this.labelHdrOpacity.AutoSize = true;
            this.labelHdrOpacity.Location = new System.Drawing.Point(462, 16);
            this.labelHdrOpacity.Name = "labelHdrOpacity";
            this.labelHdrOpacity.Size = new System.Drawing.Size(50, 15);
            this.labelHdrOpacity.TabIndex = 1;
            this.labelHdrOpacity.Text = "濃さ (%)";
            // 
            // labelAdopted
            // 
            this.labelAdopted.AutoSize = true;
            this.labelAdopted.Location = new System.Drawing.Point(16, 52);
            this.labelAdopted.Name = "labelAdopted";
            this.labelAdopted.Size = new System.Drawing.Size(200, 15);
            this.labelAdopted.TabIndex = 2;
            this.labelAdopted.Text = "採用テイクの範囲";
            // 
            // btnAdoptedColor
            // 
            this.btnAdoptedColor.Location = new System.Drawing.Point(372, 48);
            this.btnAdoptedColor.Name = "btnAdoptedColor";
            this.btnAdoptedColor.Size = new System.Drawing.Size(76, 26);
            this.btnAdoptedColor.TabIndex = 3;
            this.btnAdoptedColor.UseVisualStyleBackColor = false;
            this.btnAdoptedColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // numAdopted
            // 
            this.numAdopted.Location = new System.Drawing.Point(462, 49);
            this.numAdopted.Name = "numAdopted";
            this.numAdopted.Size = new System.Drawing.Size(64, 23);
            this.numAdopted.TabIndex = 4;
            this.numAdopted.Value = new decimal(new int[] { 22, 0, 0, 0 });
            this.numAdopted.ValueChanged += new System.EventHandler(this.anyValue_Changed);
            // 
            // labelOther
            // 
            this.labelOther.AutoSize = true;
            this.labelOther.Location = new System.Drawing.Point(16, 90);
            this.labelOther.Name = "labelOther";
            this.labelOther.Size = new System.Drawing.Size(200, 15);
            this.labelOther.TabIndex = 5;
            this.labelOther.Text = "採用でないテイクの範囲(リテイク)";
            // 
            // btnOtherColor
            // 
            this.btnOtherColor.Location = new System.Drawing.Point(372, 86);
            this.btnOtherColor.Name = "btnOtherColor";
            this.btnOtherColor.Size = new System.Drawing.Size(76, 26);
            this.btnOtherColor.TabIndex = 6;
            this.btnOtherColor.UseVisualStyleBackColor = false;
            this.btnOtherColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // numOther
            // 
            this.numOther.Location = new System.Drawing.Point(462, 87);
            this.numOther.Name = "numOther";
            this.numOther.Size = new System.Drawing.Size(64, 23);
            this.numOther.TabIndex = 7;
            this.numOther.Value = new decimal(new int[] { 22, 0, 0, 0 });
            this.numOther.ValueChanged += new System.EventHandler(this.anyValue_Changed);
            // 
            // labelCut
            // 
            this.labelCut.AutoSize = true;
            this.labelCut.Location = new System.Drawing.Point(16, 128);
            this.labelCut.Name = "labelCut";
            this.labelCut.Size = new System.Drawing.Size(200, 15);
            this.labelCut.TabIndex = 8;
            this.labelCut.Text = "区切り候補: 切り出し範囲(ギャップ付き。上端の帯を含む)";
            // 
            // btnCutColor
            // 
            this.btnCutColor.Location = new System.Drawing.Point(372, 124);
            this.btnCutColor.Name = "btnCutColor";
            this.btnCutColor.Size = new System.Drawing.Size(76, 26);
            this.btnCutColor.TabIndex = 9;
            this.btnCutColor.UseVisualStyleBackColor = false;
            this.btnCutColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // numCut
            // 
            this.numCut.Location = new System.Drawing.Point(462, 125);
            this.numCut.Name = "numCut";
            this.numCut.Size = new System.Drawing.Size(64, 23);
            this.numCut.TabIndex = 10;
            this.numCut.Value = new decimal(new int[] { 9, 0, 0, 0 });
            this.numCut.ValueChanged += new System.EventHandler(this.anyValue_Changed);
            // 
            // labelSpeech
            // 
            this.labelSpeech.AutoSize = true;
            this.labelSpeech.Location = new System.Drawing.Point(16, 166);
            this.labelSpeech.Name = "labelSpeech";
            this.labelSpeech.Size = new System.Drawing.Size(200, 15);
            this.labelSpeech.TabIndex = 11;
            this.labelSpeech.Text = "区切り候補: 音のある区間";
            // 
            // btnSpeechColor
            // 
            this.btnSpeechColor.Location = new System.Drawing.Point(372, 162);
            this.btnSpeechColor.Name = "btnSpeechColor";
            this.btnSpeechColor.Size = new System.Drawing.Size(76, 26);
            this.btnSpeechColor.TabIndex = 12;
            this.btnSpeechColor.UseVisualStyleBackColor = false;
            this.btnSpeechColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // numSpeech
            // 
            this.numSpeech.Location = new System.Drawing.Point(462, 163);
            this.numSpeech.Name = "numSpeech";
            this.numSpeech.Size = new System.Drawing.Size(64, 23);
            this.numSpeech.TabIndex = 13;
            this.numSpeech.Value = new decimal(new int[] { 12, 0, 0, 0 });
            this.numSpeech.ValueChanged += new System.EventHandler(this.anyValue_Changed);
            // 
            // labelSel
            // 
            this.labelSel.AutoSize = true;
            this.labelSel.Location = new System.Drawing.Point(16, 204);
            this.labelSel.Name = "labelSel";
            this.labelSel.Size = new System.Drawing.Size(200, 15);
            this.labelSel.TabIndex = 14;
            this.labelSel.Text = "選択範囲";
            // 
            // btnSelColor
            // 
            this.btnSelColor.Location = new System.Drawing.Point(372, 200);
            this.btnSelColor.Name = "btnSelColor";
            this.btnSelColor.Size = new System.Drawing.Size(76, 26);
            this.btnSelColor.TabIndex = 15;
            this.btnSelColor.UseVisualStyleBackColor = false;
            this.btnSelColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // numSel
            // 
            this.numSel.Location = new System.Drawing.Point(462, 201);
            this.numSel.Name = "numSel";
            this.numSel.Size = new System.Drawing.Size(64, 23);
            this.numSel.TabIndex = 16;
            this.numSel.Value = new decimal(new int[] { 27, 0, 0, 0 });
            this.numSel.ValueChanged += new System.EventHandler(this.anyValue_Changed);
            // 
            // labelTranscript
            // 
            this.labelTranscript.AutoSize = true;
            this.labelTranscript.Location = new System.Drawing.Point(16, 242);
            this.labelTranscript.Name = "labelTranscript";
            this.labelTranscript.Size = new System.Drawing.Size(200, 15);
            this.labelTranscript.TabIndex = 17;
            this.labelTranscript.Text = "書き起こしの文字";
            // 
            // btnTranscriptColor
            // 
            this.btnTranscriptColor.Location = new System.Drawing.Point(372, 238);
            this.btnTranscriptColor.Name = "btnTranscriptColor";
            this.btnTranscriptColor.Size = new System.Drawing.Size(76, 26);
            this.btnTranscriptColor.TabIndex = 18;
            this.btnTranscriptColor.UseVisualStyleBackColor = false;
            this.btnTranscriptColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // labelWave
            // 
            this.labelWave.AutoSize = true;
            this.labelWave.Location = new System.Drawing.Point(16, 280);
            this.labelWave.Name = "labelWave";
            this.labelWave.Size = new System.Drawing.Size(200, 15);
            this.labelWave.TabIndex = 19;
            this.labelWave.Text = "波形の波線";
            // 
            // btnWaveColor
            // 
            this.btnWaveColor.Location = new System.Drawing.Point(372, 276);
            this.btnWaveColor.Name = "btnWaveColor";
            this.btnWaveColor.Size = new System.Drawing.Size(76, 26);
            this.btnWaveColor.TabIndex = 20;
            this.btnWaveColor.UseVisualStyleBackColor = false;
            this.btnWaveColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // labelBg
            // 
            this.labelBg.AutoSize = true;
            this.labelBg.Location = new System.Drawing.Point(16, 318);
            this.labelBg.Name = "labelBg";
            this.labelBg.Size = new System.Drawing.Size(200, 15);
            this.labelBg.TabIndex = 21;
            this.labelBg.Text = "波形の背景(下地)";
            // 
            // btnBgColor
            // 
            this.btnBgColor.Location = new System.Drawing.Point(372, 314);
            this.btnBgColor.Name = "btnBgColor";
            this.btnBgColor.Size = new System.Drawing.Size(76, 26);
            this.btnBgColor.TabIndex = 22;
            this.btnBgColor.UseVisualStyleBackColor = false;
            this.btnBgColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // labelNote
            // 
            this.labelNote.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelNote.Location = new System.Drawing.Point(16, 358);
            this.labelNote.Name = "labelNote";
            this.labelNote.Size = new System.Drawing.Size(520, 34);
            this.labelNote.TabIndex = 23;
            this.labelNote.Text = "※各種範囲の表示 / 非表示は、波形の上のツールバー(または、数字キー 1～6)で切り替えます。";
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(16, 402);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(130, 30);
            this.buttonReset.TabIndex = 24;
            this.buttonReset.Text = "既定値に戻す";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // buttonOk
            // 
            this.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOk.Location = new System.Drawing.Point(348, 402);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(90, 30);
            this.buttonOk.TabIndex = 25;
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(448, 402);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(90, 30);
            this.buttonCancel.TabIndex = 26;
            this.buttonCancel.Text = "キャンセル";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // DisplaySettingsForm
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(558, 448);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.labelNote);
            this.Controls.Add(this.btnBgColor);
            this.Controls.Add(this.labelBg);
            this.Controls.Add(this.btnWaveColor);
            this.Controls.Add(this.labelWave);
            this.Controls.Add(this.btnTranscriptColor);
            this.Controls.Add(this.labelTranscript);
            this.Controls.Add(this.numSel);
            this.Controls.Add(this.btnSelColor);
            this.Controls.Add(this.labelSel);
            this.Controls.Add(this.numSpeech);
            this.Controls.Add(this.btnSpeechColor);
            this.Controls.Add(this.labelSpeech);
            this.Controls.Add(this.numCut);
            this.Controls.Add(this.btnCutColor);
            this.Controls.Add(this.labelCut);
            this.Controls.Add(this.numOther);
            this.Controls.Add(this.btnOtherColor);
            this.Controls.Add(this.labelOther);
            this.Controls.Add(this.numAdopted);
            this.Controls.Add(this.btnAdoptedColor);
            this.Controls.Add(this.labelAdopted);
            this.Controls.Add(this.labelHdrOpacity);
            this.Controls.Add(this.labelHdrColor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DisplaySettingsForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "波形の色の設定";
            ((System.ComponentModel.ISupportInitialize)(this.numAdopted)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOther)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeech)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelHdrColor;
        private System.Windows.Forms.Label labelHdrOpacity;
        private System.Windows.Forms.Label labelAdopted;
        private System.Windows.Forms.Button btnAdoptedColor;
        private System.Windows.Forms.NumericUpDown numAdopted;
        private System.Windows.Forms.Label labelOther;
        private System.Windows.Forms.Button btnOtherColor;
        private System.Windows.Forms.NumericUpDown numOther;
        private System.Windows.Forms.Label labelCut;
        private System.Windows.Forms.Button btnCutColor;
        private System.Windows.Forms.NumericUpDown numCut;
        private System.Windows.Forms.Label labelSpeech;
        private System.Windows.Forms.Button btnSpeechColor;
        private System.Windows.Forms.NumericUpDown numSpeech;
        private System.Windows.Forms.Label labelSel;
        private System.Windows.Forms.Button btnSelColor;
        private System.Windows.Forms.NumericUpDown numSel;
        private System.Windows.Forms.Label labelTranscript;
        private System.Windows.Forms.Button btnTranscriptColor;
        private System.Windows.Forms.Label labelWave;
        private System.Windows.Forms.Button btnWaveColor;
        private System.Windows.Forms.Label labelBg;
        private System.Windows.Forms.Button btnBgColor;
        private System.Windows.Forms.Label labelNote;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}
