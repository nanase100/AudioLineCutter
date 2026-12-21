using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Controls
{
    /// <summary>
    /// 波形の下に、書き起こしの文字を、カラオケのように、おおまかな時間の位置に合わせて表示する。
    /// 表示位置は、波形と連動する(波形の表示位置・拡大率を、SetViewで受け取る)。
    /// </summary>
    public sealed class TranscriptLane : Control
    {
        private IList<TranscriptSegment> _segments = new List<TranscriptSegment>();
        private long _viewStart;
        private double _fpp = 100.0;
        private int _textRgb = 0xE6D78C;
        private float _charWidth;
        private readonly Font _font;
        private readonly StringFormat _format;

        /// <summary>書き起こしの区間が、ダブルクリックされた。</summary>
        public event EventHandler<TranscriptSegment> SegmentDoubleClicked;

        public TranscriptLane()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(20, 22, 26);
            _font = new Font("Yu Gothic UI", 9.5f);
            _format = new StringFormat(StringFormat.GenericTypographic);
            _format.FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _font.Dispose();
                _format.Dispose();
            }
            base.Dispose(disposing);
        }

        public void SetSegments(IList<TranscriptSegment> segments)
        {
            _segments = segments ?? new List<TranscriptSegment>();
            Invalidate();
        }

        public void SetView(long viewStart, double framesPerPixel)
        {
            _viewStart = viewStart;
            _fpp = framesPerPixel > 0 ? framesPerPixel : 1.0;
            Invalidate();
        }

        public void ApplyDisplay(DisplaySettings display)
        {
            DisplaySettings d = display ?? new DisplaySettings();
            _textRgb = d.TranscriptColor;
            BackColor = ColorUtil.FromRgb(ColorUtil.Darken(d.BackgroundColor, 0.9), 255);
            Invalidate();
        }

        /// <summary>End が frame 以上になる、最初の区間の番号。</summary>
        private int FirstIndexEndingAfter(long frame)
        {
            int lo = 0;
            int hi = _segments.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (_segments[mid].End < frame) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int w = Width;
            bool light = ColorUtil.IsLight(ColorUtil.ToRgb(BackColor));

            if (_segments.Count == 0)
            {
                using (SolidBrush dim = new SolidBrush(light ? Color.FromArgb(150, 0, 0, 0) : Color.FromArgb(110, 255, 255, 255)))
                    g.DrawString("(書き起こしはまだありません。[文字起こし]メニューから実行できます)", _font, dim, 8f, 12f);
                return;
            }

            if (_charWidth <= 0f)
            {
                _charWidth = g.MeasureString("あ", _font, 1000, _format).Width;
                if (_charWidth < 4f) _charWidth = 12f;
            }

            long viewEnd = _viewStart + (long)(w * _fpp);
            int first = FirstIndexEndingAfter(_viewStart);

            using (SolidBrush text = new SolidBrush(ColorUtil.FromRgb(_textRgb, 255)))
            using (Pen tick = new Pen(Color.FromArgb(70, light ? 0 : 255, light ? 0 : 255, light ? 0 : 255)))
            {
                for (int i = first; i < _segments.Count; i++)
                {
                    TranscriptSegment seg = _segments[i];
                    if (seg.Start > viewEnd) break;

                    float x0 = (float)((seg.Start - _viewStart) / _fpp);
                    float x1 = (float)((seg.End - _viewStart) / _fpp);
                    g.DrawLine(tick, x0, 0f, x0, Height);

                    string t = seg.Text ?? "";
                    int n = t.Length;
                    if (n == 0) continue;
                    float segW = x1 - x0;
                    float y = 3f + (i % 2) * 21f; // 隣り合う区間の文字が重ならないよう、2段に振り分ける

                    if (segW / n >= _charWidth * 0.9f)
                    {
                        // 区間の幅が十分ある: 1文字ずつ、時間の位置に合わせて並べる(カラオケ風)
                        for (int k = 0; k < n; k++)
                        {
                            float cx = x0 + (k + 0.5f) * segW / n - _charWidth / 2f;
                            if (cx < -_charWidth || cx > w) continue;
                            g.DrawString(t[k].ToString(), _font, text, cx, y, _format);
                        }
                    }
                    else if (x0 < w && x0 + segW * 4 > 0)
                    {
                        // 幅が足りない: 文字列を、区間の頭から続けて書く
                        g.DrawString(t, _font, text, x0 + 2f, y, _format);
                    }
                }
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button != MouseButtons.Left) return;
            long f = _viewStart + (long)(e.X * _fpp);
            TranscriptSegment hit = null;
            for (int i = FirstIndexEndingAfter(f); i < _segments.Count; i++)
            {
                TranscriptSegment seg = _segments[i];
                if (seg.Start > f) break;
                if (f >= seg.Start && f < seg.End) { hit = seg; break; }
            }
            if (hit != null)
            {
                EventHandler<TranscriptSegment> h = SegmentDoubleClicked;
                if (h != null) h(this, hit);
            }
        }
    }
}
