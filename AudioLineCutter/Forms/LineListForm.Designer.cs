namespace AudioLineCutter.Forms
{
    partial class LineListForm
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
			panelTop = new System.Windows.Forms.Panel();
			labelSummary = new System.Windows.Forms.Label();
			checkBoxUnassigned = new System.Windows.Forms.CheckBox();
			textBoxFilter = new System.Windows.Forms.TextBox();
			labelFilter = new System.Windows.Forms.Label();
			checkBoxFollow = new System.Windows.Forms.CheckBox();
			checkBoxPending = new System.Windows.Forms.CheckBox();
			buttonDeleteSelected = new System.Windows.Forms.Button();
			buttonExportChanged = new System.Windows.Forms.Button();
			buttonExportSelected = new System.Windows.Forms.Button();
			splitContainer1 = new System.Windows.Forms.SplitContainer();
			dataGridViewLines = new System.Windows.Forms.DataGridView();
			colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colVoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colText = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colExport = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colRanges = new System.Windows.Forms.DataGridViewTextBoxColumn();
			dataGridViewTakes = new System.Windows.Forms.DataGridView();
			colTkNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colTkFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colTkStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colTkEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colTkLen = new System.Windows.Forms.DataGridViewTextBoxColumn();
			colTkAdopted = new System.Windows.Forms.DataGridViewTextBoxColumn();
			panelButtons = new System.Windows.Forms.Panel();
			buttonDelete = new System.Windows.Forms.Button();
			buttonEdit = new System.Windows.Forms.Button();
			buttonAdopt = new System.Windows.Forms.Button();
			buttonPlay = new System.Windows.Forms.Button();
			buttonGoTo = new System.Windows.Forms.Button();
			panelTop.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
			splitContainer1.Panel1.SuspendLayout();
			splitContainer1.Panel2.SuspendLayout();
			splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridViewLines).BeginInit();
			((System.ComponentModel.ISupportInitialize)dataGridViewTakes).BeginInit();
			panelButtons.SuspendLayout();
			SuspendLayout();
			// 
			// panelTop
			// 
			panelTop.Controls.Add(labelSummary);
			panelTop.Controls.Add(checkBoxUnassigned);
			panelTop.Controls.Add(textBoxFilter);
			panelTop.Controls.Add(labelFilter);
			panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			panelTop.Location = new System.Drawing.Point(0, 0);
			panelTop.Name = "panelTop";
			panelTop.Size = new System.Drawing.Size(1100, 43);
			panelTop.TabIndex = 0;
			// 
			// labelSummary
			// 
			labelSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			labelSummary.Location = new System.Drawing.Point(490, 11);
			labelSummary.Name = "labelSummary";
			labelSummary.Size = new System.Drawing.Size(585, 20);
			labelSummary.TabIndex = 4;
			// 
			// checkBoxUnassigned
			// 
			checkBoxUnassigned.AutoSize = true;
			checkBoxUnassigned.Location = new System.Drawing.Point(352, 11);
			checkBoxUnassigned.Name = "checkBoxUnassigned";
			checkBoxUnassigned.Size = new System.Drawing.Size(132, 19);
			checkBoxUnassigned.TabIndex = 2;
			checkBoxUnassigned.Text = "未割り当てのみ表示";
			checkBoxUnassigned.UseVisualStyleBackColor = true;
			checkBoxUnassigned.CheckedChanged += checkBoxUnassigned_CheckedChanged;
			// 
			// textBoxFilter
			// 
			textBoxFilter.Location = new System.Drawing.Point(74, 9);
			textBoxFilter.Name = "textBoxFilter";
			textBoxFilter.Size = new System.Drawing.Size(260, 23);
			textBoxFilter.TabIndex = 1;
			textBoxFilter.TextChanged += textBoxFilter_TextChanged;
			// 
			// labelFilter
			// 
			labelFilter.AutoSize = true;
			labelFilter.Location = new System.Drawing.Point(12, 12);
			labelFilter.Name = "labelFilter";
			labelFilter.Size = new System.Drawing.Size(56, 15);
			labelFilter.TabIndex = 0;
			labelFilter.Text = "絞り込み:";
			// 
			// checkBoxFollow
			// 
			checkBoxFollow.AutoSize = true;
			checkBoxFollow.Checked = true;
			checkBoxFollow.CheckState = System.Windows.Forms.CheckState.Checked;
			checkBoxFollow.Location = new System.Drawing.Point(538, 12);
			checkBoxFollow.Name = "checkBoxFollow";
			checkBoxFollow.Size = new System.Drawing.Size(161, 19);
			checkBoxFollow.TabIndex = 3;
			checkBoxFollow.Text = "指定中のセリフに追従する";
			checkBoxFollow.UseVisualStyleBackColor = true;
			checkBoxFollow.Visible = false;
			// 
			// checkBoxPending
			// 
			checkBoxPending.AutoSize = true;
			checkBoxPending.Location = new System.Drawing.Point(566, 9);
			checkBoxPending.Name = "checkBoxPending";
			checkBoxPending.Size = new System.Drawing.Size(133, 19);
			checkBoxPending.TabIndex = 5;
			checkBoxPending.Text = "要書き出しのみ表示";
			checkBoxPending.UseVisualStyleBackColor = true;
			checkBoxPending.Visible = false;
			checkBoxPending.CheckedChanged += checkBoxPending_CheckedChanged;
			// 
			// buttonDeleteSelected
			// 
			buttonDeleteSelected.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			buttonDeleteSelected.Location = new System.Drawing.Point(759, 22);
			buttonDeleteSelected.Name = "buttonDeleteSelected";
			buttonDeleteSelected.Size = new System.Drawing.Size(208, 28);
			buttonDeleteSelected.TabIndex = 8;
			buttonDeleteSelected.Text = "選択したセリフのテイクをすべて削除 (Del)";
			buttonDeleteSelected.UseVisualStyleBackColor = true;
			buttonDeleteSelected.Visible = false;
			buttonDeleteSelected.Click += buttonDeleteSelected_Click;
			// 
			// buttonExportChanged
			// 
			buttonExportChanged.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			buttonExportChanged.Location = new System.Drawing.Point(746, 9);
			buttonExportChanged.Name = "buttonExportChanged";
			buttonExportChanged.Size = new System.Drawing.Size(100, 28);
			buttonExportChanged.TabIndex = 7;
			buttonExportChanged.Text = "変更分を書き出し";
			buttonExportChanged.UseVisualStyleBackColor = true;
			buttonExportChanged.Visible = false;
			buttonExportChanged.Click += buttonExportChanged_Click;
			// 
			// buttonExportSelected
			// 
			buttonExportSelected.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			buttonExportSelected.Location = new System.Drawing.Point(705, 3);
			buttonExportSelected.Name = "buttonExportSelected";
			buttonExportSelected.Size = new System.Drawing.Size(141, 28);
			buttonExportSelected.TabIndex = 6;
			buttonExportSelected.Text = "選択したセリフを書き出し";
			buttonExportSelected.UseVisualStyleBackColor = true;
			buttonExportSelected.Visible = false;
			buttonExportSelected.Click += buttonExportSelected_Click;
			// 
			// splitContainer1
			// 
			splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
			splitContainer1.Location = new System.Drawing.Point(0, 43);
			splitContainer1.Name = "splitContainer1";
			splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// splitContainer1.Panel1
			// 
			splitContainer1.Panel1.Controls.Add(dataGridViewLines);
			// 
			// splitContainer1.Panel2
			// 
			splitContainer1.Panel2.Controls.Add(dataGridViewTakes);
			splitContainer1.Panel2.Controls.Add(panelButtons);
			splitContainer1.Size = new System.Drawing.Size(1100, 597);
			splitContainer1.SplitterDistance = 404;
			splitContainer1.TabIndex = 1;
			// 
			// dataGridViewLines
			// 
			dataGridViewLines.AllowUserToAddRows = false;
			dataGridViewLines.AllowUserToDeleteRows = false;
			dataGridViewLines.AllowUserToResizeRows = false;
			dataGridViewLines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colNo, colVoice, colText, colCount, colExport, colRanges });
			dataGridViewLines.Dock = System.Windows.Forms.DockStyle.Fill;
			dataGridViewLines.Location = new System.Drawing.Point(0, 0);
			dataGridViewLines.Name = "dataGridViewLines";
			dataGridViewLines.ReadOnly = true;
			dataGridViewLines.RowHeadersVisible = false;
			dataGridViewLines.RowTemplate.Height = 23;
			dataGridViewLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			dataGridViewLines.Size = new System.Drawing.Size(1100, 404);
			dataGridViewLines.TabIndex = 0;
			dataGridViewLines.VirtualMode = true;
			dataGridViewLines.CellDoubleClick += dataGridViewLines_CellDoubleClick;
			dataGridViewLines.CellFormatting += dataGridViewLines_CellFormatting;
			dataGridViewLines.CellMouseClick += dataGridViewLines_CellMouseClick;
			dataGridViewLines.CellValueNeeded += dataGridViewLines_CellValueNeeded;
			dataGridViewLines.SelectionChanged += dataGridViewLines_SelectionChanged;
			dataGridViewLines.KeyDown += dataGridViewLines_KeyDown;
			// 
			// colNo
			// 
			colNo.HeaderText = "No.";
			colNo.Name = "colNo";
			colNo.ReadOnly = true;
			colNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colNo.Width = 56;
			// 
			// colVoice
			// 
			colVoice.HeaderText = "ボイス名";
			colVoice.Name = "colVoice";
			colVoice.ReadOnly = true;
			colVoice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colVoice.Width = 230;
			// 
			// colText
			// 
			colText.HeaderText = "セリフ";
			colText.MinimumWidth = 80;
			colText.Name = "colText";
			colText.ReadOnly = true;
			colText.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colText.Width = 420;
			// 
			// colCount
			// 
			colCount.HeaderText = "テイク数";
			colCount.Name = "colCount";
			colCount.ReadOnly = true;
			colCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colCount.Width = 64;
			// 
			// colExport
			// 
			colExport.HeaderText = "書き出し";
			colExport.Name = "colExport";
			colExport.ReadOnly = true;
			colExport.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colExport.Visible = false;
			colExport.Width = 84;
			// 
			// colRanges
			// 
			colRanges.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			colRanges.HeaderText = "切り出し範囲(★=採用)";
			colRanges.MinimumWidth = 260;
			colRanges.Name = "colRanges";
			colRanges.ReadOnly = true;
			colRanges.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			// 
			// dataGridViewTakes
			// 
			dataGridViewTakes.AllowUserToAddRows = false;
			dataGridViewTakes.AllowUserToDeleteRows = false;
			dataGridViewTakes.AllowUserToResizeRows = false;
			dataGridViewTakes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewTakes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colTkNo, colTkFile, colTkStart, colTkEnd, colTkLen, colTkAdopted });
			dataGridViewTakes.Dock = System.Windows.Forms.DockStyle.Fill;
			dataGridViewTakes.Location = new System.Drawing.Point(0, 0);
			dataGridViewTakes.MultiSelect = false;
			dataGridViewTakes.Name = "dataGridViewTakes";
			dataGridViewTakes.ReadOnly = true;
			dataGridViewTakes.RowHeadersVisible = false;
			dataGridViewTakes.RowTemplate.Height = 23;
			dataGridViewTakes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			dataGridViewTakes.Size = new System.Drawing.Size(1100, 149);
			dataGridViewTakes.TabIndex = 0;
			dataGridViewTakes.CellDoubleClick += dataGridViewTakes_CellDoubleClick;
			dataGridViewTakes.CellMouseClick += dataGridViewTakes_CellMouseClick;
			dataGridViewTakes.KeyDown += dataGridViewTakes_KeyDown;
			// 
			// colTkNo
			// 
			colTkNo.HeaderText = "録音順";
			colTkNo.Name = "colTkNo";
			colTkNo.ReadOnly = true;
			colTkNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colTkNo.Width = 56;
			// 
			// colTkFile
			// 
			colTkFile.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			colTkFile.HeaderText = "音声ファイル";
			colTkFile.MinimumWidth = 100;
			colTkFile.Name = "colTkFile";
			colTkFile.ReadOnly = true;
			colTkFile.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			// 
			// colTkStart
			// 
			colTkStart.HeaderText = "開始";
			colTkStart.Name = "colTkStart";
			colTkStart.ReadOnly = true;
			colTkStart.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colTkStart.Width = 200;
			// 
			// colTkEnd
			// 
			colTkEnd.HeaderText = "終了";
			colTkEnd.Name = "colTkEnd";
			colTkEnd.ReadOnly = true;
			colTkEnd.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colTkEnd.Width = 200;
			// 
			// colTkLen
			// 
			colTkLen.HeaderText = "長さ";
			colTkLen.Name = "colTkLen";
			colTkLen.ReadOnly = true;
			colTkLen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colTkLen.Width = 110;
			// 
			// colTkAdopted
			// 
			colTkAdopted.HeaderText = "採用";
			colTkAdopted.Name = "colTkAdopted";
			colTkAdopted.ReadOnly = true;
			colTkAdopted.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			colTkAdopted.Width = 80;
			// 
			// panelButtons
			// 
			panelButtons.Controls.Add(checkBoxPending);
			panelButtons.Controls.Add(checkBoxFollow);
			panelButtons.Controls.Add(buttonDeleteSelected);
			panelButtons.Controls.Add(buttonExportChanged);
			panelButtons.Controls.Add(buttonDelete);
			panelButtons.Controls.Add(buttonEdit);
			panelButtons.Controls.Add(buttonExportSelected);
			panelButtons.Controls.Add(buttonAdopt);
			panelButtons.Controls.Add(buttonPlay);
			panelButtons.Controls.Add(buttonGoTo);
			panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
			panelButtons.Location = new System.Drawing.Point(0, 149);
			panelButtons.Name = "panelButtons";
			panelButtons.Size = new System.Drawing.Size(1100, 40);
			panelButtons.TabIndex = 1;
			// 
			// buttonDelete
			// 
			buttonDelete.Location = new System.Drawing.Point(432, 6);
			buttonDelete.Name = "buttonDelete";
			buttonDelete.Size = new System.Drawing.Size(100, 28);
			buttonDelete.TabIndex = 4;
			buttonDelete.Text = "テイクを削除";
			buttonDelete.UseVisualStyleBackColor = true;
			buttonDelete.Click += buttonDelete_Click;
			// 
			// buttonEdit
			// 
			buttonEdit.Location = new System.Drawing.Point(326, 6);
			buttonEdit.Name = "buttonEdit";
			buttonEdit.Size = new System.Drawing.Size(100, 28);
			buttonEdit.TabIndex = 3;
			buttonEdit.Text = "範囲を編集";
			buttonEdit.UseVisualStyleBackColor = true;
			buttonEdit.Click += buttonEdit_Click;
			// 
			// buttonAdopt
			// 
			buttonAdopt.Location = new System.Drawing.Point(220, 6);
			buttonAdopt.Name = "buttonAdopt";
			buttonAdopt.Size = new System.Drawing.Size(100, 28);
			buttonAdopt.TabIndex = 2;
			buttonAdopt.Text = "採用にする";
			buttonAdopt.UseVisualStyleBackColor = true;
			buttonAdopt.Click += buttonAdopt_Click;
			// 
			// buttonPlay
			// 
			buttonPlay.Location = new System.Drawing.Point(114, 6);
			buttonPlay.Name = "buttonPlay";
			buttonPlay.Size = new System.Drawing.Size(100, 28);
			buttonPlay.TabIndex = 1;
			buttonPlay.Text = "試聴";
			buttonPlay.UseVisualStyleBackColor = true;
			buttonPlay.Click += buttonPlay_Click;
			// 
			// buttonGoTo
			// 
			buttonGoTo.Location = new System.Drawing.Point(8, 6);
			buttonGoTo.Name = "buttonGoTo";
			buttonGoTo.Size = new System.Drawing.Size(100, 28);
			buttonGoTo.TabIndex = 0;
			buttonGoTo.Text = "波形で表示";
			buttonGoTo.UseVisualStyleBackColor = true;
			buttonGoTo.Click += buttonGoTo_Click;
			// 
			// LineListForm
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			ClientSize = new System.Drawing.Size(1100, 640);
			Controls.Add(splitContainer1);
			Controls.Add(panelTop);
			Name = "LineListForm";
			ShowIcon = false;
			StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			Text = "セリフ一覧";
			panelTop.ResumeLayout(false);
			panelTop.PerformLayout();
			splitContainer1.Panel1.ResumeLayout(false);
			splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
			splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridViewLines).EndInit();
			((System.ComponentModel.ISupportInitialize)dataGridViewTakes).EndInit();
			panelButtons.ResumeLayout(false);
			panelButtons.PerformLayout();
			ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelSummary;
        private System.Windows.Forms.CheckBox checkBoxFollow;
        private System.Windows.Forms.CheckBox checkBoxUnassigned;
        private System.Windows.Forms.TextBox textBoxFilter;
        private System.Windows.Forms.Label labelFilter;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dataGridViewLines;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colText;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExport;
        private System.Windows.Forms.CheckBox checkBoxPending;
        private System.Windows.Forms.Button buttonExportSelected;
        private System.Windows.Forms.Button buttonExportChanged;
        private System.Windows.Forms.Button buttonDeleteSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRanges;
        private System.Windows.Forms.DataGridView dataGridViewTakes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTkNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTkFile;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTkStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTkEnd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTkLen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTkAdopted;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonEdit;
        private System.Windows.Forms.Button buttonAdopt;
        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Button buttonGoTo;
    }
}
