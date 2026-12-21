using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>
    /// セリフ一覧との照合の結果を、確認・修正して、テイクとして登録するための画面。
    /// 区切り候補(無音検出)1つが1行。行を選ぶと、波形がその範囲へ移動する。
    /// </summary>
    public partial class MatchReviewForm : Form
    {
        private ProjectSession _session;
        private MatchResult _result;
        private MatchParams _params;
        private int _sampleRate = 44100;
        private readonly List<MatchItem> _view = new List<MatchItem>();
        private bool _suppress;
        private MatchItem _lastSelected;

        /// <summary>行の選択が変わった(波形を、その範囲へ移動したい)。</summary>
        public event Action<MatchItem> ItemSelected;
        /// <summary>試聴が求められた。</summary>
        public event Action<MatchItem> PlayRequested;
        /// <summary>「この設定で再照合」が押された。引数: 既存を無視 / 前のテイクも登録の対象。</summary>
        public event Action<bool, bool> RerunRequested;
        /// <summary>「チェックしたものをテイクに登録」が押された。</summary>
        public event Action<List<MatchItem>> ApplyRequested;

        /// <summary>
        /// メインウインドウと共通のキー(Space=試聴/停止、Esc=停止)を、メインウインドウに渡す。
        /// 処理したときは true を返す。
        /// </summary>
        public Func<Keys, bool> MainKeyHandler;

        public MatchReviewForm()
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "MatchReviewForm");
        }

        /// <summary>照合の結果を表示する。</summary>
        public void SetResult(MatchResult result, ProjectSession session, MatchParams p, int sampleRate)
        {
            _result = result;
            _session = session;
            _params = p;
            _sampleRate = sampleRate > 0 ? sampleRate : 44100;
            _lastSelected = null;
            checkBoxIgnoreExisting.Checked = p.IgnoreExisting;
            checkBoxRegisterEarlier.Checked = p.RegisterEarlier;
            RebuildView();
        }

        /// <summary>登録を終えた行を、「登録済み」に切り替える。</summary>
        public void MarkApplied(List<MatchItem> applied)
        {
            if (_result == null || _session == null) return;
            foreach (MatchItem it in applied)
            {
                if (it.LineIndex >= 0 && it.LineIndex < _session.Lines.Lines.Count)
                    it.ExistingVoice = _session.Lines.Lines[it.LineIndex].VoiceName;
                it.Role = MatchRole.Existing;
                it.Apply = false;
                it.Note = "";
            }
            RebuildView();
        }

        // ------------------------------------------------------------ 表示

        private void RebuildView()
        {
            RebuildView(null);
        }

        /// <summary>一覧を作り直す。スクロールの位置は保ち、select(なければ、いま選んでいる行)を、選択し直す。</summary>
        private void RebuildView(MatchItem select)
        {
            MatchItem keep = select ?? CurrentItem();
            int firstRow = 0;
            if (dataGridViewItems.RowCount > 0)
            {
                try
                {
                    firstRow = Math.Max(0, dataGridViewItems.FirstDisplayedScrollingRowIndex);
                }
                catch (InvalidOperationException)
                {
                    firstRow = 0;
                }
            }
            _view.Clear();
            if (_result != null)
            {
                foreach (MatchItem it in _result.Items)
                {
                    if (checkBoxHideNone.Checked && it.Role == MatchRole.None) continue;
                    if (checkBoxHideExisting.Checked && it.Role == MatchRole.Existing) continue;
                    if (it.IsAssigned && it.Score * 100.0 < (double)numericMinScore.Value) continue;
                    _view.Add(it);
                }
            }

            _suppress = true;
            try
            {
                dataGridViewItems.RowCount = 0;
                dataGridViewItems.RowCount = _view.Count;
                if (_view.Count > 0)
                {
                    try
                    {
                        dataGridViewItems.FirstDisplayedScrollingRowIndex = Math.Min(firstRow, _view.Count - 1);
                    }
                    catch (InvalidOperationException)
                    {
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                    }
                }
                int v = keep != null ? _view.IndexOf(keep) : -1;
                if (v >= 0)
                {
                    dataGridViewItems.ClearSelection();
                    dataGridViewItems.CurrentCell = dataGridViewItems.Rows[v].Cells[1];
                    dataGridViewItems.Rows[v].Selected = true;
                    int shown = Math.Max(1, dataGridViewItems.DisplayedRowCount(false));
                    int top = dataGridViewItems.FirstDisplayedScrollingRowIndex;
                    if (v < top || v >= top + shown)
                    {
                        try
                        {
                            dataGridViewItems.FirstDisplayedScrollingRowIndex = Math.Max(0, v - 2);
                        }
                        catch (InvalidOperationException)
                        {
                        }
                        catch (ArgumentOutOfRangeException)
                        {
                        }
                    }
                }
            }
            finally
            {
                _suppress = false;
            }
            dataGridViewItems.Invalidate();
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            if (_result == null)
            {
                labelSummary.Text = "";
                return;
            }

            int main = 0;
            int earlier = 0;
            int fragment = 0;
            int none = 0;
            int existing = 0;
            int checkedCount = 0;
            int compareTotal = 0;
            int compareOk = 0;
            int mergedCount = 0;
            foreach (MatchItem it in _result.Items)
            {
                if (it.Parts != null) mergedCount++;
                switch (it.Role)
                {
                    case MatchRole.Main: main++; break;
                    case MatchRole.Earlier: earlier++; break;
                    case MatchRole.Fragment: fragment++; break;
                    case MatchRole.Existing: existing++; break;
                    default: none++; break;
                }
                if (it.CompareVoice != null)
                {
                    compareTotal++;
                    if (it.IsAssigned && VoiceOf(it) == it.CompareVoice) compareOk++;
                }
            }

            foreach (MatchItem it in _view)
            {
                if (it.Apply && it.IsAssigned) checkedCount++;
            }

            string s = "区切り候補 " + _result.CandidateCount + " 件(書き起こし " + _result.SegmentCount + " 区間)  /  セリフ " + main +
                       "  前のテイク " + earlier + "  断片? " + fragment + "  該当なし " + none + "  登録済み " + existing +
                       "  結合した行 " + mergedCount + "  /  表示中でチェック中 " + checkedCount + " 件";
            if (compareTotal > 0)
            {
                s += "\n【検証】既存のテイク " + compareTotal + " 件のうち、同じセリフに割り当てられたもの: " + compareOk + " 件 (" +
                     (100.0 * compareOk / compareTotal).ToString("0.0", CultureInfo.InvariantCulture) + "%)";
            }
            labelSummary.Text = s;
        }

        private string VoiceOf(MatchItem it)
        {
            if (_session != null && it.LineIndex >= 0 && it.LineIndex < _session.Lines.Lines.Count)
                return _session.Lines.Lines[it.LineIndex].VoiceName;
            return it.ExistingVoice ?? "";
        }

        private static string RoleText(MatchRole r)
        {
            switch (r)
            {
                case MatchRole.Main: return "セリフ";
                case MatchRole.Earlier: return "前のテイク";
                case MatchRole.Fragment: return "断片?";
                case MatchRole.Existing: return "登録済み";
                default: return "該当なし";
            }
        }

        private MatchItem CurrentItem()
        {
            if (dataGridViewItems.CurrentRow == null) return null;
            int v = dataGridViewItems.CurrentRow.Index;
            if (v < 0 || v >= _view.Count) return null;
            return _view[v];
        }

        private List<MatchItem> SelectedItems()
        {
            List<MatchItem> list = new List<MatchItem>();
            foreach (DataGridViewRow row in dataGridViewItems.SelectedRows)
            {
                if (row.Index >= 0 && row.Index < _view.Count) list.Add(_view[row.Index]);
            }
            if (list.Count == 0)
            {
                MatchItem cur = CurrentItem();
                if (cur != null) list.Add(cur);
            }
            return list;
        }

        // ------------------------------------------------------------ グリッド(仮想モード)

        private void dataGridViewItems_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _view.Count) return;
            MatchItem it = _view[e.RowIndex];
            switch (e.ColumnIndex)
            {
                case 0:
                    e.Value = it.Apply && it.IsAssigned;
                    break;
                case 1:
                    e.Value = TimeFormat.Time(it.Start, _sampleRate);
                    break;
                case 2:
                    e.Value = ((double)(it.End - it.Start) / _sampleRate).ToString("0.00", CultureInfo.InvariantCulture);
                    break;
                case 3:
                    e.Value = RoleText(it.Role);
                    break;
                case 4:
                    e.Value = VoiceOf(it);
                    break;
                case 5:
                    e.Value = it.IsAssigned ? ((int)Math.Round(it.Score * 100.0)).ToString(CultureInfo.InvariantCulture) + "%" : "";
                    break;
                case 6:
                    e.Value = LineTextOf(it);
                    break;
                case 7:
                    e.Value = it.Transcript;
                    break;
                case 8:
                    e.Value = NoteOf(it);
                    break;
            }
        }

        private string LineTextOf(MatchItem it)
        {
            if (_session != null && it.LineIndex >= 0 && it.LineIndex < _session.Lines.Lines.Count)
            {
                string t = _session.Lines.Lines[it.LineIndex].Text;
                return t == null ? "" : t.Replace("\t", " ");
            }
            return "";
        }

        private string NoteOf(MatchItem it)
        {
            string note = it.Note ?? "";
            if (it.CompareVoice != null)
            {
                string cmp;
                if (it.IsAssigned)
                    cmp = VoiceOf(it) == it.CompareVoice ? "既存と一致" : "既存と不一致(既存: " + it.CompareVoice + ")";
                else
                    cmp = "未割り当て(既存: " + it.CompareVoice + ")";
                note = note.Length > 0 ? note + " / " + cmp : cmp;
            }
            return note;
        }

        private void dataGridViewItems_CellValuePushed(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _view.Count) return;
            if (e.ColumnIndex != 0) return;
            MatchItem it = _view[e.RowIndex];
            if (!it.IsAssigned)
            {
                // 割り当てのない行は、登録できない
                dataGridViewItems.InvalidateRow(e.RowIndex);
                return;
            }
            bool v = e.Value is bool && (bool)e.Value;
            it.Apply = v;
            UpdateSummary();
        }

        private void dataGridViewItems_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridViewItems.IsCurrentCellDirty) dataGridViewItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dataGridViewItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _view.Count) return;
            MatchItem it = _view[e.RowIndex];
            Color back = Color.White;
            Color fore = Color.Black;
            switch (it.Role)
            {
                case MatchRole.Main:
                    if (it.Score >= 0.70) back = Color.FromArgb(220, 245, 220);
                    else if (it.Score >= 0.50) back = Color.FromArgb(255, 250, 205);
                    else back = Color.FromArgb(255, 228, 196);
                    break;
                case MatchRole.Earlier:
                    back = Color.FromArgb(222, 234, 250);
                    break;
                case MatchRole.Fragment:
                    back = Color.FromArgb(240, 222, 232);
                    break;
                case MatchRole.Existing:
                    back = Color.FromArgb(235, 235, 235);
                    fore = Color.FromArgb(90, 90, 90);
                    break;
                default:
                    fore = Color.FromArgb(130, 130, 130);
                    break;
            }
            e.CellStyle.BackColor = back;
            e.CellStyle.ForeColor = fore;
            e.CellStyle.SelectionBackColor = Color.FromArgb(60, 110, 190);
            e.CellStyle.SelectionForeColor = Color.White;
        }

        private void dataGridViewItems_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppress) return;
            MatchItem cur = CurrentItem();
            if (cur == null || ReferenceEquals(cur, _lastSelected)) return;
            _lastSelected = cur;
            Action<MatchItem> h = ItemSelected;
            if (h != null) h(cur);
        }

        private void dataGridViewItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _view.Count) return;
            if (e.ColumnIndex == 0) return;
            RaisePlay(_view[e.RowIndex]);
        }

        private void RaisePlay(MatchItem it)
        {
            if (it == null) return;
            Action<MatchItem> h = PlayRequested;
            if (h != null) h(it);
        }

        // ------------------------------------------------------------ 操作

        private void filter_CheckedChanged(object sender, EventArgs e)
        {
            RebuildView();
        }

        /// <summary>
        /// キー操作。メインウインドウと、できるだけ同じ意味にそろえている。
        /// Space=試聴/停止(メインと同じ)、Esc=停止、N / P=次 / 前の行(メインの、次 / 前の候補に相当)、C=登録のチェックの切り替え。
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (dataGridViewItems.ContainsFocus)
            {
                if (GridNavigation.HandleHomeEnd(dataGridViewItems, keyData)) return true;
                switch (keyData)
                {
                    case Keys.Space:
                    case Keys.Escape:
                        {
                            Func<Keys, bool> h = MainKeyHandler;
                            if (h != null && h(keyData)) return true;
                            break;
                        }
                    case Keys.N:
                        MoveRow(1);
                        return true;
                    case Keys.P:
                        MoveRow(-1);
                        return true;
                    case Keys.C:
                        ToggleCheckSelected();
                        return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MoveRow(int delta)
        {
            if (_view.Count == 0) return;
            int cur = dataGridViewItems.CurrentRow != null ? dataGridViewItems.CurrentRow.Index : -1;
            int next = Math.Max(0, Math.Min(_view.Count - 1, cur + delta));
            if (next == cur) return;
            dataGridViewItems.ClearSelection();
            dataGridViewItems.CurrentCell = dataGridViewItems.Rows[next].Cells[1];
            dataGridViewItems.Rows[next].Selected = true;
        }

        private void ToggleCheckSelected()
        {
            List<MatchItem> targets = SelectedItems();
            bool anyUnchecked = false;
            foreach (MatchItem it in targets)
            {
                if (it.IsAssigned && !it.Apply) anyUnchecked = true;
            }
            foreach (MatchItem it in targets)
            {
                if (it.IsAssigned) it.Apply = anyUnchecked;
            }
            dataGridViewItems.Invalidate();
            UpdateSummary();
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            RaisePlay(CurrentItem());
        }

        private void buttonRerun_Click(object sender, EventArgs e)
        {
            Action<bool, bool> h = RerunRequested;
            if (h != null) h(checkBoxIgnoreExisting.Checked, checkBoxRegisterEarlier.Checked);
        }

        private void buttonChangeLine_Click(object sender, EventArgs e)
        {
            if (_session == null || _result == null) return;
            List<MatchItem> targets = SelectedItems();
            if (targets.Count == 0) return;

            List<MatchItem> editable = new List<MatchItem>();
            foreach (MatchItem it in targets)
            {
                if (it.Role != MatchRole.Existing) editable.Add(it);
            }
            if (editable.Count == 0)
            {
                MessageBox.Show(this, "登録済みの範囲は、ここでは変更できません。セリフ一覧、または、波形上の操作で変更してください。",
                    "セリフを変更", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int initial = editable[0].LineIndex;
            string hint = editable.Count == 1 ? "この範囲に割り当てるセリフを選んでください。" :
                "選択した " + editable.Count + " 件の範囲に、同じセリフを割り当てます(リテイクとして扱います)。";
            using (LinePickerForm f = new LinePickerForm(_session.Lines.Lines, initial, hint))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                int line = f.SelectedLine;
                if (line < 0) return;

                HashSet<int> affected = new HashSet<int>();
                foreach (MatchItem it in editable)
                {
                    if (it.LineIndex >= 0) affected.Add(it.LineIndex);
                    it.LineIndex = line;
                    it.Score = Math.Max(it.Score, 0.75);
                    it.Role = MatchRole.Earlier;
                    it.Apply = true;
                    it.Note = "手動で割り当て";
                }
                affected.Add(line);
                foreach (int li in affected) LineMatcher.ReclassifyLine(_session, _result, _params, li);
            }
            RebuildView();
        }

        private void buttonClearLine_Click(object sender, EventArgs e)
        {
            if (_session == null || _result == null) return;
            List<MatchItem> targets = SelectedItems();
            HashSet<int> affected = new HashSet<int>();
            foreach (MatchItem it in targets)
            {
                if (it.Role == MatchRole.Existing) continue;
                if (it.LineIndex >= 0) affected.Add(it.LineIndex);
                it.LineIndex = -1;
                it.Role = MatchRole.None;
                it.Apply = false;
                it.Score = 0.0;
                it.Note = "";
            }
            foreach (int li in affected) LineMatcher.ReclassifyLine(_session, _result, _params, li);
            RebuildView();
        }

        /// <summary>連続する行を、1行に結合する(1つのセリフが、無音で、複数の区切り候補に分かれているとき)。</summary>
        private void buttonMerge_Click(object sender, EventArgs e)
        {
            if (_session == null || _result == null) return;
            List<MatchItem> targets = SelectedItems();
            if (targets.Count < 2)
            {
                MessageBox.Show(this, "結合する行を、2つ以上、選択してください(連続した行を、Shift+クリックなどで選びます)。",
                    "選択行を結合", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<int> idx = new List<int>();
            foreach (MatchItem it in targets)
            {
                int k = _result.Items.IndexOf(it);
                if (k >= 0) idx.Add(k);
            }
            idx.Sort();
            for (int q = 1; q < idx.Count; q++)
            {
                if (idx[q] != idx[q - 1] + 1)
                {
                    MessageBox.Show(this, "連続していない行は、結合できません。間に、絞り込みで隠れている行がないかも、確認してください。",
                        "選択行を結合", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            List<MatchItem> group = new List<MatchItem>();
            for (int q = 0; q < idx.Count; q++)
            {
                MatchItem it = _result.Items[idx[q]];
                if (it.Role == MatchRole.Existing)
                {
                    MessageBox.Show(this, "登録済みの範囲は、結合できません。", "選択行を結合", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                group.Add(it);
            }

            HashSet<int> affected = new HashSet<int>();
            foreach (MatchItem it in group)
            {
                if (it.LineIndex >= 0) affected.Add(it.LineIndex);
            }
            MatchItem merged = LineMatcher.MergeItems(group, _result, _params);
            _result.Items.RemoveRange(idx[0], idx.Count);
            _result.Items.Insert(idx[0], merged);
            if (merged.LineIndex >= 0) affected.Add(merged.LineIndex);
            foreach (int li in affected) LineMatcher.ReclassifyLine(_session, _result, _params, li);
            RebuildView(merged);

            // 結合した範囲を、波形にも反映する
            _lastSelected = merged;
            Action<MatchItem> handler = ItemSelected;
            if (handler != null) handler(merged);
        }

        /// <summary>結合した行を、元の区切り候補の行に戻す。</summary>
        private void buttonUnmerge_Click(object sender, EventArgs e)
        {
            if (_session == null || _result == null) return;
            List<MatchItem> targets = SelectedItems();
            HashSet<int> affected = new HashSet<int>();
            bool any = false;
            MatchItem firstPart = null;
            foreach (MatchItem it in targets)
            {
                if (it.Parts == null) continue;
                int k = _result.Items.IndexOf(it);
                if (k < 0) continue;
                if (it.LineIndex >= 0) affected.Add(it.LineIndex);
                List<MatchItem> parts = LineMatcher.UnmergeItem(it);
                _result.Items.RemoveAt(k);
                _result.Items.InsertRange(k, parts);
                if (firstPart == null && parts.Count > 0) firstPart = parts[0];
                any = true;
            }
            if (!any)
            {
                MessageBox.Show(this, "結合した行(備考に「候補 N 件を結合」と出ている行)を選択してください。",
                    "結合を解除", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            foreach (int li in affected) LineMatcher.ReclassifyLine(_session, _result, _params, li);
            RebuildView(firstPart);
        }

        private void buttonCheckAll_Click(object sender, EventArgs e)
        {
            if (_result == null) return;
            foreach (MatchItem it in _view)
            {
                if (it.IsAssigned) it.Apply = true;
            }
            dataGridViewItems.Invalidate();
            UpdateSummary();
        }

        private void buttonUncheckAll_Click(object sender, EventArgs e)
        {
            if (_result == null) return;
            foreach (MatchItem it in _view) it.Apply = false;
            dataGridViewItems.Invalidate();
            UpdateSummary();
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (_result == null) return;
            // 表示中の行だけが、登録の対象(絞り込みで隠れている行は、登録しない)
            List<MatchItem> list = new List<MatchItem>();
            foreach (MatchItem it in _view)
            {
                if (it.Apply && it.IsAssigned) list.Add(it);
            }
            if (list.Count == 0)
            {
                MessageBox.Show(this, "登録の対象(チェック)になっている行が、表示中にありません。", "テイクに登録",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Action<List<MatchItem>> h = ApplyRequested;
            if (h != null) h(list);
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Hide();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            base.OnFormClosing(e);
        }
    }
}
