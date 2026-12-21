namespace AudioLineCutter.Forms
{
    partial class InspectionForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelSummary = new System.Windows.Forms.Label();
            this.dataGridViewItems = new System.Windows.Forms.DataGridView();
            this.colKind = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTranscript = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.buttonRecheck = new System.Windows.Forms.Button();
            this.buttonExport = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItems)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.labelSummary);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1100, 64);
            this.panelTop.TabIndex = 0;
            // 
            // labelSummary
            // 
            this.labelSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSummary.Location = new System.Drawing.Point(0, 0);
            this.labelSummary.Name = "labelSummary";
            this.labelSummary.Padding = new System.Windows.Forms.Padding(12, 10, 12, 0);
            this.labelSummary.Size = new System.Drawing.Size(1100, 64);
            this.labelSummary.TabIndex = 0;
            // 
            // dataGridViewItems
            // 
            this.dataGridViewItems.AllowUserToAddRows = false;
            this.dataGridViewItems.AllowUserToDeleteRows = false;
            this.dataGridViewItems.AllowUserToResizeRows = false;
            this.dataGridViewItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKind,
            this.colLine,
            this.colVoice,
            this.colPos,
            this.colDetail,
            this.colLineText,
            this.colTranscript});
            this.dataGridViewItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewItems.Location = new System.Drawing.Point(0, 64);
            this.dataGridViewItems.MultiSelect = false;
            this.dataGridViewItems.Name = "dataGridViewItems";
            this.dataGridViewItems.ReadOnly = true;
            this.dataGridViewItems.RowHeadersVisible = false;
            this.dataGridViewItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewItems.Size = new System.Drawing.Size(1100, 484);
            this.dataGridViewItems.TabIndex = 1;
            this.dataGridViewItems.SelectionChanged += new System.EventHandler(this.dataGridViewItems_SelectionChanged);
            // 
            // colKind
            // 
            this.colKind.HeaderText = "種別";
            this.colKind.Name = "colKind";
            this.colKind.ReadOnly = true;
            this.colKind.Width = 96;
            // 
            // colLine
            // 
            this.colLine.HeaderText = "セリフ";
            this.colLine.Name = "colLine";
            this.colLine.ReadOnly = true;
            this.colLine.Width = 52;
            // 
            // colVoice
            // 
            this.colVoice.HeaderText = "ボイス名";
            this.colVoice.Name = "colVoice";
            this.colVoice.ReadOnly = true;
            this.colVoice.Width = 170;
            // 
            // colPos
            // 
            this.colPos.HeaderText = "位置";
            this.colPos.Name = "colPos";
            this.colPos.ReadOnly = true;
            this.colPos.Width = 150;
            // 
            // colDetail
            // 
            this.colDetail.HeaderText = "内容";
            this.colDetail.Name = "colDetail";
            this.colDetail.ReadOnly = true;
            this.colDetail.Width = 340;
            // 
            // colLineText
            // 
            this.colLineText.HeaderText = "セリフ(一覧の内容)";
            this.colLineText.Name = "colLineText";
            this.colLineText.ReadOnly = true;
            this.colLineText.Width = 240;
            // 
            // colTranscript
            // 
            this.colTranscript.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTranscript.HeaderText = "書き起こし(テイクの範囲)";
            this.colTranscript.MinimumWidth = 120;
            this.colTranscript.Name = "colTranscript";
            this.colTranscript.ReadOnly = true;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.buttonClose);
            this.panelButtons.Controls.Add(this.buttonExport);
            this.panelButtons.Controls.Add(this.buttonRecheck);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 548);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(1100, 52);
            this.panelButtons.TabIndex = 2;
            // 
            // buttonRecheck
            // 
            this.buttonRecheck.Location = new System.Drawing.Point(12, 12);
            this.buttonRecheck.Name = "buttonRecheck";
            this.buttonRecheck.Size = new System.Drawing.Size(110, 28);
            this.buttonRecheck.TabIndex = 0;
            this.buttonRecheck.Text = "再検品";
            this.buttonRecheck.UseVisualStyleBackColor = true;
            this.buttonRecheck.Click += new System.EventHandler(this.buttonRecheck_Click);
            // 
            // buttonExport
            // 
            this.buttonExport.Location = new System.Drawing.Point(130, 12);
            this.buttonExport.Name = "buttonExport";
            this.buttonExport.Size = new System.Drawing.Size(190, 28);
            this.buttonExport.TabIndex = 1;
            this.buttonExport.Text = "テキストに書き出し...";
            this.buttonExport.UseVisualStyleBackColor = true;
            this.buttonExport.Click += new System.EventHandler(this.buttonExport_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Location = new System.Drawing.Point(1008, 12);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(80, 28);
            this.buttonClose.TabIndex = 2;
            this.buttonClose.Text = "閉じる";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // InspectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.dataGridViewItems);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(800, 360);
            this.Name = "InspectionForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "確定したテイクの検品";
            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItems)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelSummary;
        private System.Windows.Forms.DataGridView dataGridViewItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKind;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLine;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineText;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTranscript;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button buttonRecheck;
        private System.Windows.Forms.Button buttonExport;
        private System.Windows.Forms.Button buttonClose;
    }
}
