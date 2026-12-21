namespace AudioLineCutter.Forms
{
    partial class MatchReviewForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleHeader = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.checkBoxIgnoreExisting = new System.Windows.Forms.CheckBox();
            this.checkBoxRegisterEarlier = new System.Windows.Forms.CheckBox();
            this.checkBoxHideNone = new System.Windows.Forms.CheckBox();
            this.checkBoxHideExisting = new System.Windows.Forms.CheckBox();
            this.buttonRerun = new System.Windows.Forms.Button();
            this.labelMinScore = new System.Windows.Forms.Label();
            this.numericMinScore = new System.Windows.Forms.NumericUpDown();
            this.labelSummary = new System.Windows.Forms.Label();
            this.dataGridViewItems = new System.Windows.Forms.DataGridView();
            this.colApply = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTranscript = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompare = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.buttonPlay = new System.Windows.Forms.Button();
            this.buttonChangeLine = new System.Windows.Forms.Button();
            this.buttonClearLine = new System.Windows.Forms.Button();
            this.buttonCheckAll = new System.Windows.Forms.Button();
            this.buttonUncheckAll = new System.Windows.Forms.Button();
            this.buttonMerge = new System.Windows.Forms.Button();
            this.buttonUnmerge = new System.Windows.Forms.Button();
            this.buttonApply = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMinScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItems)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.labelSummary);
            this.panelTop.Controls.Add(this.numericMinScore);
            this.panelTop.Controls.Add(this.labelMinScore);
            this.panelTop.Controls.Add(this.buttonRerun);
            this.panelTop.Controls.Add(this.checkBoxHideExisting);
            this.panelTop.Controls.Add(this.checkBoxHideNone);
            this.panelTop.Controls.Add(this.checkBoxRegisterEarlier);
            this.panelTop.Controls.Add(this.checkBoxIgnoreExisting);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 96);
            this.panelTop.TabIndex = 0;
            // 
            // checkBoxIgnoreExisting
            // 
            this.checkBoxIgnoreExisting.AutoSize = true;
            this.checkBoxIgnoreExisting.Location = new System.Drawing.Point(12, 10);
            this.checkBoxIgnoreExisting.Name = "checkBoxIgnoreExisting";
            this.checkBoxIgnoreExisting.Size = new System.Drawing.Size(360, 19);
            this.checkBoxIgnoreExisting.TabIndex = 0;
            this.checkBoxIgnoreExisting.Text = "既存のテイクを無視して照合する(検証用: 既存との一致を右端に表示)";
            this.checkBoxIgnoreExisting.UseVisualStyleBackColor = true;
            // 
            // checkBoxRegisterEarlier
            // 
            this.checkBoxRegisterEarlier.AutoSize = true;
            this.checkBoxRegisterEarlier.Checked = true;
            this.checkBoxRegisterEarlier.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxRegisterEarlier.Location = new System.Drawing.Point(12, 36);
            this.checkBoxRegisterEarlier.Name = "checkBoxRegisterEarlier";
            this.checkBoxRegisterEarlier.Size = new System.Drawing.Size(360, 19);
            this.checkBoxRegisterEarlier.TabIndex = 1;
            this.checkBoxRegisterEarlier.Text = "前のテイク(NG・録り直し前)も、登録の対象(チェックあり)にする";
            this.checkBoxRegisterEarlier.UseVisualStyleBackColor = true;
            // 
            // checkBoxHideNone
            // 
            this.checkBoxHideNone.AutoSize = true;
            this.checkBoxHideNone.Location = new System.Drawing.Point(760, 10);
            this.checkBoxHideNone.Name = "checkBoxHideNone";
            this.checkBoxHideNone.Size = new System.Drawing.Size(128, 19);
            this.checkBoxHideNone.TabIndex = 2;
            this.checkBoxHideNone.Text = "「該当なし」を隠す";
            this.checkBoxHideNone.UseVisualStyleBackColor = true;
            this.checkBoxHideNone.CheckedChanged += new System.EventHandler(this.filter_CheckedChanged);
            // 
            // checkBoxHideExisting
            // 
            this.checkBoxHideExisting.AutoSize = true;
            this.checkBoxHideExisting.Location = new System.Drawing.Point(760, 36);
            this.checkBoxHideExisting.Name = "checkBoxHideExisting";
            this.checkBoxHideExisting.Size = new System.Drawing.Size(128, 19);
            this.checkBoxHideExisting.TabIndex = 3;
            this.checkBoxHideExisting.Text = "「登録済み」を隠す";
            this.checkBoxHideExisting.UseVisualStyleBackColor = true;
            this.checkBoxHideExisting.CheckedChanged += new System.EventHandler(this.filter_CheckedChanged);
            // 
            // buttonRerun
            // 
            this.buttonRerun.Location = new System.Drawing.Point(600, 22);
            this.buttonRerun.Name = "buttonRerun";
            this.buttonRerun.Size = new System.Drawing.Size(120, 28);
            this.buttonRerun.TabIndex = 4;
            this.buttonRerun.Text = "この設定で再照合";
            this.buttonRerun.UseVisualStyleBackColor = true;
            this.buttonRerun.Click += new System.EventHandler(this.buttonRerun_Click);
            // 
            // labelMinScore
            // 
            this.labelMinScore.AutoSize = true;
            this.labelMinScore.Location = new System.Drawing.Point(910, 12);
            this.labelMinScore.Name = "labelMinScore";
            this.labelMinScore.Size = new System.Drawing.Size(110, 15);
            this.labelMinScore.TabIndex = 6;
            this.labelMinScore.Text = "一致度の下限(%):";
            // 
            // numericMinScore
            // 
            this.numericMinScore.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericMinScore.Location = new System.Drawing.Point(1030, 8);
            this.numericMinScore.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericMinScore.Name = "numericMinScore";
            this.numericMinScore.Size = new System.Drawing.Size(60, 23);
            this.numericMinScore.TabIndex = 7;
            this.numericMinScore.ValueChanged += new System.EventHandler(this.filter_CheckedChanged);
            // 
            // labelSummary
            // 
            // 
            this.labelSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSummary.Location = new System.Drawing.Point(12, 62);
            this.labelSummary.Name = "labelSummary";
            this.labelSummary.Size = new System.Drawing.Size(1176, 28);
            this.labelSummary.TabIndex = 5;
            // 
            // dataGridViewItems
            // 
            this.dataGridViewItems.AllowUserToAddRows = false;
            this.dataGridViewItems.AllowUserToDeleteRows = false;
            this.dataGridViewItems.AllowUserToResizeRows = false;
            dataGridViewCellStyleHeader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dataGridViewItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyleHeader;
            this.dataGridViewItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colApply,
            this.colTime,
            this.colLen,
            this.colRole,
            this.colVoice,
            this.colScore,
            this.colLineText,
            this.colTranscript,
            this.colCompare});
            this.dataGridViewItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewItems.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataGridViewItems.Location = new System.Drawing.Point(0, 96);
            this.dataGridViewItems.Name = "dataGridViewItems";
            this.dataGridViewItems.RowHeadersVisible = false;
            this.dataGridViewItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewItems.Size = new System.Drawing.Size(1200, 548);
            this.dataGridViewItems.TabIndex = 1;
            this.dataGridViewItems.VirtualMode = true;
            this.dataGridViewItems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewItems_CellDoubleClick);
            this.dataGridViewItems.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridViewItems_CellFormatting);
            this.dataGridViewItems.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridViewItems_CellValueNeeded);
            this.dataGridViewItems.CellValuePushed += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridViewItems_CellValuePushed);
            this.dataGridViewItems.CurrentCellDirtyStateChanged += new System.EventHandler(this.dataGridViewItems_CurrentCellDirtyStateChanged);
            this.dataGridViewItems.SelectionChanged += new System.EventHandler(this.dataGridViewItems_SelectionChanged);
            // 
            // colApply
            // 
            this.colApply.HeaderText = "登録";
            this.colApply.Name = "colApply";
            this.colApply.Width = 44;
            // 
            // colTime
            // 
            this.colTime.HeaderText = "位置";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            this.colTime.Width = 100;
            // 
            // colLen
            // 
            this.colLen.HeaderText = "長さ(秒)";
            this.colLen.Name = "colLen";
            this.colLen.ReadOnly = true;
            this.colLen.Width = 62;
            // 
            // colRole
            // 
            this.colRole.HeaderText = "区分";
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            this.colRole.Width = 84;
            // 
            // colVoice
            // 
            this.colVoice.HeaderText = "ボイス名";
            this.colVoice.Name = "colVoice";
            this.colVoice.ReadOnly = true;
            this.colVoice.Width = 170;
            // 
            // colScore
            // 
            this.colScore.HeaderText = "一致度";
            this.colScore.Name = "colScore";
            this.colScore.ReadOnly = true;
            this.colScore.Width = 54;
            // 
            // colLineText
            // 
            this.colLineText.HeaderText = "セリフ(一覧の内容)";
            this.colLineText.Name = "colLineText";
            this.colLineText.ReadOnly = true;
            this.colLineText.Width = 330;
            // 
            // colTranscript
            // 
            this.colTranscript.HeaderText = "書き起こし(この範囲)";
            this.colTranscript.Name = "colTranscript";
            this.colTranscript.ReadOnly = true;
            this.colTranscript.Width = 330;
            // 
            // colCompare
            // 
            this.colCompare.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCompare.HeaderText = "補足・既存との比較";
            this.colCompare.MinimumWidth = 120;
            this.colCompare.Name = "colCompare";
            this.colCompare.ReadOnly = true;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.buttonUnmerge);
            this.panelButtons.Controls.Add(this.buttonMerge);
            this.panelButtons.Controls.Add(this.buttonClose);
            this.panelButtons.Controls.Add(this.buttonApply);
            this.panelButtons.Controls.Add(this.buttonUncheckAll);
            this.panelButtons.Controls.Add(this.buttonCheckAll);
            this.panelButtons.Controls.Add(this.buttonClearLine);
            this.panelButtons.Controls.Add(this.buttonChangeLine);
            this.panelButtons.Controls.Add(this.buttonPlay);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 608);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(1200, 88);
            this.panelButtons.TabIndex = 2;
            // 
            // buttonPlay
            // 
            this.buttonPlay.Location = new System.Drawing.Point(12, 12);
            this.buttonPlay.Name = "buttonPlay";
            this.buttonPlay.Size = new System.Drawing.Size(110, 28);
            this.buttonPlay.TabIndex = 0;
            this.buttonPlay.Text = "試聴 (Space)";
            this.buttonPlay.UseVisualStyleBackColor = true;
            this.buttonPlay.Click += new System.EventHandler(this.buttonPlay_Click);
            // 
            // buttonChangeLine
            // 
            this.buttonChangeLine.Location = new System.Drawing.Point(130, 12);
            this.buttonChangeLine.Name = "buttonChangeLine";
            this.buttonChangeLine.Size = new System.Drawing.Size(120, 28);
            this.buttonChangeLine.TabIndex = 1;
            this.buttonChangeLine.Text = "セリフを変更...";
            this.buttonChangeLine.UseVisualStyleBackColor = true;
            this.buttonChangeLine.Click += new System.EventHandler(this.buttonChangeLine_Click);
            // 
            // buttonClearLine
            // 
            this.buttonClearLine.Location = new System.Drawing.Point(258, 12);
            this.buttonClearLine.Name = "buttonClearLine";
            this.buttonClearLine.Size = new System.Drawing.Size(120, 28);
            this.buttonClearLine.TabIndex = 2;
            this.buttonClearLine.Text = "割り当てを外す";
            this.buttonClearLine.UseVisualStyleBackColor = true;
            this.buttonClearLine.Click += new System.EventHandler(this.buttonClearLine_Click);
            // 
            // buttonCheckAll
            // 
            this.buttonCheckAll.Location = new System.Drawing.Point(396, 12);
            this.buttonCheckAll.Name = "buttonCheckAll";
            this.buttonCheckAll.Size = new System.Drawing.Size(200, 28);
            this.buttonCheckAll.TabIndex = 3;
            this.buttonCheckAll.Text = "割り当て済みを全部チェック";
            this.buttonCheckAll.UseVisualStyleBackColor = true;
            this.buttonCheckAll.Click += new System.EventHandler(this.buttonCheckAll_Click);
            // 
            // buttonUncheckAll
            // 
            this.buttonUncheckAll.Location = new System.Drawing.Point(604, 12);
            this.buttonUncheckAll.Name = "buttonUncheckAll";
            this.buttonUncheckAll.Size = new System.Drawing.Size(150, 28);
            this.buttonUncheckAll.TabIndex = 4;
            this.buttonUncheckAll.Text = "全部チェックを外す";
            this.buttonUncheckAll.UseVisualStyleBackColor = true;
            this.buttonUncheckAll.Click += new System.EventHandler(this.buttonUncheckAll_Click);
            // 
            // buttonMerge
            // 
            this.buttonMerge.Location = new System.Drawing.Point(12, 48);
            this.buttonMerge.Name = "buttonMerge";
            this.buttonMerge.Size = new System.Drawing.Size(130, 28);
            this.buttonMerge.TabIndex = 7;
            this.buttonMerge.Text = "選択行を結合";
            this.buttonMerge.UseVisualStyleBackColor = true;
            this.buttonMerge.Click += new System.EventHandler(this.buttonMerge_Click);
            // 
            // buttonUnmerge
            // 
            this.buttonUnmerge.Location = new System.Drawing.Point(150, 48);
            this.buttonUnmerge.Name = "buttonUnmerge";
            this.buttonUnmerge.Size = new System.Drawing.Size(130, 28);
            this.buttonUnmerge.TabIndex = 8;
            this.buttonUnmerge.Text = "結合を解除";
            this.buttonUnmerge.UseVisualStyleBackColor = true;
            this.buttonUnmerge.Click += new System.EventHandler(this.buttonUnmerge_Click);
            // 
            // buttonApply
            // 
            this.buttonApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonApply.Location = new System.Drawing.Point(900, 12);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(200, 28);
            this.buttonApply.TabIndex = 5;
            this.buttonApply.Text = "チェックしたものをテイクに登録";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Click += new System.EventHandler(this.buttonApply_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Location = new System.Drawing.Point(1108, 12);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(80, 28);
            this.buttonClose.TabIndex = 6;
            this.buttonClose.Text = "閉じる";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // MatchReviewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 696);
            this.Controls.Add(this.dataGridViewItems);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(900, 400);
            this.Name = "MatchReviewForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "セリフ一覧との照合の結果";
            ((System.ComponentModel.ISupportInitialize)(this.numericMinScore)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItems)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.CheckBox checkBoxIgnoreExisting;
        private System.Windows.Forms.CheckBox checkBoxRegisterEarlier;
        private System.Windows.Forms.CheckBox checkBoxHideNone;
        private System.Windows.Forms.CheckBox checkBoxHideExisting;
        private System.Windows.Forms.Button buttonRerun;
        private System.Windows.Forms.Label labelMinScore;
        private System.Windows.Forms.NumericUpDown numericMinScore;
        private System.Windows.Forms.Label labelSummary;
        private System.Windows.Forms.DataGridView dataGridViewItems;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colApply;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineText;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTranscript;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompare;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Button buttonChangeLine;
        private System.Windows.Forms.Button buttonClearLine;
        private System.Windows.Forms.Button buttonCheckAll;
        private System.Windows.Forms.Button buttonUncheckAll;
        private System.Windows.Forms.Button buttonMerge;
        private System.Windows.Forms.Button buttonUnmerge;
        private System.Windows.Forms.Button buttonApply;
        private System.Windows.Forms.Button buttonClose;
    }
}
