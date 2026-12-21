using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>確定したテイクの検品の結果(取り違えや抜けの疑いがあるもの)を、一覧で表示する。</summary>
    public partial class InspectionForm : Form
    {
        private List<InspectionItem> _items = new List<InspectionItem>();
        private string[] _fileNames = new string[0];
        private int _rate = 44100;
        private bool _suppress;

        /// <summary>行の選択が変わった(波形を、そのテイクへ移動したい)。</summary>
        public event Action<InspectionItem> ItemSelected;
        /// <summary>[再検品]が押された。</summary>
        public event Action RecheckRequested;

        /// <summary>メインウインドウと共通のキー(Space=試聴/停止、Esc=停止)を、メインウインドウに渡す。処理したときは true を返す。</summary>
        public Func<Keys, bool> MainKeyHandler;

        public InspectionForm()
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "InspectionForm");
        }

        public void SetItems(List<InspectionItem> items, string[] fileNames, int sampleRate, string note)
        {
            _items = items ?? new List<InspectionItem>();
            _fileNames = fileNames ?? new string[0];
            _rate = sampleRate > 0 ? sampleRate : 44100;

            _suppress = true;
            try
            {
                dataGridViewItems.Rows.Clear();
                foreach (InspectionItem it in _items)
                {
                    string pos = "";
                    if (it.TakeId != Guid.Empty)
                    {
                        string name = it.FileIndex >= 0 && it.FileIndex < _fileNames.Length ? _fileNames[it.FileIndex] : "";
                        pos = name + " " + TimeFormat.Time(it.Start, _rate);
                    }
                    int idx = dataGridViewItems.Rows.Add(it.KindText, it.LineIndex + 1, it.Voice, pos.Trim(), it.Detail, it.LineText, it.Transcript);
                    dataGridViewItems.Rows[idx].Tag = it;
                    dataGridViewItems.Rows[idx].DefaultCellStyle.BackColor = ColorOf(it.Kind);
                }
                if (dataGridViewItems.Rows.Count > 0) dataGridViewItems.ClearSelection();
            }
            finally
            {
                _suppress = false;
            }

            int[] counts = new int[5];
            foreach (InspectionItem it in _items)
            {
                int k = (int)it.Kind;
                if (k >= 0 && k < counts.Length) counts[k]++;
            }
            string s = "確認したほうがよい点: " + _items.Count + " 件  /  テイクなし " + counts[(int)InspectionKind.NoTake] +
                       "  文字の不一致? " + counts[(int)InspectionKind.TextMismatch] +
                       "  短すぎ? " + counts[(int)InspectionKind.TooShort] +
                       "  長すぎ? " + counts[(int)InspectionKind.TooLong] +
                       "  順序の逆転? " + counts[(int)InspectionKind.OrderInversion];
            if (_items.Count == 0) s += "\n問題は見つかりませんでした。";
            else s += "\n行を選ぶと、そのテイクの位置へ移動します(Space で試聴)。あくまで疑いのある箇所の一覧で、問題がないものも含まれます。";
            if (!string.IsNullOrEmpty(note)) s += "\n※ " + note;
            labelSummary.Text = s;
        }

        private static Color ColorOf(InspectionKind kind)
        {
            switch (kind)
            {
                case InspectionKind.NoTake: return Color.FromArgb(255, 228, 196);
                case InspectionKind.TextMismatch: return Color.FromArgb(255, 250, 205);
                case InspectionKind.TooShort: return Color.FromArgb(222, 234, 250);
                case InspectionKind.TooLong: return Color.FromArgb(222, 234, 250);
                default: return Color.FromArgb(240, 222, 232);
            }
        }

        private InspectionItem Current()
        {
            if (dataGridViewItems.CurrentRow == null) return null;
            return dataGridViewItems.CurrentRow.Tag as InspectionItem;
        }

        private void dataGridViewItems_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppress) return;
            InspectionItem it = Current();
            if (it == null) return;
            Action<InspectionItem> h = ItemSelected;
            if (h != null) h(it);
        }

        private void buttonRecheck_Click(object sender, EventArgs e)
        {
            Action h = RecheckRequested;
            if (h != null) h();
        }

        private static string Cell(string s)
        {
            return (s ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show(this, "書き出す内容がありません。", "検品", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "検品の結果を書き出し";
                sfd.Filter = "タブ区切りテキスト (*.txt)|*.txt|すべてのファイル (*.*)|*.*";
                sfd.FileName = "検品の結果.txt";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                sb.Append("種別\tセリフ\tボイス名\tファイル\t位置\t内容\tセリフ(一覧の内容)\t書き起こし(テイクの範囲)\t一致度\r\n");
                foreach (InspectionItem it in _items)
                {
                    string name = it.FileIndex >= 0 && it.FileIndex < _fileNames.Length ? _fileNames[it.FileIndex] : "";
                    string pos = it.TakeId != Guid.Empty ? TimeFormat.Time(it.Start, _rate) : "";
                    string score = it.Score >= 0.0 ? ((int)Math.Round(it.Score * 100.0)) + "%" : "";
                    sb.Append(Cell(it.KindText)).Append('\t').Append(it.LineIndex + 1).Append('\t').Append(Cell(it.Voice)).Append('\t')
                      .Append(Cell(name)).Append('\t').Append(Cell(pos)).Append('\t').Append(Cell(it.Detail)).Append('\t')
                      .Append(Cell(it.LineText)).Append('\t').Append(Cell(it.Transcript)).Append('\t').Append(score).Append("\r\n");
                }
                try
                {
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "書き出しに失敗しました。\n\n" + ex.Message, "検品", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Hide();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (dataGridViewItems.ContainsFocus)
            {
                if (GridNavigation.HandleHomeEnd(dataGridViewItems, keyData)) return true;
                if (keyData == Keys.Space || keyData == Keys.Escape)
                {
                    Func<Keys, bool> h = MainKeyHandler;
                    if (h != null && h(keyData)) return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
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
