using System;
using System.Drawing;
using System.Windows.Forms;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
    /// <summary>
    /// 画面(ウインドウ・ダイアログ)の位置と大きさを、設定ファイル(settings.json の Windows)に記録して、
    /// 次に開くときに、同じ位置・大きさで開く。各フォームのコンストラクターで、Attach を呼ぶ。
    /// </summary>
    internal static class WindowPlacement
    {
        public static void Attach(Form form, string key)
        {
            form.Load += delegate { Restore(form, key); };
            form.VisibleChanged += delegate
            {
                if (form.Visible) Restore(form, key);
                else Remember(form, key);
            };
            form.FormClosing += delegate { Remember(form, key); };
        }

        private static bool IsSizable(Form form)
        {
            return form.FormBorderStyle == FormBorderStyle.Sizable || form.FormBorderStyle == FormBorderStyle.SizableToolWindow;
        }

        private static void Restore(Form form, string key)
        {
            AppSettings app = AppSettings.Current;
            if (app == null || app.Windows == null) return;
            WindowBounds b;
            if (!app.Windows.TryGetValue(key, out b) || b == null) return;
            if (b.Width < 100 || b.Height < 60) return;

            Rectangle r = new Rectangle(b.X, b.Y, b.Width, b.Height);
            bool sizable = IsSizable(form);
            if (!sizable)
            {
                r.Width = form.Width;
                r.Height = form.Height;
            }

            // 画面(モニター)の中に、ある程度、収まっているときだけ使う(モニターを外したときなどに、画面外へ出ないように)
            bool visible = false;
            foreach (Screen sc in Screen.AllScreens)
            {
                Rectangle inter = Rectangle.Intersect(sc.WorkingArea, r);
                if (inter.Width >= 80 && inter.Height >= 40)
                {
                    visible = true;
                    break;
                }
            }
            if (!visible) return;

            form.StartPosition = FormStartPosition.Manual;
            if (form.WindowState != FormWindowState.Normal) form.WindowState = FormWindowState.Normal;
            form.Bounds = r;
            if (b.Maximized && sizable && form.MaximizeBox) form.WindowState = FormWindowState.Maximized;
        }

        private static void Remember(Form form, string key)
        {
            AppSettings app = AppSettings.Current;
            if (app == null || app.Windows == null) return;
            if (form.WindowState == FormWindowState.Minimized) return;
            if (!form.IsHandleCreated) return;

            Rectangle r = form.WindowState == FormWindowState.Normal ? form.Bounds : form.RestoreBounds;
            bool max = form.WindowState == FormWindowState.Maximized;

            WindowBounds old;
            if (app.Windows.TryGetValue(key, out old) && old != null &&
                old.X == r.X && old.Y == r.Y && old.Width == r.Width && old.Height == r.Height && old.Maximized == max) return;

            WindowBounds b = new WindowBounds();
            b.X = r.X;
            b.Y = r.Y;
            b.Width = r.Width;
            b.Height = r.Height;
            b.Maximized = max;
            app.Windows[key] = b;
            try
            {
                app.Save();
            }
            catch (Exception)
            {
                // 保存できなくても、作業は、止めない
            }
        }
    }
}
