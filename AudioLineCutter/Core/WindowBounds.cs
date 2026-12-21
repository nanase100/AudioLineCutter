namespace AudioLineCutter.Core
{
    /// <summary>画面(ウインドウ・ダイアログ)の、位置・大きさの記録。</summary>
    public sealed class WindowBounds
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool Maximized { get; set; }
    }
}
