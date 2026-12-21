using System;
using System.Globalization;

namespace AudioLineCutter.Core
{
    /// <summary>サンプル位置(フレーム)と時間表記の相互変換。</summary>
    public static class TimeFormat
    {
        /// <summary>hh:mm:ss.mmm</summary>
        public static string Time(long frame, int sampleRate)
        {
            if (sampleRate <= 0) return "";
            long totalMs = (long)Math.Round(frame * 1000.0 / sampleRate);
            bool neg = totalMs < 0;
            if (neg) totalMs = -totalMs;
            long h = totalMs / 3600000;
            long m = (totalMs / 60000) % 60;
            long s = (totalMs / 1000) % 60;
            long ms = totalMs % 1000;
            return (neg ? "-" : "") + h.ToString("00", CultureInfo.InvariantCulture) + ":" +
                   m.ToString("00", CultureInfo.InvariantCulture) + ":" +
                   s.ToString("00", CultureInfo.InvariantCulture) + "." +
                   ms.ToString("000", CultureInfo.InvariantCulture);
        }

        /// <summary>hh:mm:ss.mmm (サンプル数)</summary>
        public static string Both(long frame, int sampleRate)
        {
            return Time(frame, sampleRate) + " (" + frame.ToString("N0", CultureInfo.InvariantCulture) + ")";
        }

        /// <summary>
        /// 「123456」→サンプル数、「1:02:03.456」「2:03.5」→時間、「12.5」→秒 として解釈する。
        /// </summary>
        public static bool TryParse(string text, int sampleRate, out long frame)
        {
            frame = 0;
            if (string.IsNullOrWhiteSpace(text) || sampleRate <= 0) return false;
            text = text.Trim().Replace(",", "").Replace("_", "");

            if (text.Contains(":"))
            {
                string[] parts = text.Split(':');
                if (parts.Length < 2 || parts.Length > 3) return false;
                double seconds = 0;
                for (int i = 0; i < parts.Length; i++)
                {
                    double v;
                    if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v)) return false;
                    if (v < 0) return false;
                    seconds = seconds * 60 + v;
                }
                frame = (long)Math.Round(seconds * sampleRate);
                return true;
            }

            if (text.Contains("."))
            {
                double sec;
                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out sec)) return false;
                if (sec < 0) return false;
                frame = (long)Math.Round(sec * sampleRate);
                return true;
            }

            long n;
            if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) return false;
            if (n < 0) return false;
            frame = n;
            return true;
        }
    }
}
