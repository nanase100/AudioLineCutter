namespace AudioLineCutter.Forms
{
    partial class ReadingSettingsForm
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
            this.checkEnabled = new System.Windows.Forms.CheckBox();
            this.labelMeCab = new System.Windows.Forms.Label();
            this.txtMeCab = new System.Windows.Forms.TextBox();
            this.btnMeCab = new System.Windows.Forms.Button();
            this.labelDic = new System.Windows.Forms.Label();
            this.txtDic = new System.Windows.Forms.TextBox();
            this.btnDic = new System.Windows.Forms.Button();
            this.labelArgs = new System.Windows.Forms.Label();
            this.txtArgs = new System.Windows.Forms.TextBox();
            this.labelRuby = new System.Windows.Forms.Label();
            this.txtRuby = new System.Windows.Forms.TextBox();
            this.btnRuby = new System.Windows.Forms.Button();
            this.labelSample = new System.Windows.Forms.Label();
            this.txtSample = new System.Windows.Forms.TextBox();
            this.btnTest = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.labelNote = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // checkEnabled
            // 
            this.checkEnabled.AutoSize = true;
            this.checkEnabled.Location = new System.Drawing.Point(16, 14);
            this.checkEnabled.Name = "checkEnabled";
            this.checkEnabled.Size = new System.Drawing.Size(400, 19);
            this.checkEnabled.TabIndex = 0;
            this.checkEnabled.Text = "書き起こしとセリフを、読み(ひらがな)にそろえて比べる(MeCab を使う)";
            this.checkEnabled.UseVisualStyleBackColor = true;
            // 
            // labelMeCab
            // 
            this.labelMeCab.AutoSize = true;
            this.labelMeCab.Location = new System.Drawing.Point(16, 46);
            this.labelMeCab.Name = "labelMeCab";
            this.labelMeCab.Size = new System.Drawing.Size(120, 15);
            this.labelMeCab.TabIndex = 1;
            this.labelMeCab.Text = "mecab.exe の場所:";
            // 
            // txtMeCab
            // 
            this.txtMeCab.Location = new System.Drawing.Point(16, 66);
            this.txtMeCab.Name = "txtMeCab";
            this.txtMeCab.Size = new System.Drawing.Size(520, 23);
            this.txtMeCab.TabIndex = 2;
            // 
            // btnMeCab
            // 
            this.btnMeCab.Location = new System.Drawing.Point(544, 64);
            this.btnMeCab.Name = "btnMeCab";
            this.btnMeCab.Size = new System.Drawing.Size(80, 26);
            this.btnMeCab.TabIndex = 3;
            this.btnMeCab.Text = "参照...";
            this.btnMeCab.UseVisualStyleBackColor = true;
            this.btnMeCab.Click += new System.EventHandler(this.btnMeCab_Click);
            // 
            // labelDic
            // 
            this.labelDic.AutoSize = true;
            this.labelDic.Location = new System.Drawing.Point(16, 100);
            this.labelDic.Name = "labelDic";
            this.labelDic.Size = new System.Drawing.Size(300, 15);
            this.labelDic.TabIndex = 4;
            this.labelDic.Text = "辞書のフォルダ(空欄なら、MeCab の既定の辞書):";
            // 
            // txtDic
            // 
            this.txtDic.Location = new System.Drawing.Point(16, 120);
            this.txtDic.Name = "txtDic";
            this.txtDic.Size = new System.Drawing.Size(520, 23);
            this.txtDic.TabIndex = 5;
            // 
            // btnDic
            // 
            this.btnDic.Location = new System.Drawing.Point(544, 118);
            this.btnDic.Name = "btnDic";
            this.btnDic.Size = new System.Drawing.Size(80, 26);
            this.btnDic.TabIndex = 6;
            this.btnDic.Text = "参照...";
            this.btnDic.UseVisualStyleBackColor = true;
            this.btnDic.Click += new System.EventHandler(this.btnDic_Click);
            // 
            // labelArgs
            // 
            this.labelArgs.AutoSize = true;
            this.labelArgs.Location = new System.Drawing.Point(16, 154);
            this.labelArgs.Name = "labelArgs";
            this.labelArgs.Size = new System.Drawing.Size(400, 15);
            this.labelArgs.TabIndex = 7;
            this.labelArgs.Text = "mecab に渡す引数(読みを出力する指定。既定: -Oyomi):";
            // 
            // txtArgs
            // 
            this.txtArgs.Location = new System.Drawing.Point(16, 174);
            this.txtArgs.Name = "txtArgs";
            this.txtArgs.Size = new System.Drawing.Size(608, 23);
            this.txtArgs.TabIndex = 8;
            // 
            // labelRuby
            // 
            this.labelRuby.AutoSize = true;
            this.labelRuby.Location = new System.Drawing.Point(16, 208);
            this.labelRuby.Name = "labelRuby";
            this.labelRuby.Size = new System.Drawing.Size(500, 15);
            this.labelRuby.TabIndex = 9;
            this.labelRuby.Text = "難読用語一覧のテキスト(任意。用語を、先に、一覧の読みに置き換えてから変換します):";
            // 
            // txtRuby
            // 
            this.txtRuby.Location = new System.Drawing.Point(16, 228);
            this.txtRuby.Name = "txtRuby";
            this.txtRuby.Size = new System.Drawing.Size(520, 23);
            this.txtRuby.TabIndex = 10;
            // 
            // btnRuby
            // 
            this.btnRuby.Location = new System.Drawing.Point(544, 226);
            this.btnRuby.Name = "btnRuby";
            this.btnRuby.Size = new System.Drawing.Size(80, 26);
            this.btnRuby.TabIndex = 11;
            this.btnRuby.Text = "参照...";
            this.btnRuby.UseVisualStyleBackColor = true;
            this.btnRuby.Click += new System.EventHandler(this.btnRuby_Click);
            // 
            // labelSample
            // 
            this.labelSample.AutoSize = true;
            this.labelSample.Location = new System.Drawing.Point(16, 266);
            this.labelSample.Name = "labelSample";
            this.labelSample.Size = new System.Drawing.Size(200, 15);
            this.labelSample.TabIndex = 12;
            this.labelSample.Text = "変換テスト(この文を、読みに変換):";
            // 
            // txtSample
            // 
            this.txtSample.Location = new System.Drawing.Point(16, 286);
            this.txtSample.Name = "txtSample";
            this.txtSample.Size = new System.Drawing.Size(520, 23);
            this.txtSample.TabIndex = 13;
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(544, 284);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(80, 26);
            this.btnTest.TabIndex = 14;
            this.btnTest.Text = "テスト";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(16, 318);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(608, 80);
            this.txtResult.TabIndex = 15;
            // 
            // labelNote
            // 
            this.labelNote.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelNote.Location = new System.Drawing.Point(16, 406);
            this.labelNote.Name = "labelNote";
            this.labelNote.Size = new System.Drawing.Size(608, 80);
            this.labelNote.TabIndex = 16;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(468, 496);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(76, 28);
            this.btnOk.TabIndex = 17;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(548, 496);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(76, 28);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "キャンセル";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // ReadingSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(640, 540);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.labelNote);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.txtSample);
            this.Controls.Add(this.labelSample);
            this.Controls.Add(this.btnRuby);
            this.Controls.Add(this.txtRuby);
            this.Controls.Add(this.labelRuby);
            this.Controls.Add(this.txtArgs);
            this.Controls.Add(this.labelArgs);
            this.Controls.Add(this.btnDic);
            this.Controls.Add(this.txtDic);
            this.Controls.Add(this.labelDic);
            this.Controls.Add(this.btnMeCab);
            this.Controls.Add(this.txtMeCab);
            this.Controls.Add(this.labelMeCab);
            this.Controls.Add(this.checkEnabled);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReadingSettingsForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "読み仮名の設定(MeCab)";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkEnabled;
        private System.Windows.Forms.Label labelMeCab;
        private System.Windows.Forms.TextBox txtMeCab;
        private System.Windows.Forms.Button btnMeCab;
        private System.Windows.Forms.Label labelDic;
        private System.Windows.Forms.TextBox txtDic;
        private System.Windows.Forms.Button btnDic;
        private System.Windows.Forms.Label labelArgs;
        private System.Windows.Forms.TextBox txtArgs;
        private System.Windows.Forms.Label labelRuby;
        private System.Windows.Forms.TextBox txtRuby;
        private System.Windows.Forms.Button btnRuby;
        private System.Windows.Forms.Label labelSample;
        private System.Windows.Forms.TextBox txtSample;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label labelNote;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
