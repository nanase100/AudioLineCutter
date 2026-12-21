using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Controls
{
    /// <summary>波形上に表示する、切り出し済みテイクの範囲。</summary>
    public sealed class TakeMark
    {
        public Guid Id;
        public long Start;
        public long End;
        public string Label;
        public bool IsAdopted;
    }

    /// <summary>ドラッグ操作の種類(ドラッグが終わったときに通知する)。</summary>
    public enum DragKind
    {
        /// <summary>新しい範囲を作った。</summary>
        NewSelection,
        /// <summary>既存の選択範囲の「開始」を動かした。</summary>
        StartEdge,
        /// <summary>既存の選択範囲の「終了」を動かした。</summary>
        EndEdge
    }

    /// <summary>
    /// 数時間の音声にも対応した波形表示。拡大縮小・スクロール・範囲選択・テイク範囲の表示を行う。
    /// </summary>
    public sealed class WaveformControl : Control
    {
        private const int RulerHeight = 24;

        private AudioDoc _doc;
        private long _viewStart;
        private double _fpp = 100.0;
        private long _selStart = -1;
        private long _selEnd = -1;
        private long _cursorFrame = -1;
        private long _playFrame = -1;
        private float _amp = 1f;
        private List<TakeMark> _marks = new List<TakeMark>();

        // 表示設定(各種範囲の表示/非表示・色・濃さ)
        private DisplaySettings _display = new DisplaySettings();

        // 無音検出の結果(区切り候補の表示・スナップ用)
        private SilenceResult _silence;
        private bool _snapEnabled = true;

        private float[] _mins = new float[0];
        private float[] _maxs = new float[0];
        private PeakData _cachePeaks;
        private long _cacheStart = long.MinValue;
        private double _cacheFpp;
        private int _cacheW;

        private enum DragMode { None, NewSel, EdgeStart, EdgeEnd, Pan }
        private DragMode _drag = DragMode.None;
        private long _dragAnchor;
        private int _dragX;
        private long _dragViewStart;
        private bool _dragMoved;
        private int _dragY;
        private bool _panMoved;

        private readonly StringFormat _labelFormat;
        private readonly StringFormat _centerFormat;
        private readonly Font _smallFont;

        public event EventHandler ViewChanged;
        public event EventHandler SelectionChanged;
        public event EventHandler CursorFrameChanged;
        public event EventHandler<long> HoverFrameChanged;
        public event EventHandler<Guid> TakeDoubleClicked;
        /// <summary>右クリック(ドラッグなし)されたとき。引数はクリック位置のフレーム。</summary>
        public event EventHandler<long> RightClicked;
        /// <summary>中クリック(ドラッグなし)されたとき。引数はクリック位置のフレーム。</summary>
        public event EventHandler<long> MiddleClicked;
        /// <summary>範囲のドラッグ(新規作成、または、端の調整)が終わったとき。</summary>
        public event EventHandler<DragKind> SelectionDragCompleted;

        public WaveformControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            TabStop = false;
            BackColor = Color.FromArgb(24, 26, 30);
            ForeColor = Color.Gainsboro;

            _smallFont = new Font("Yu Gothic UI", 8.5f);
            _labelFormat = new StringFormat();
            _labelFormat.Trimming = StringTrimming.EllipsisCharacter;
            _labelFormat.FormatFlags = StringFormatFlags.NoWrap;
            _centerFormat = new StringFormat();
            _centerFormat.Alignment = StringAlignment.Center;
            _centerFormat.LineAlignment = StringAlignment.Center;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _smallFont.Dispose();
                _labelFormat.Dispose();
                _centerFormat.Dispose();
            }
            base.Dispose(disposing);
        }

        // ------------------------------------------------------------ 状態

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AudioDoc Document { get { return _doc; } }

        private long TotalFrames
        {
            get { return _doc != null ? _doc.Info.FrameCount : 0; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long ViewStart { get { return _viewStart; } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double FramesPerPixel { get { return _fpp; } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long ViewFrames { get { return Math.Max(1L, (long)(Math.Max(1, Width) * _fpp)); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long SelStart { get { return _selStart; } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long SelEnd { get { return _selEnd; } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HasSelection { get { return _selStart >= 0 && _selEnd > _selStart; } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long CursorFrame
        {
            get { return _cursorFrame; }
            set
            {
                _cursorFrame = value;
                Invalidate();
                EventHandler h = CursorFrameChanged;
                if (h != null) h(this, EventArgs.Empty);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long PlayFrame
        {
            get { return _playFrame; }
            set
            {
                if (_playFrame == value) return;
                _playFrame = value;
                Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float AmplitudeScale { get { return _amp; } }

        private double MaxFpp
        {
            get { return Math.Max(1.0, (double)TotalFrames / Math.Max(1, Width)); }
        }

        private void ClampView()
        {
            if (_fpp > MaxFpp) _fpp = MaxFpp;
            if (_fpp < 1.0) _fpp = 1.0;
            long maxStart = Math.Max(0L, TotalFrames - ViewFrames);
            if (_viewStart > maxStart) _viewStart = maxStart;
            if (_viewStart < 0) _viewStart = 0;
        }

        private void RaiseViewChanged()
        {
            EventHandler h = ViewChanged;
            if (h != null) h(this, EventArgs.Empty);
        }

        // ------------------------------------------------------------ クリックで範囲を指定するモード
        // 左クリックで開始位置、右クリックで終了位置を指定する(ドラッグでの指定も、そのまま使える)。
        // 右クリックのメニューは、Shift+右クリックで開く。

        private bool _clickSelectMode;
        private long _clickStart = -1;
        private long _clickEnd = -1;

        /// <summary>クリックで範囲を指定するモード(左クリック: 開始 / 右クリック: 終了)。</summary>
        public bool ClickSelectMode
        {
            get { return _clickSelectMode; }
            set
            {
                if (_clickSelectMode == value) return;
                _clickSelectMode = value;
                if (!value)
                {
                    _clickStart = -1;
                    _clickEnd = -1;
                }
                Invalidate();
            }
        }

        private void RaiseSelectionChanged()
        {
            // 範囲ができた(または、変わった)ときは、クリックで指定した、途中の印も、範囲に合わせる
            _clickStart = HasSelection ? _selStart : -1;
            _clickEnd = HasSelection ? _selEnd : -1;
            EventHandler h = SelectionChanged;
            if (h != null) h(this, EventArgs.Empty);
        }

        private void RaiseDragCompleted(DragKind kind)
        {
            EventHandler<DragKind> done = SelectionDragCompleted;
            if (done != null) done(this, kind);
        }

        /// <summary>クリックで、範囲の開始位置を指定する。終了位置が指定済み(または、範囲がある)で、開始がそれより前なら、範囲にする。</summary>
        private void ClickSetStart(long frame)
        {
            if (_doc == null) return;
            long p = SnapStartFrame(Math.Max(0L, frame));
            bool had = HasSelection;
            long end = had ? _selEnd : _clickEnd;
            CursorFrame = p;

            if (end > p)
            {
                _selStart = p;
                _selEnd = end;
                Invalidate();
                RaiseSelectionChanged();
                RaiseDragCompleted(had ? DragKind.StartEdge : DragKind.NewSelection);
            }
            else
            {
                // 開始が、終了より後ろになった: 範囲は、いったん、なくして、開始の印だけを残す
                _selStart = -1;
                _selEnd = -1;
                if (had) RaiseSelectionChanged();
                _clickStart = p;
                _clickEnd = -1;
                Invalidate();
            }
        }

        /// <summary>クリックで、範囲の終了位置を指定する。開始位置が指定済み(または、範囲がある)で、終了がそれより後ろなら、範囲にする。</summary>
        private void ClickSetEnd(long frame)
        {
            if (_doc == null) return;
            long p = SnapEndFrame(Math.Min(TotalFrames, Math.Max(0L, frame)));
            bool had = HasSelection;
            long start = had ? _selStart : _clickStart;

            if (start >= 0 && start < p)
            {
                _selStart = start;
                _selEnd = p;
                Invalidate();
                RaiseSelectionChanged();
                RaiseDragCompleted(had ? DragKind.EndEdge : DragKind.NewSelection);
            }
            else
            {
                _selStart = -1;
                _selEnd = -1;
                if (had) RaiseSelectionChanged();
                _clickEnd = p;
                _clickStart = -1;
                Invalidate();
            }
        }

        /// <summary>範囲が決まるまでの、開始・終了の印を描く(クリックで範囲を指定するモードのとき)。</summary>
        private void DrawClickMarks(Graphics g, int w, int top, int h)
        {
            if (!_clickSelectMode || HasSelection) return;
            DrawClickMark(g, w, top, h, _clickStart, Color.FromArgb(255, 255, 170, 40), true);
            DrawClickMark(g, w, top, h, _clickEnd, Color.FromArgb(255, 255, 110, 110), false);
        }

        private void DrawClickMark(Graphics g, int w, int top, int h, long frame, Color color, bool isStart)
        {
            if (frame < 0) return;
            float x = FrameToX(frame);
            if (x < 0 || x > w) return;
            using (Pen p = new Pen(color, 2f))
            using (SolidBrush b = new SolidBrush(color))
            {
                g.DrawLine(p, x, top, x, top + h);
                float dir = isStart ? 1f : -1f;
                PointF[] tri = new PointF[]
                {
                    new PointF(x, top),
                    new PointF(x + dir * 9f, top + 5f),
                    new PointF(x, top + 10f)
                };
                g.FillPolygon(b, tri);
            }
        }

        // ------------------------------------------------------------ 外部からの操作

        public void SetDocument(AudioDoc doc, bool resetView)
        {
            _doc = doc;
            _cachePeaks = null;
            _selStart = -1;
            _selEnd = -1;
            _cursorFrame = -1;
            _playFrame = -1;
            _marks = new List<TakeMark>();
            _silence = null;
            if (doc != null && resetView)
            {
                _viewStart = 0;
                _fpp = MaxFpp;
            }
            ClampView();
            Invalidate();
            RaiseViewChanged();
            RaiseSelectionChanged();
        }

        /// <summary>波形データの準備が終わったあとに、再描画する。</summary>
        public void RefreshPeaks()
        {
            _cachePeaks = null;
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        /// <summary>表示設定を反映する(渡したオブジェクトは、そのまま参照する。内容が変わったら、再度呼ぶ)。</summary>
        public void ApplyDisplay(DisplaySettings display)
        {
            _display = display ?? new DisplaySettings();
            BackColor = ColorUtil.FromRgb(_display.BackgroundColor, 255);
            Invalidate();
        }

        private bool IsMarkVisible(TakeMark m)
        {
            return m.IsAdopted ? _display.ShowAdoptedTakes : _display.ShowOtherTakes;
        }

        /// <summary>無音検出の結果を設定する(nullで解除)。</summary>
        public void SetSilence(SilenceResult result, bool snapEnabled)
        {
            _silence = result;
            _snapEnabled = snapEnabled;
            Invalidate();
        }

        /// <summary>範囲が表示の外にある場合だけ、拡大率を変えずに、範囲が中央に来るようスクロールする。</summary>
        public void ScrollIntoView(long a, long b)
        {
            if (_doc == null) return;
            if (b <= a) b = a + 1;
            long len = b - a;
            long viewFrames = ViewFrames;
            if (len > viewFrames * 0.9)
            {
                EnsureVisible(a, b);
                return;
            }
            long margin = (long)(viewFrames * 0.05);
            if (a >= _viewStart + margin && b <= _viewStart + viewFrames - margin) return;

            _viewStart = a + len / 2 - viewFrames / 2;
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        public void SetMarks(List<TakeMark> marks)
        {
            _marks = marks ?? new List<TakeMark>();
            Invalidate();
        }

        public void SetView(long start, double fpp)
        {
            if (_doc == null) return;
            _viewStart = start;
            _fpp = fpp;
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        public void SetSelection(long start, long end)
        {
            if (_doc == null) return;
            if (start < 0) start = 0;
            if (end > TotalFrames) end = TotalFrames;
            if (end <= start)
            {
                ClearSelection();
                return;
            }
            _selStart = start;
            _selEnd = end;
            Invalidate();
            RaiseSelectionChanged();
        }

        public void ClearSelection()
        {
            if (_selStart < 0 && _selEnd < 0)
            {
                if (_clickStart >= 0 || _clickEnd >= 0)
                {
                    _clickStart = -1;
                    _clickEnd = -1;
                    Invalidate();
                }
                return;
            }
            _selStart = -1;
            _selEnd = -1;
            Invalidate();
            RaiseSelectionChanged();
        }

        public void ZoomFull()
        {
            if (_doc == null) return;
            _viewStart = 0;
            _fpp = MaxFpp;
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        /// <summary>factor&lt;1で拡大、&gt;1で縮小。anchorXの位置を固定する(省略時は表示の中央)。</summary>
        public void ZoomBy(double factor, int anchorX = -1)
        {
            if (_doc == null) return;
            if (anchorX < 0) anchorX = Width / 2;
            long anchorFrame = _viewStart + (long)(anchorX * _fpp);
            _fpp = _fpp * factor;
            if (_fpp > MaxFpp) _fpp = MaxFpp;
            if (_fpp < 1.0) _fpp = 1.0;
            _viewStart = anchorFrame - (long)(anchorX * _fpp);
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        public void ScrollPages(double pages)
        {
            if (_doc == null) return;
            _viewStart += (long)(ViewFrames * pages);
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        public void ScrollToFrame(long start)
        {
            if (_doc == null) return;
            _viewStart = start;
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        public void CenterOn(long frame)
        {
            if (_doc == null) return;
            _viewStart = frame - ViewFrames / 2;
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        /// <summary>範囲が見やすくなるよう、必要なら拡大率を調整して、その範囲を中央に表示する。</summary>
        public void EnsureVisible(long a, long b)
        {
            if (_doc == null) return;
            if (b <= a) b = a + 1;
            double len = b - a;
            double fit = len * 1.5 / Math.Max(1, Width);
            bool tooBig = len / _fpp > Width * 0.9;
            bool tooSmall = len / _fpp < Width * 0.04;
            if (tooBig || tooSmall) _fpp = Math.Max(1.0, fit);
            if (_fpp > MaxFpp) _fpp = MaxFpp;
            long center = a + (b - a) / 2;
            _viewStart = center - (long)(Width * _fpp / 2);
            ClampView();
            Invalidate();
            RaiseViewChanged();
        }

        public void AdjustAmplitude(double factor)
        {
            _amp = (float)Math.Max(0.25, Math.Min(64.0, _amp * factor));
            Invalidate();
        }

        // ------------------------------------------------------------ 座標変換

        private long XToFrame(int x)
        {
            long f = _viewStart + (long)Math.Round(x * _fpp);
            if (f < 0) f = 0;
            if (f > TotalFrames) f = TotalFrames;
            return f;
        }

        private float FrameToX(long frame)
        {
            return (float)((frame - _viewStart) / _fpp);
        }

        /// <summary>
        /// ラベルが、幅に収まらないときは、「…末尾の文字」の形に省略する
        /// (ボイス名は、先頭が共通で、末尾の連番が、見分けるのに大事なため)。
        /// </summary>
        private string FitLabelTail(Graphics g, string text, Font font, float maxWidth)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (g.MeasureString(text, font, 10000, _labelFormat).Width <= maxWidth) return text;

            int lo = 0;
            int hi = text.Length - 1;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                string cand = "\u2026" + text.Substring(text.Length - mid);
                if (g.MeasureString(cand, font, 10000, _labelFormat).Width <= maxWidth) lo = mid;
                else hi = mid - 1;
            }
            return lo > 0 ? "\u2026" + text.Substring(text.Length - lo) : "\u2026";
        }

        private static float ClampX(float x, int width)
        {
            if (x < -5f) return -5f;
            if (x > width + 5f) return width + 5f;
            return x;
        }

        // ------------------------------------------------------------ 描画

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            if (_doc == null)
            {
                DrawCenterText(g, "音声ファイルが読み込まれていません\n[ファイル]メニューから音声ファイルを追加してください");
                return;
            }
            if (_doc.Peaks == null)
            {
                DrawCenterText(g, "波形を解析中...");
                return;
            }

            int w = Width;
            int top = RulerHeight;
            int h = Height - top;
            if (w <= 0 || h <= 8) return;

            g.SmoothingMode = SmoothingMode.None;
            DrawGrid(g, w, top, h);
            DrawWave(g, w, top, h);
            DrawCandidates(g, w, top, h);
            DrawMarks(g, w, top, h);
            DrawSelection(g, w, top, h);
            DrawClickMarks(g, w, top, h);
            DrawLines(g, w, top, h);
            DrawRuler(g, w);
        }

        private void DrawCenterText(Graphics g, string text)
        {
            using (SolidBrush b = new SolidBrush(Color.Gray))
                g.DrawString(text, Font, b, new RectangleF(0, 0, Width, Height), _centerFormat);
        }

        private void DrawWave(Graphics g, int w, int top, int h)
        {
            if (_mins.Length < w)
            {
                _mins = new float[w];
                _maxs = new float[w];
                _cachePeaks = null;
            }
            if (!ReferenceEquals(_cachePeaks, _doc.Peaks) || _cacheStart != _viewStart || _cacheFpp != _fpp || _cacheW != w)
            {
                _doc.Peaks.GetRange(_viewStart, _fpp, w, _mins, _maxs);
                _cachePeaks = _doc.Peaks;
                _cacheStart = _viewStart;
                _cacheFpp = _fpp;
                _cacheW = w;
            }

            float mid = top + h / 2f;
            float half = h / 2f - 3f;

            bool lightBg = ColorUtil.IsLight(_display.BackgroundColor);
            using (Pen axis = new Pen(lightBg ? Color.FromArgb(70, 0, 0, 0) : Color.FromArgb(70, 72, 84)))
                g.DrawLine(axis, 0, mid, w, mid);

            using (Pen pen = new Pen(ColorUtil.FromRgb(_display.WaveColor, 255)))
            {
                for (int x = 0; x < w; x++)
                {
                    float mn = _mins[x];
                    float mx = _maxs[x];
                    if (float.IsNaN(mn) || float.IsNaN(mx)) continue;
                    mx = Math.Max(-1f, Math.Min(1f, mx * _amp));
                    mn = Math.Max(-1f, Math.Min(1f, mn * _amp));
                    float y1 = mid - mx * half;
                    float y2 = mid - mn * half;
                    if (y2 - y1 < 1f) y2 = y1 + 1f;
                    g.DrawLine(pen, x + 0.5f, y1, x + 0.5f, y2);
                }
            }
        }

        /// <summary>無音検出による区切り候補を、薄い帯で表示する(音のある区間は、少し濃く)。</summary>
        private void DrawCandidates(Graphics g, int w, int top, int h)
        {
            if (_silence == null || _silence.Segments.Count == 0) return;
            bool showCut = _display.ShowCandidateCut;
            bool showSpeech = _display.ShowCandidateSpeech;
            if (!showCut && !showSpeech) return;

            long viewEnd = _viewStart + ViewFrames;
            List<SilenceSegment> segs = _silence.Segments;
            int i = _silence.LowerBoundByCutEnd(_viewStart);

            using (SolidBrush cutBrush = new SolidBrush(ColorUtil.FromRgbPercent(_display.CandidateCutColor, _display.CandidateCutOpacity)))
            using (SolidBrush speechBrush = new SolidBrush(ColorUtil.FromRgbPercent(_display.CandidateSpeechColor, _display.CandidateSpeechOpacity)))
            using (SolidBrush stripBrush = new SolidBrush(ColorUtil.FromRgb(_display.CandidateCutColor, 210)))
            {
                for (; i < segs.Count; i++)
                {
                    SilenceSegment seg = segs[i];
                    if (seg.CutStart > viewEnd) break;

                    if (showCut)
                    {
                        float x0 = ClampX(FrameToX(seg.CutStart), w);
                        float x1 = ClampX(FrameToX(seg.CutEnd), w);
                        if (x1 - x0 < 1f) x1 = x0 + 1f;
                        g.FillRectangle(cutBrush, x0, top, x1 - x0, h);
                        g.FillRectangle(stripBrush, x0, top, x1 - x0, 4f);
                    }
                    if (showSpeech)
                    {
                        float sx0 = ClampX(FrameToX(seg.SpeechStart), w);
                        float sx1 = ClampX(FrameToX(seg.SpeechEnd), w);
                        if (sx1 - sx0 < 1f) sx1 = sx0 + 1f;
                        g.FillRectangle(speechBrush, sx0, top, sx1 - sx0, h);
                    }
                }
            }
        }

        private void DrawMarks(Graphics g, int w, int top, int h)
        {
            if (!_display.ShowAdoptedTakes && !_display.ShowOtherTakes) return;

            long viewEnd = _viewStart + ViewFrames;
            using (SolidBrush adoptedBrush = new SolidBrush(ColorUtil.FromRgbPercent(_display.AdoptedColor, _display.AdoptedOpacity)))
            using (SolidBrush otherBrush = new SolidBrush(ColorUtil.FromRgbPercent(_display.OtherColor, _display.OtherOpacity)))
            using (Pen adoptedPen = new Pen(ColorUtil.FromRgb(_display.AdoptedColor, 220), 2f))
            using (Pen otherPen = new Pen(ColorUtil.FromRgb(_display.OtherColor, 220), 2f))
            using (SolidBrush adoptedStrip = new SolidBrush(ColorUtil.FromRgb(_display.AdoptedColor, 235)))
            using (SolidBrush otherStrip = new SolidBrush(ColorUtil.FromRgb(_display.OtherColor, 235)))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                foreach (TakeMark m in _marks)
                {
                    if (!IsMarkVisible(m)) continue;
                    if (m.End < _viewStart || m.Start > viewEnd) continue;
                    float x0 = ClampX(FrameToX(m.Start), w);
                    float x1 = ClampX(FrameToX(m.End), w);
                    if (x1 - x0 < 1f) x1 = x0 + 1f;

                    g.FillRectangle(m.IsAdopted ? adoptedBrush : otherBrush, x0, top, x1 - x0, h);
                    g.DrawRectangle(m.IsAdopted ? adoptedPen : otherPen, x0, top + 1f, Math.Max(1f, x1 - x0), h - 2f);
                    // 確定済みの範囲は、下端にも太い帯を付ける(自動作成の候補は、上端の帯だけ)
                    g.FillRectangle(m.IsAdopted ? adoptedStrip : otherStrip, x0, top + h - 6f, x1 - x0, 6f);

                    if (_display.ShowTakeLabels && x1 - x0 > 48f && !string.IsNullOrEmpty(m.Label))
                    {
                        string label = FitLabelTail(g, m.Label, _smallFont, x1 - x0 - 3f);
                        g.DrawString(label, _smallFont, textBrush,
                            new RectangleF(x0 + 2f, top + 2f, x1 - x0 - 3f, 16f), _labelFormat);
                    }
                }
            }
        }

        private void DrawSelection(Graphics g, int w, int top, int h)
        {
            if (!HasSelection) return;
            float x0 = ClampX(FrameToX(_selStart), w);
            float x1 = ClampX(FrameToX(_selEnd), w);
            if (x1 - x0 < 1f) x1 = x0 + 1f;
            using (SolidBrush b = new SolidBrush(ColorUtil.FromRgbPercent(_display.SelectionColor, _display.SelectionOpacity)))
                g.FillRectangle(b, x0, top, x1 - x0, h);
            using (Pen p = new Pen(ColorUtil.FromRgb(_display.SelectionColor, 255), 2f))
            {
                g.DrawLine(p, x0, top, x0, top + h);
                g.DrawLine(p, x1, top, x1, top + h);
            }
        }

        private void DrawLines(Graphics g, int w, int top, int h)
        {
            if (_cursorFrame >= 0)
            {
                float x = FrameToX(_cursorFrame);
                if (x >= 0 && x <= w)
                {
                    using (Pen p = new Pen(Color.FromArgb(230, 255, 230, 80)))
                    {
                        p.DashStyle = DashStyle.Dash;
                        g.DrawLine(p, x, top, x, top + h);
                    }
                }
            }
            if (_playFrame >= 0)
            {
                float x = FrameToX(_playFrame);
                if (x >= 0 && x <= w)
                {
                    using (Pen p = new Pen(Color.FromArgb(255, 255, 80, 80), 2f))
                        g.DrawLine(p, x, top, x, top + h);
                }
            }
        }

        // 目盛りの刻み(秒)と、1刻みを何分割して補助目盛りにするか
        private static readonly double[] TickSteps =
        {
            0.001, 0.002, 0.005, 0.01, 0.02, 0.05, 0.1, 0.2, 0.5,
            1, 2, 5, 10, 15, 30, 60, 120, 300, 600, 900, 1800, 3600, 7200, 14400
        };

        private static readonly int[] MinorDivisions =
        {
            5, 4, 5, 5, 4, 5, 5, 4, 5,
            5, 4, 5, 5, 3, 6, 6, 4, 5, 5, 3, 6, 6, 6, 4
        };

        /// <summary>数値ラベルを付ける主目盛りの最小間隔(ピクセル)。</summary>
        private const double MajorMinPixels = 84.0;

        /// <summary>補助目盛りを描く最小間隔(ピクセル)。これより詰まる場合は描かない。</summary>
        private const double MinorMinPixels = 5.0;

        private int ChooseTickIndex()
        {
            double secPerPx = _fpp / _doc.Info.SampleRate;
            double minSec = MajorMinPixels * secPerPx;
            for (int i = 0; i < TickSteps.Length; i++)
            {
                if (TickSteps[i] >= minSec) return i;
            }
            return TickSteps.Length - 1;
        }

        /// <summary>主目盛りの位置に、薄い縦のグリッド線を引く(時間を読み取りやすくする)。</summary>
        private void DrawGrid(Graphics g, int w, int top, int h)
        {
            double rate = _doc.Info.SampleRate;
            double step = TickSteps[ChooseTickIndex()];
            double startSec = _viewStart / rate;
            double endSec = (_viewStart + w * _fpp) / rate;
            long k0 = (long)Math.Floor(startSec / step);

            using (Pen grid = new Pen(ColorUtil.IsLight(_display.BackgroundColor) ? Color.FromArgb(40, 0, 0, 0) : Color.FromArgb(34, 255, 255, 255)))
            {
                for (long k = k0; k * step <= endSec + step; k++)
                {
                    float x = (float)((k * step * rate - _viewStart) / _fpp);
                    if (x < 0f || x > w) continue;
                    g.DrawLine(grid, x, top, x, top + h);
                }
            }
        }

        private void DrawRuler(Graphics g, int w)
        {
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(40, 43, 50)))
                g.FillRectangle(bg, 0, 0, w, RulerHeight);

            double rate = _doc.Info.SampleRate;
            double secPerPx = _fpp / rate;
            int idx = ChooseTickIndex();
            double step = TickSteps[idx];
            int div = MinorDivisions[idx];
            double minorStep = step / div;
            bool drawMinor = minorStep / secPerPx >= MinorMinPixels;

            double startSec = _viewStart / rate;
            double endSec = (_viewStart + w * _fpp) / rate;
            long k0 = (long)Math.Floor(startSec / step);

            using (Pen major = new Pen(Color.FromArgb(170, 174, 190)))
            using (Pen minor = new Pen(Color.FromArgb(110, 114, 130)))
            using (SolidBrush text = new SolidBrush(Color.FromArgb(200, 204, 216)))
            {
                for (long k = k0; k * step <= endSec + step; k++)
                {
                    double t = k * step;
                    float x = (float)((t * rate - _viewStart) / _fpp);

                    if (drawMinor)
                    {
                        for (int j = 1; j < div; j++)
                        {
                            float mx = (float)(((t + j * minorStep) * rate - _viewStart) / _fpp);
                            if (mx < 0f || mx > w) continue;
                            g.DrawLine(minor, mx, RulerHeight - 5, mx, RulerHeight);
                        }
                    }

                    if (x < -2f || x > w + 2f) continue;
                    g.DrawLine(major, x, RulerHeight - 11, x, RulerHeight);
                    g.DrawString(FormatTick(t, step), _smallFont, text, x + 3f, 1f);
                }
            }
            using (Pen line = new Pen(Color.FromArgb(90, 94, 108)))
                g.DrawLine(line, 0, RulerHeight - 1, w, RulerHeight - 1);
        }

        private static string FormatTick(double t, double step)
        {
            long totalMs = (long)Math.Round(t * 1000.0);
            if (totalMs < 0) totalMs = 0;
            long h = totalMs / 3600000;
            long m = (totalMs / 60000) % 60;
            long s = (totalMs / 1000) % 60;
            long ms = totalMs % 1000;
            if (step >= 1.0)
                return h + ":" + m.ToString("00") + ":" + s.ToString("00");
            return h + ":" + m.ToString("00") + ":" + s.ToString("00") + "." + ms.ToString("000");
        }

        // ------------------------------------------------------------ マウス操作

        private const int EdgeGrab = 5;
        private const int SnapPixels = 10;

        /// <summary>無音境界へのスナップが有効か(Shiftを押している間は、一時的に無効)。</summary>
        private bool SnapActive
        {
            get
            {
                return _snapEnabled && _silence != null && (ModifierKeys & Keys.Shift) != Keys.Shift;
            }
        }

        private long SnapStartFrame(long frame)
        {
            return SnapActive ? _silence.SnapStart(frame, (long)(SnapPixels * _fpp)) : frame;
        }

        private long SnapEndFrame(long frame)
        {
            return SnapActive ? _silence.SnapEnd(frame, (long)(SnapPixels * _fpp)) : frame;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            // マウスホイールを受け取るため、フォーカスを持つ
            if (!Focused) Focus();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (_doc == null || _doc.Peaks == null) return;

            if (e.Button == MouseButtons.Right || e.Button == MouseButtons.Middle)
            {
                _drag = DragMode.Pan;
                _dragX = e.X;
                _dragY = e.Y;
                _panMoved = false;
                _dragViewStart = _viewStart;
                return;
            }
            if (e.Button != MouseButtons.Left) return;

            if (HasSelection)
            {
                float xs = FrameToX(_selStart);
                float xe = FrameToX(_selEnd);
                if (Math.Abs(e.X - xs) <= EdgeGrab) { _drag = DragMode.EdgeStart; return; }
                if (Math.Abs(e.X - xe) <= EdgeGrab) { _drag = DragMode.EdgeEnd; return; }
            }

            _drag = DragMode.NewSel;
            _dragAnchor = XToFrame(e.X);
            _dragX = e.X;
            _dragMoved = false;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_doc == null || _doc.Peaks == null) return;

            EventHandler<long> hover = HoverFrameChanged;
            if (hover != null) hover(this, XToFrame(e.X));

            switch (_drag)
            {
                case DragMode.Pan:
                    if (!_panMoved)
                    {
                        // 数ピクセル以内の動きは「クリック」とみなし、波形を動かさない
                        if (Math.Abs(e.X - _dragX) < 4 && Math.Abs(e.Y - _dragY) < 4) break;
                        _panMoved = true;
                        Cursor = Cursors.SizeAll;
                    }
                    _viewStart = _dragViewStart - (long)((e.X - _dragX) * _fpp);
                    ClampView();
                    Invalidate();
                    RaiseViewChanged();
                    break;

                case DragMode.EdgeStart:
                    {
                        long f = SnapStartFrame(XToFrame(e.X));
                        if (f >= _selEnd) f = _selEnd - 1;
                        if (f < 0) f = 0;
                        _selStart = f;
                        Invalidate();
                        RaiseSelectionChanged();
                        break;
                    }

                case DragMode.EdgeEnd:
                    {
                        long f = SnapEndFrame(XToFrame(e.X));
                        if (f <= _selStart) f = _selStart + 1;
                        if (f > TotalFrames) f = TotalFrames;
                        _selEnd = f;
                        Invalidate();
                        RaiseSelectionChanged();
                        break;
                    }

                case DragMode.NewSel:
                    {
                        if (!_dragMoved && Math.Abs(e.X - _dragX) >= 3) _dragMoved = true;
                        if (_dragMoved)
                        {
                            long b = XToFrame(e.X);
                            long a = _dragAnchor;
                            long lo = Math.Min(a, b);
                            long hi = Math.Max(a, b);
                            long snappedLo = SnapStartFrame(lo);
                            long snappedHi = SnapEndFrame(hi);
                            if (snappedHi > snappedLo)
                            {
                                lo = snappedLo;
                                hi = snappedHi;
                            }
                            _selStart = lo;
                            _selEnd = hi;
                            Invalidate();
                            RaiseSelectionChanged();
                        }
                        break;
                    }

                default:
                    {
                        bool nearEdge = false;
                        if (HasSelection)
                        {
                            float xs = FrameToX(_selStart);
                            float xe = FrameToX(_selEnd);
                            nearEdge = Math.Abs(e.X - xs) <= EdgeGrab || Math.Abs(e.X - xe) <= EdgeGrab;
                        }
                        Cursor = nearEdge ? Cursors.SizeWE : Cursors.Cross;
                        break;
                    }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_drag == DragMode.Pan && !_panMoved &&
                (e.Button == MouseButtons.Right || e.Button == MouseButtons.Middle) &&
                _doc != null && _doc.Peaks != null)
            {
                _drag = DragMode.None;
                Cursor = Cursors.Cross;
                if (e.Button == MouseButtons.Right && _clickSelectMode && (ModifierKeys & Keys.Shift) != Keys.Shift)
                {
                    // クリックで範囲を指定するモード: 右クリックは、終了位置(メニューは、Shift+右クリック)
                    ClickSetEnd(XToFrame(e.X));
                    return;
                }
                EventHandler<long> click = e.Button == MouseButtons.Right ? RightClicked : MiddleClicked;
                if (click != null) click(this, XToFrame(e.X));
                return;
            }

            // 範囲のドラッグが終わった: 新規作成 / 開始の調整 / 終了の調整
            DragKind? completed = null;
            if (_drag == DragMode.NewSel && _dragMoved && HasSelection) completed = DragKind.NewSelection;
            else if (_drag == DragMode.EdgeStart) completed = DragKind.StartEdge;
            else if (_drag == DragMode.EdgeEnd) completed = DragKind.EndEdge;
            bool clickStart = false;
            if (_drag == DragMode.NewSel && !_dragMoved)
            {
                if (_clickSelectMode)
                {
                    // クリックで範囲を指定するモード: 左クリックは、開始位置
                    clickStart = true;
                }
                else
                {
                    // ドラッグなしのクリック: カーソル位置だけ動かす(選択範囲は保持)
                    CursorFrame = _dragAnchor;
                }
            }
            else if (_drag == DragMode.NewSel && _dragMoved && !HasSelection)
            {
                ClearSelection();
            }
            _drag = DragMode.None;
            Cursor = Cursors.Cross;

            if (clickStart)
            {
                ClickSetStart(_dragAnchor);
                return;
            }

            if (completed.HasValue)
            {
                EventHandler<DragKind> done = SelectionDragCompleted;
                if (done != null) done(this, completed.Value);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            EventHandler<long> hover = HoverFrameChanged;
            if (hover != null) hover(this, -1L);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (_doc == null || _doc.Peaks == null) return;

            if ((ModifierKeys & Keys.Control) == Keys.Control)
            {
                ZoomBy(e.Delta > 0 ? 0.7 : 1.0 / 0.7, e.X);
            }
			else if ((ModifierKeys & Keys.Control) == Keys.Control)
			{

			}
			else
            {
                double pages = (ModifierKeys & Keys.Shift) == Keys.Shift ? 0.9 : 0.2;
                ScrollPages(e.Delta > 0 ? -pages : pages);
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (_doc == null || e.Button != MouseButtons.Left) return;

            long f = XToFrame(e.X);
            TakeMark hit = null;
            for (int i = _marks.Count - 1; i >= 0; i--)
            {
                TakeMark m = _marks[i];
                if (!IsMarkVisible(m)) continue;
                if (f >= m.Start && f < m.End) { hit = m; break; }
            }
            if (hit != null)
            {
                EventHandler<Guid> h = TakeDoubleClicked;
                if (h != null) h(this, hit.Id);
                return;
            }

            // テイクがない場所で、区切り候補をダブルクリックしたら、その候補(ギャップ付き)を選択範囲にする
            if (_silence != null && (_display.ShowCandidateCut || _display.ShowCandidateSpeech))
            {
                int idx = _silence.SegmentContaining(f);
                if (idx >= 0)
                {
                    SilenceSegment seg = _silence.Segments[idx];
                    SetSelection(seg.CutStart, seg.CutEnd);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_doc != null)
            {
                ClampView();
                RaiseViewChanged();
            }
        }
    }
}
