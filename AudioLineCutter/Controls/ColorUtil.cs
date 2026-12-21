using System;
using System.Drawing;

namespace AudioLineCutter.Controls
{
    /// <summary>表示設定の色(0xRRGGBB)と濃さ(%)から、描画用の色を作る。</summary>
    public static class ColorUtil
    {
        public static Color FromRgb(int rgb, int alpha)
        {
            if (alpha < 0) alpha = 0;
            if (alpha > 255) alpha = 255;
            return Color.FromArgb(alpha, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
        }

        /// <summary>濃さ(0～100%)から、アルファ値(0～255)へ。</summary>
        public static int AlphaFromPercent(int percent)
        {
            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;
            return (int)Math.Round(percent * 2.55);
        }

        public static Color FromRgbPercent(int rgb, int percent)
        {
            return FromRgb(rgb, AlphaFromPercent(percent));
        }

        /// <summary>色の明るさ(0～255)。</summary>
        public static double Luminance(int rgb)
        {
            return 0.299 * ((rgb >> 16) & 0xFF) + 0.587 * ((rgb >> 8) & 0xFF) + 0.114 * (rgb & 0xFF);
        }

        /// <summary>背景が明るい色か。</summary>
        public static bool IsLight(int rgb)
        {
            return Luminance(rgb) > 140.0;
        }

        /// <summary>rgbを、係数factor(0～1)で暗くした色。</summary>
        public static int Darken(int rgb, double factor)
        {
            int r = (int)(((rgb >> 16) & 0xFF) * factor);
            int g = (int)(((rgb >> 8) & 0xFF) * factor);
            int b = (int)((rgb & 0xFF) * factor);
            return (r << 16) | (g << 8) | b;
        }

        public static int ToRgb(Color c)
        {
            return (c.R << 16) | (c.G << 8) | c.B;
        }
    }
}
