using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Controls
{
    /// <summary>音声全体の縮小波形と、現在の表示位置・切り出し済み範囲を表示し、クリック/ドラッグで移動できる。</summary>
    public sealed class OverviewControl : Control
    {
        private AudioDoc _doc;
        private long _viewStart;
        private long _viewFrames = 1;
        private List<TakeMark> _marks = new List<TakeMark>();
        private DisplaySettings _display = new DisplaySettings();

        private float[] _mins = new float[0];
        private float[] _maxs = new float[0];
        private int _cacheW = -1;
        private PeakData _cachePeaks;
        private bool _dragging;

        /// <summary>移動先として、表示の中心にしたいフレームを通知する。</summary>
        public event EventHandler<long> NavigateRequested;

        public OverviewControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(18, 20, 24);
        }

        public void SetDocument(AudioDoc doc)
        {
            _doc = doc;
            _cachePeaks = null;
            _cacheW = -1;
            _marks = new List<TakeMark>();
            Invalidate();
        }

        public void SetView(long start, long frames)
        {
            _viewStart = start;
            _viewFrames = Math.Max(1L, frames);
            Invalidate();
        }

        public void ApplyDisplay(DisplaySettings display)
        {
            _display = display ?? new DisplaySettings();
            // 全体表示バーの背景は、波形の背景を少し暗くした色にする
            BackColor = ColorUtil.FromRgb(ColorUtil.Darken(_display.BackgroundColor, 0.8), 255);
            Invalidate();
        }

        public void SetMarks(List<TakeMark> marks)
        {
            _marks = marks ?? new List<TakeMark>();
            Invalidate();
        }

        public void RefreshPeaks()
        {
            _cachePeaks = null;
            _cacheW = -1;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            if (_doc == null || _doc.Peaks == null) return;

            int w = Width;
            int h = Height;
            long total = _doc.Info.FrameCount;
            if (w <= 0 || total <= 0) return;

            if (_mins.Length < w)
            {
                _mins = new float[w];
                _maxs = new float[w];
                _cacheW = -1;
            }
            double fpp = Math.Max(1.0, (double)total / w);
            if (_cacheW != w || !ReferenceEquals(_cachePeaks, _doc.Peaks))
            {
                _doc.Peaks.GetRange(0, fpp, w, _mins, _maxs);
                _cacheW = w;
                _cachePeaks = _doc.Peaks;
            }

            float mid = (h - 8) / 2f;
            float half = mid - 2f;
            using (Pen pen = new Pen(ColorUtil.FromRgb(_display.WaveColor, 170)))
            {
                for (int x = 0; x < w; x++)
                {
                    float mn = _mins[x];
                    float mx = _maxs[x];
                    if (float.IsNaN(mn) || float.IsNaN(mx)) continue;
                    // 全体表示では小さい音が見えにくいので、少し持ち上げる
                    mx = Math.Max(-1f, Math.Min(1f, mx * 3f));
                    mn = Math.Max(-1f, Math.Min(1f, mn * 3f));
                    float y1 = mid - mx * half;
                    float y2 = mid - mn * half;
                    if (y2 - y1 < 1f) y2 = y1 + 1f;
                    g.DrawLine(pen, x + 0.5f, y1, x + 0.5f, y2);
                }
            }

            // 切り出し済みの範囲(下端の帯)
            using (SolidBrush adopted = new SolidBrush(ColorUtil.FromRgb(_display.AdoptedColor, 220)))
            using (SolidBrush other = new SolidBrush(ColorUtil.FromRgb(_display.OtherColor, 220)))
            {
                foreach (TakeMark m in _marks)
                {
                    if (m.IsAdopted ? !_display.ShowAdoptedTakes : !_display.ShowOtherTakes) continue;
                    float x0 = (float)((double)m.Start / total * w);
                    float x1 = (float)((double)m.End / total * w);
                    if (x1 - x0 < 1f) x1 = x0 + 1f;
                    g.FillRectangle(m.IsAdopted ? adopted : other, x0, h - 7, x1 - x0, 6);
                }
            }

            // 現在の表示範囲
            float vx0 = (float)((double)_viewStart / total * w);
            float vx1 = (float)((double)(_viewStart + _viewFrames) / total * w);
            if (vx1 - vx0 < 3f) vx1 = vx0 + 3f;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
                g.FillRectangle(b, vx0, 0, vx1 - vx0, h);
            using (Pen p = new Pen(Color.FromArgb(220, 255, 255, 255)))
                g.DrawRectangle(p, vx0, 0, vx1 - vx0, h - 1);
        }

        private void Navigate(int x)
        {
            if (_doc == null) return;
            long total = _doc.Info.FrameCount;
            if (total <= 0 || Width <= 0) return;
            double r = Math.Max(0.0, Math.Min(1.0, (double)x / Width));
            EventHandler<long> h = NavigateRequested;
            if (h != null) h(this, (long)(r * total));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            Navigate(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging) Navigate(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
        }
    }
}
