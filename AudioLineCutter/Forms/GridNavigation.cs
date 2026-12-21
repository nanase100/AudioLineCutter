using System.Windows.Forms;

namespace AudioLineCutter.Forms
{
    /// <summary>一覧(DataGridView)のキー操作の共通処理。</summary>
    internal static class GridNavigation
    {
        /// <summary>
        /// Home / End を、行の先頭・末尾の列ではなく、一覧の最初・最後の行への移動にする(いまの列は保つ)。
        /// 処理したときは true を返す。
        /// </summary>
        public static bool HandleHomeEnd(DataGridView grid, Keys keyData)
        {
            if (keyData != Keys.Home && keyData != Keys.End) return false;
            if (grid == null) return false;
            if (grid.RowCount == 0) return true;

            int row = keyData == Keys.Home ? 0 : grid.RowCount - 1;

            int col = -1;
            if (grid.CurrentCell != null && grid.Columns[grid.CurrentCell.ColumnIndex].Visible)
            {
                col = grid.CurrentCell.ColumnIndex;
            }
            if (col < 0)
            {
                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    if (grid.Columns[i].Visible)
                    {
                        col = i;
                        break;
                    }
                }
            }
            if (col < 0) return true;

            if (grid.CurrentCell != null && grid.CurrentCell.RowIndex == row && grid.SelectedRows.Count == 1) return true;

            grid.ClearSelection();
            grid.CurrentCell = grid.Rows[row].Cells[col];
            grid.Rows[row].Selected = true;
            return true;
        }
    }
}
