namespace AudioLineCutter.Forms
{
    partial class WhisperSettingsForm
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
            this.labelExe = new System.Windows.Forms.Label();
            this.txtExe = new System.Windows.Forms.TextBox();
            this.btnExe = new System.Windows.Forms.Button();
            this.labelModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.btnModel = new System.Windows.Forms.Button();
            this.labelLang = new System.Windows.Forms.Label();
            this.txtLang = new System.Windows.Forms.TextBox();
            this.labelThreads = new System.Windows.Forms.Label();
            this.numThreads = new System.Windows.Forms.NumericUpDown();
            this.labelChunk = new System.Windows.Forms.Label();
            this.numChunk = new System.Windows.Forms.NumericUpDown();
            this.labelExtra = new System.Windows.Forms.Label();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.labelPrompt = new System.Windows.Forms.Label();
            this.txtPrompt = new System.Windows.Forms.TextBox();
            this.labelHelp = new System.Windows.Forms.Label();
            this.labelPathWarning = new System.Windows.Forms.Label();
            this.buttonTest = new System.Windows.Forms.Button();
            this.buttonOk = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numThreads)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChunk)).BeginInit();
            this.SuspendLayout();
            // 
            // labelExe
            // 
            this.labelExe.AutoSize = true;
            this.labelExe.Location = new System.Drawing.Point(16, 16);
            this.labelExe.Name = "labelExe";
            this.labelExe.Size = new System.Drawing.Size(300, 15);
            this.labelExe.TabIndex = 0;
            this.labelExe.Text = "whisper-cli.exe(whisper.cpp)のパス";
            // 
            // txtExe
            // 
            this.txtExe.Location = new System.Drawing.Point(16, 38);
            this.txtExe.Name = "txtExe";
            this.txtExe.Size = new System.Drawing.Size(508, 23);
            this.txtExe.TabIndex = 1;
            this.txtExe.TextChanged += new System.EventHandler(this.txtPath_TextChanged);
            // 
            // btnExe
            // 
            this.btnExe.Location = new System.Drawing.Point(532, 36);
            this.btnExe.Name = "btnExe";
            this.btnExe.Size = new System.Drawing.Size(80, 26);
            this.btnExe.TabIndex = 2;
            this.btnExe.Text = "参照...";
            this.btnExe.UseVisualStyleBackColor = true;
            this.btnExe.Click += new System.EventHandler(this.btnExe_Click);
            // 
            // labelModel
            // 
            this.labelModel.AutoSize = true;
            this.labelModel.Location = new System.Drawing.Point(16, 76);
            this.labelModel.Name = "labelModel";
            this.labelModel.Size = new System.Drawing.Size(300, 15);
            this.labelModel.TabIndex = 3;
            this.labelModel.Text = "モデルファイル(ggml-*.bin)のパス";
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(16, 98);
            this.txtModel.Name = "txtModel";
            this.txtModel.TextChanged += new System.EventHandler(this.txtPath_TextChanged);
            this.txtModel.Size = new System.Drawing.Size(508, 23);
            this.txtModel.TabIndex = 4;
            // 
            // btnModel
            // 
            this.btnModel.Location = new System.Drawing.Point(532, 96);
            this.btnModel.Name = "btnModel";
            this.btnModel.Size = new System.Drawing.Size(80, 26);
            this.btnModel.TabIndex = 5;
            this.btnModel.Text = "参照...";
            this.btnModel.UseVisualStyleBackColor = true;
            this.btnModel.Click += new System.EventHandler(this.btnModel_Click);
            // 
            // labelLang
            // 
            this.labelLang.AutoSize = true;
            this.labelLang.Location = new System.Drawing.Point(16, 138);
            this.labelLang.Name = "labelLang";
            this.labelLang.Size = new System.Drawing.Size(300, 15);
            this.labelLang.TabIndex = 6;
            this.labelLang.Text = "言語";
            // 
            // txtLang
            // 
            this.txtLang.Location = new System.Drawing.Point(16, 160);
            this.txtLang.Name = "txtLang";
            this.txtLang.Size = new System.Drawing.Size(80, 23);
            this.txtLang.TabIndex = 7;
            // 
            // labelThreads
            // 
            this.labelThreads.AutoSize = true;
            this.labelThreads.Location = new System.Drawing.Point(130, 138);
            this.labelThreads.Name = "labelThreads";
            this.labelThreads.Size = new System.Drawing.Size(300, 15);
            this.labelThreads.TabIndex = 8;
            this.labelThreads.Text = "スレッド数(0=既定)";
            // 
            // numThreads
            // 
            this.numThreads.Location = new System.Drawing.Point(130, 160);
            this.numThreads.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            this.numThreads.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numThreads.Name = "numThreads";
            this.numThreads.Size = new System.Drawing.Size(90, 23);
            this.numThreads.TabIndex = 9;
            this.numThreads.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // labelChunk
            // 
            this.labelChunk.AutoSize = true;
            this.labelChunk.Location = new System.Drawing.Point(250, 138);
            this.labelChunk.Name = "labelChunk";
            this.labelChunk.Size = new System.Drawing.Size(300, 15);
            this.labelChunk.TabIndex = 10;
            this.labelChunk.Text = "区切りの長さ (秒)";
            // 
            // numChunk
            // 
            this.numChunk.Location = new System.Drawing.Point(250, 160);
            this.numChunk.Maximum = new decimal(new int[] { 1800, 0, 0, 0 });
            this.numChunk.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numChunk.Name = "numChunk";
            this.numChunk.Size = new System.Drawing.Size(90, 23);
            this.numChunk.TabIndex = 11;
            this.numChunk.Value = new decimal(new int[] { 240, 0, 0, 0 });
            // 
            // labelExtra
            // 
            this.labelExtra.AutoSize = true;
            this.labelExtra.Location = new System.Drawing.Point(16, 198);
            this.labelExtra.Name = "labelExtra";
            this.labelExtra.Size = new System.Drawing.Size(300, 15);
            this.labelExtra.TabIndex = 12;
            this.labelExtra.Text = "追加の引数(whisper-cli に、そのまま渡します)";
            // 
            // txtExtra
            // 
            this.txtExtra.Location = new System.Drawing.Point(16, 220);
            this.txtExtra.Name = "txtExtra";
            this.txtExtra.Size = new System.Drawing.Size(596, 23);
            this.txtExtra.TabIndex = 13;
            // 
            // labelPrompt
            // 
            this.labelPrompt.AutoSize = true;
            this.labelPrompt.Location = new System.Drawing.Point(16, 258);
            this.labelPrompt.Name = "labelPrompt";
            this.labelPrompt.Size = new System.Drawing.Size(300, 15);
            this.labelPrompt.TabIndex = 14;
            this.labelPrompt.Text = "初期プロンプト(任意。固有名詞や言い回しの手がかり)";
            // 
            // txtPrompt
            // 
            this.txtPrompt.Location = new System.Drawing.Point(16, 280);
            this.txtPrompt.Multiline = true;
            this.txtPrompt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPrompt.Name = "txtPrompt";
            this.txtPrompt.Size = new System.Drawing.Size(596, 50);
            this.txtPrompt.TabIndex = 15;
            // 
            // labelPathWarning
            // 
            this.labelPathWarning.ForeColor = System.Drawing.Color.Firebrick;
            this.labelPathWarning.Location = new System.Drawing.Point(16, 338);
            this.labelPathWarning.Name = "labelPathWarning";
            this.labelPathWarning.Size = new System.Drawing.Size(596, 34);
            this.labelPathWarning.TabIndex = 90;
            this.labelPathWarning.Text = "※ パスに日本語などの文字が含まれています。whisper-cli が失敗することがあるため、半角英数字だけのフォルダ(例: C:\\whisper)に移して指定することをお勧めします。";
            this.labelPathWarning.Visible = false;
            // 
            // labelHelp
            // 
            this.labelHelp.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelHelp.Location = new System.Drawing.Point(16, 376);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(596, 130);
            this.labelHelp.TabIndex = 16;
            this.labelHelp.Text = "【準備】\r\n1. whisper.cpp のリリース(Windows用のzip。CPU版、または、NVIDIA GPU用のCUDA版など)をダウンロードして、展開します。実行ファイルは、whisper-cli.exe(古い版では main.exe)です。\r\n2. ggml形式のモデル(例: ggml-medium.bin、ggml-large-v3.bin。精度が高いほど、時間がかかります)をダウンロードして、上に指定します。\r\n\r\n音声は、指定の長さごとに区切って、順に文字起こしします。1区間ごとに保存されるので、中断しても、続きから再開できます。";
            // 
            // buttonTest
            // 
            this.buttonTest.Location = new System.Drawing.Point(16, 516);
            this.buttonTest.Name = "buttonTest";
            this.buttonTest.Size = new System.Drawing.Size(130, 30);
            this.buttonTest.TabIndex = 17;
            this.buttonTest.Text = "起動テスト";
            this.buttonTest.UseVisualStyleBackColor = true;
            this.buttonTest.Click += new System.EventHandler(this.buttonTest_Click);
            // 
            // buttonOk
            // 
            this.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOk.Location = new System.Drawing.Point(424, 516);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(90, 30);
            this.buttonOk.TabIndex = 18;
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(522, 516);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(90, 30);
            this.buttonCancel.TabIndex = 19;
            this.buttonCancel.Text = "キャンセル";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // WhisperSettingsForm
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(628, 564);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.buttonTest);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.labelPathWarning);
            this.Controls.Add(this.txtPrompt);
            this.Controls.Add(this.labelPrompt);
            this.Controls.Add(this.txtExtra);
            this.Controls.Add(this.labelExtra);
            this.Controls.Add(this.numChunk);
            this.Controls.Add(this.labelChunk);
            this.Controls.Add(this.numThreads);
            this.Controls.Add(this.labelThreads);
            this.Controls.Add(this.txtLang);
            this.Controls.Add(this.labelLang);
            this.Controls.Add(this.btnModel);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.labelModel);
            this.Controls.Add(this.btnExe);
            this.Controls.Add(this.txtExe);
            this.Controls.Add(this.labelExe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WhisperSettingsForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "文字起こしの設定";
            ((System.ComponentModel.ISupportInitialize)(this.numThreads)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChunk)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelExe;
        private System.Windows.Forms.TextBox txtExe;
        private System.Windows.Forms.Button btnExe;
        private System.Windows.Forms.Label labelModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Button btnModel;
        private System.Windows.Forms.Label labelLang;
        private System.Windows.Forms.TextBox txtLang;
        private System.Windows.Forms.Label labelThreads;
        private System.Windows.Forms.NumericUpDown numThreads;
        private System.Windows.Forms.Label labelChunk;
        private System.Windows.Forms.NumericUpDown numChunk;
        private System.Windows.Forms.Label labelExtra;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Label labelPrompt;
        private System.Windows.Forms.TextBox txtPrompt;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.Label labelPathWarning;
        private System.Windows.Forms.Button buttonTest;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
    }
}
