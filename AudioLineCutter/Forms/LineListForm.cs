using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>
    /// セリフ一覧(ボイス名・セリフ内容)と、各セリフの切り出し範囲(テイク数ぶん)を表示するダイアログ。
    /// 行をクリックすると、該当範囲へ波形をスクロールする。
    /// </summary>
    public partial class LineListForm : Form
    {
        private ProjectSession _session;
        private readonly List<int> _visible = new List<int>();
        private int _currentLine = -1;
        private bool _suppress;

        /// <summary>
        /// 一覧の選択行が変わった(クリック、矢印キーなど)。そのセリフを「いま指定するセリフ」にして、波形も表示したい。
        /// 引数はセリフの番号(0始まり)。
        /// </summary>
        public event Action<int> LineActivated;
        /// <summary>
        /// メインウインドウと共通のキー(Space=試聴/停止、Esc=停止)を、メインウインドウに渡す。処理したときは true を返す。
        /// </summary>
        public Func<Keys, bool> MainKeyHandler;
        public event Action<Take> GoToTakeRequested;
        public event Action<Take> PlayTakeRequested;
        public event Action<Take> EditTakeRequested;
        /// <summary>「選択したセリフを書き出し」が押された。引数は、選択中のセリフのボイス名。</summary>
        public event Action<List<string>> ExportSelectedRequested;
        /// <summary>「変更分を書き出し」が押された。</summary>
        public event Action ExportChangedRequested;

        public LineListForm()
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "LineListForm");
        }

        public void SetSession(ProjectSession session)
        {
            _session = session;
            _currentLine = -1;
            RebuildView();
        }

        /// <summary>「いま指定するセリフ」が変わったときに呼ぶ。</summary>
        public void SetCurrentLine(int lineIndex)
        {
            _currentLine = lineIndex;
            dataGridViewLines.Invalidate();
            if (checkBoxFollow.Checked) FollowLine(lineIndex);
        }

        /// <summary>
        /// 外部(波形側の操作など)で「いま指定するセリフ」が変わったとき、一覧の選択行もそれに合わせる。
        /// すでに、その行が選択行の場合は、複数選択を崩さない。
        /// </summary>
        private void FollowLine(int lineIndex)
        {
            if (lineIndex < 0 || dataGridViewLines.RowCount == 0) return;
            int v = _visible.BinarySearch(lineIndex);

            if (v < 0) return;
            if (SelectedLineIndex() != lineIndex)
            {
                _suppress = true;
                try
                {
                    dataGridViewLines.ClearSelection();
                    dataGridViewLines.CurrentCell = dataGridViewLines.Rows[v].Cells[1];
                    dataGridViewLines.Rows[v].Selected = true;
                }
                finally
                {
                    _suppress = false;
                }
                RebuildTakesGrid();
            }
            ScrollToLine(lineIndex);
        }

        /// <summary>テイクの追加・変更・削除のあとに呼ぶ。</summary>
        public void RefreshAll()
        {
            if (_session == null) return;
            if (checkBoxUnassigned.Checked || checkBoxPending.Checked) RebuildView();
            else
            {
                dataGridViewLines.Invalidate();
                UpdateSummary();
                RebuildTakesGrid();
            }
        }

        // ------------------------------------------------------------ 表示の組み立て

        private void RebuildView()
        {
            if (_session == null)
            {
                _visible.Clear();
                dataGridViewLines.RowCount = 0;
                RebuildTakesGrid();
                UpdateSummary();
                return;
            }

            string filter = textBoxFilter.Text.Trim();
            bool unassignedOnly = checkBoxUnassigned.Checked;
            bool pendingOnly = checkBoxPending.Checked;
            int keep = SelectedLineIndex();

            _visible.Clear();
            List<LineEntry> lines = _session.Lines.Lines;
            for (int i = 0; i < lines.Count; i++)
            {
                LineEntry l = lines[i];
                if (unassignedOnly && _session.TakesFor(l.VoiceName).Count > 0) continue;
                if (pendingOnly && _session.GetExportStatus(l.VoiceName) != ExportStatus.Pending) continue;
                if (filter.Length > 0 &&
                    l.VoiceName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                    l.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                _visible.Add(i);
            }

            _suppress = true;
            try
            {
                dataGridViewLines.RowCount = 0;
                dataGridViewLines.RowCount = _visible.Count;
                if (keep >= 0)
                {
                    int v = _visible.BinarySearch(keep);
                    if (v >= 0 && v < dataGridViewLines.RowCount)
                    {
                        dataGridViewLines.CurrentCell = dataGridViewLines.Rows[v].Cells[1];
                    }
                }
            }
            finally
            {
                _suppress = false;
            }

            UpdateSummary();
            RebuildTakesGrid();
            if (checkBoxFollow.Checked && _currentLine >= 0) ScrollToLine(_currentLine);
        }

        private void UpdateSummary()
        {
            if (_session == null)
            {
                labelSummary.Text = "";
                return;
            }
            int total = _session.Lines.Lines.Count;
            int assigned = _session.AssignedLineCount;
            // 書き出し状況(要書き出し)は、表示しない(機能と、記録は、残してある)
            labelSummary.Text = "セリフ " + total + "件 / 割り当て済み " + assigned + " / 未割り当て " + (total - assigned) +
                                " / 表示中 " + _visible.Count;
        }

        private int SelectedLineIndex()
        {
            DataGridViewCell cell = dataGridViewLines.CurrentCell;
            if (cell == null) return -1;
            int r = cell.RowIndex;
            if (r < 0 || r >= _visible.Count) return -1;
            return _visible[r];
        }

        private void ScrollToLine(int lineIndex)
        {
            if (lineIndex < 0 || dataGridViewLines.RowCount == 0) return;
            int v = _visible.BinarySearch(lineIndex);
            if (v < 0) return;
            try
            {
                int firstShown = dataGridViewLines.FirstDisplayedScrollingRowIndex;
                int shown = dataGridViewLines.DisplayedRowCount(false);
                if (v >= firstShown && v < firstShown + shown - 1) return; // すでに見えている行では、スクロールしない
                dataGridViewLines.FirstDisplayedScrollingRowIndex = Math.Max(0, v - 3);
            }
            catch (InvalidOperationException)
            {
                // 表示領域が小さすぎる場合などは無視する
            }
        }

        private string RangesText(LineEntry line)
        {
            IList<Take> takes = _session.TakesFor(line.VoiceName);
            if (takes.Count == 0) return "";
            Take adopted = _session.AdoptedTake(line.VoiceName);
            bool multiFile = _session.Audio.Count > 1;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < takes.Count; i++)
            {
                Take t = takes[i];
                if (i > 0) sb.Append("  /  ");
                if (takes.Count > 1)
                {
                    sb.Append("T").Append(i + 1);
                    if (ReferenceEquals(t, adopted)) sb.Append("★");
                    sb.Append(" ");
                }
                if (multiFile) sb.Append("[F").Append(t.FileIndex + 1).Append("] ");
                int rate = RateOf(t);
                sb.Append(TimeFormat.Time(t.Start, rate)).Append("–").Append(TimeFormat.Time(t.End, rate));
            }
            return sb.ToString();
        }

        private int RateOf(Take t)
        {
            if (t.FileIndex >= 0 && t.FileIndex < _session.Audio.Count)
                return _session.Audio[t.FileIndex].Info.SampleRate;
            return 44100;
        }

        private void RebuildTakesGrid()
        {
            dataGridViewTakes.Rows.Clear();
            bool any = false;
            if (_session != null)
            {
                int li = SelectedLineIndex();
                if (li >= 0)
                {
                    LineEntry line = _session.Lines.Lines[li];
                    IList<Take> takes = _session.TakesFor(line.VoiceName);
                    Take adopted = _session.AdoptedTake(line.VoiceName);
                    for (int i = 0; i < takes.Count; i++)
                    {
                        Take t = takes[i];
                        int rate = RateOf(t);
                        string fileName = (t.FileIndex >= 0 && t.FileIndex < _session.Audio.Count)
                            ? _session.Audio[t.FileIndex].DisplayName : "?";
                        int row = dataGridViewTakes.Rows.Add(
                            (i + 1).ToString(),
                            fileName,
                            TimeFormat.Both(t.Start, rate),
                            TimeFormat.Both(t.End, rate),
                            TimeFormat.Time(t.Length, rate),
                            ReferenceEquals(t, adopted) ? "★採用" : "");
                        dataGridViewTakes.Rows[row].Tag = t;
                        if (ReferenceEquals(t, adopted))
                            dataGridViewTakes.CurrentCell = dataGridViewTakes.Rows[row].Cells[0];
                    }
                    any = takes.Count > 0;
                }
            }
            buttonGoTo.Enabled = any;
            buttonPlay.Enabled = any;
            buttonAdopt.Enabled = any;
            buttonEdit.Enabled = any;
            buttonDelete.Enabled = any;
        }

        private Take SelectedTake()
        {
            DataGridViewRow row = dataGridViewTakes.CurrentRow;
            if (row == null && dataGridViewTakes.Rows.Count > 0) row = dataGridViewTakes.Rows[0];
            if (row == null) return null;
            return row.Tag as Take;
        }

        // ------------------------------------------------------------ セリフ一覧のイベント

        private void dataGridViewLines_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (_session == null || e.RowIndex < 0 || e.RowIndex >= _visible.Count) return;
            int li = _visible[e.RowIndex];
            LineEntry l = _session.Lines.Lines[li];
            switch (e.ColumnIndex)
            {
                case 0: e.Value = (li + 1).ToString(); break;
                case 1: e.Value = l.VoiceName; break;
                case 2: e.Value = l.Text; break;
                case 3:
                    {
                        int n = _session.TakesFor(l.VoiceName).Count;
                        e.Value = n > 0 ? n.ToString() : "";
                        break;
                    }
                case 4:
                    {
                        ExportStatus st = _session.GetExportStatus(l.VoiceName);
                        e.Value = st == ExportStatus.UpToDate ? "済" : (st == ExportStatus.Pending ? "要書き出し" : "");
                        break;
                    }
                case 5: e.Value = RangesText(l); break;
            }
        }

        private void dataGridViewLines_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_session == null || e.RowIndex < 0 || e.RowIndex >= _visible.Count) return;
            int li = _visible[e.RowIndex];
            string voice = _session.Lines.Lines[li].VoiceName;
            if (li == _currentLine)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 238, 150);
                e.CellStyle.ForeColor = Color.Black;
            }
            else if (_session.TakesFor(voice).Count > 0)
            {
                e.CellStyle.BackColor = Color.FromArgb(226, 244, 228);
            }
            if (e.ColumnIndex == 4 && _session.GetExportStatus(voice) == ExportStatus.Pending)
            {
                e.CellStyle.ForeColor = Color.FromArgb(200, 90, 0);
            }
        }

        private void dataGridViewLines_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppress) return;
            RebuildTakesGrid();

            // 選択行が変わったら、そのセリフを「いま指定するセリフ」にして、波形も表示する
            int li = SelectedLineIndex();
            if (li >= 0)
            {
                Action<int> h = LineActivated;
                if (h != null) h(li);
            }
        }

        /// <summary>ダブルクリック: そのセリフの採用テイクを試聴する。</summary>
        private void dataGridViewLines_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_session == null || e.RowIndex < 0 || e.RowIndex >= _visible.Count) return;
            LineEntry line = _session.Lines.Lines[_visible[e.RowIndex]];
            Take t = _session.AdoptedTake(line.VoiceName);
            if (t == null) return;
            Action<Take> h = PlayTakeRequested;
            if (h != null) h(t);
        }

        /// <summary>中クリック: そのセリフの採用テイクの範囲を、波形上で編集する。</summary>
        private void dataGridViewLines_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Middle) return;
            if (_session == null || e.RowIndex < 0 || e.RowIndex >= _visible.Count) return;
            LineEntry line = _session.Lines.Lines[_visible[e.RowIndex]];
            Take t = _session.AdoptedTake(line.VoiceName);
            if (t == null) return;
            Action<Take> h = EditTakeRequested;
            if (h != null) h(t);
        }

        /// <summary>Delキー: 選択中のセリフの、すべてのテイクを削除する(確認あり)。</summary>
        private void dataGridViewLines_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            DeleteTakesOfSelectedLines();
        }

        private void buttonDeleteSelected_Click(object sender, EventArgs e)
        {
            DeleteTakesOfSelectedLines();
        }

        private void DeleteTakesOfSelectedLines()
        {
            if (_session == null) return;
            HashSet<string> set = new HashSet<string>();
            int lineCount = 0;
            int takeCount = 0;
            foreach (string v in GetSelectedVoices())
            {
                int n = _session.TakesFor(v).Count;
                if (n == 0) continue;
                set.Add(v);
                lineCount++;
                takeCount += n;
            }
            if (set.Count == 0)
            {
                MessageBox.Show(this, "選択したセリフには、削除するテイクがありません。", "テイクの一括削除",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult r = MessageBox.Show(this,
                lineCount + " セリフ、合計 " + takeCount + " テイクの範囲を削除します。\n" +
                "(音声ファイル自体は変更されません。Ctrl+Z で元に戻せます)\n\nよろしいですか?",
                "テイクの一括削除", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (r != DialogResult.OK) return;
            _session.DeleteTakesOfVoices(set);
        }

        /// <summary>この画面にフォーカスがあるときも、Ctrl+Z / Ctrl+Y で、元に戻す・やり直しができるようにする。</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_session != null && !(ActiveControl is TextBox))
            {
                if (keyData == (Keys.Control | Keys.Z))
                {
                    _session.Undo();
                    return true;
                }
                if (keyData == (Keys.Control | Keys.Y))
                {
                    _session.Redo();
                    return true;
                }
            }

            if (dataGridViewLines.ContainsFocus || dataGridViewTakes.ContainsFocus)
            {
                DataGridView grid = dataGridViewLines.ContainsFocus ? dataGridViewLines : dataGridViewTakes;
                if (GridNavigation.HandleHomeEnd(grid, keyData)) return true;
                if (keyData == Keys.Space || keyData == Keys.Escape)
                {
                    Func<Keys, bool> h = MainKeyHandler;
                    if (h != null && h(keyData)) return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            RebuildView();
        }

        private void checkBoxUnassigned_CheckedChanged(object sender, EventArgs e)
        {
            RebuildView();
        }

        private void checkBoxPending_CheckedChanged(object sender, EventArgs e)
        {
            RebuildView();
        }

        /// <summary>一覧で選択中のセリフのボイス名(一覧の順)。Ctrl/Shiftクリックで複数選択できる。</summary>
        public List<string> GetSelectedVoices()
        {
            List<string> result = new List<string>();
            if (_session == null) return result;

            List<int> indexes = new List<int>();
            foreach (DataGridViewRow row in dataGridViewLines.SelectedRows)
            {
                if (row.Index >= 0 && row.Index < _visible.Count) indexes.Add(_visible[row.Index]);
            }
            indexes.Sort();
            foreach (int i in indexes) result.Add(_session.Lines.Lines[i].VoiceName);
            return result;
        }

        private void buttonExportSelected_Click(object sender, EventArgs e)
        {
            Action<List<string>> h = ExportSelectedRequested;
            if (h != null) h(GetSelectedVoices());
        }

        private void buttonExportChanged_Click(object sender, EventArgs e)
        {
            Action h = ExportChangedRequested;
            if (h != null) h();
        }

        // ------------------------------------------------------------ テイクのボタン

        private void buttonGoTo_Click(object sender, EventArgs e)
        {
            Take t = SelectedTake();
            Action<Take> h = GoToTakeRequested;
            if (t != null && h != null) h(t);
        }

        private void dataGridViewTakes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            buttonPlay_Click(sender, EventArgs.Empty);
        }

        private void dataGridViewTakes_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Middle || e.RowIndex < 0 || e.RowIndex >= dataGridViewTakes.Rows.Count) return;
            Take t = dataGridViewTakes.Rows[e.RowIndex].Tag as Take;
            Action<Take> h = EditTakeRequested;
            if (t != null && h != null) h(t);
        }

        private void dataGridViewTakes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            buttonDelete_Click(sender, EventArgs.Empty);
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            Take t = SelectedTake();
            Action<Take> h = PlayTakeRequested;
            if (t != null && h != null) h(t);
        }

        private void buttonAdopt_Click(object sender, EventArgs e)
        {
            Take t = SelectedTake();
            if (t == null || _session == null) return;
            _session.SetAdopted(t.Voice, t.Id);
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            Take t = SelectedTake();
            Action<Take> h = EditTakeRequested;
            if (t != null && h != null) h(t);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Take t = SelectedTake();
            if (t == null || _session == null) return;
            DialogResult r = MessageBox.Show(this,
                "このテイクの範囲を削除します(音声ファイル自体は変更されません)。\n\n" + t.Voice,
                "テイクの削除", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (r != DialogResult.OK) return;
            _session.DeleteTake(t.Id);
        }

        // ------------------------------------------------------------ ウィンドウ

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // 閉じずに隠す(状態を保つため)
                e.Cancel = true;
                Hide();
                return;
            }
            base.OnFormClosing(e);
        }
    }
}
