using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>セリフ一覧から、割り当てるセリフを1つ選ぶダイアログ。</summary>
    public partial class LinePickerForm : Form
    {
        private readonly List<LineEntry> _lines;
        private readonly List<int> _visible = new List<int>();
        private int _initialLine;

        /// <summary>選ばれたセリフの番号(0始まり)。</summary>
        public int SelectedLine { get; private set; }

        public LinePickerForm(List<LineEntry> lines, int initialLine, string hint)
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "LinePickerForm");
            _lines = lines;
            _initialLine = initialLine;
            SelectedLine = -1;
            if (!string.IsNullOrEmpty(hint)) labelHint.Text = hint;
            Rebuild(initialLine);
        }

        private static string Display(LineEntry l)
        {
            string text = l.Text == null ? "" : l.Text.Replace("\t", " ");
            return (l.Index + 1) + "  " + l.VoiceName + "  " + text;
        }

        private void Rebuild(int keepLine)
        {
            string filter = textBoxFilter.Text.Trim();
            _visible.Clear();
            List<object> items = new List<object>();
            for (int i = 0; i < _lines.Count; i++)
            {
                LineEntry l = _lines[i];
                if (filter.Length > 0 &&
                    l.VoiceName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                    (l.Text == null || l.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                _visible.Add(i);
                items.Add(Display(l));
            }

            listBoxLines.BeginUpdate();
            try
            {
                listBoxLines.Items.Clear();
                listBoxLines.Items.AddRange(items.ToArray());
                int pos = keepLine >= 0 ? _visible.IndexOf(keepLine) : -1;
                if (pos >= 0) listBoxLines.SelectedIndex = pos;
                else if (listBoxLines.Items.Count > 0) listBoxLines.SelectedIndex = 0;
            }
            finally
            {
                listBoxLines.EndUpdate();
            }
        }

        private void LinePickerForm_Shown(object sender, EventArgs e)
        {
            listBoxLines.Focus();
        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            int keep = SelectedIndexToLine();
            Rebuild(keep >= 0 ? keep : _initialLine);
        }

        private int SelectedIndexToLine()
        {
            int idx = listBoxLines.SelectedIndex;
            if (idx < 0 || idx >= _visible.Count) return -1;
            return _visible[idx];
        }

        private void Accept()
        {
            int line = SelectedIndexToLine();
            if (line < 0)
            {
                MessageBox.Show(this, "セリフを選んでください。", "セリフを選ぶ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SelectedLine = line;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            Accept();
        }

        private void listBoxLines_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxLines.IndexFromPoint(listBoxLines.PointToClient(Cursor.Position)) >= 0) Accept();
        }
    }
}
