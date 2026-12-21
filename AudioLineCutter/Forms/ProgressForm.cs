using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudioLineCutter.Forms
{
    /// <summary>時間のかかる処理(波形解析・書き出し)の進捗を表示するダイアログ。</summary>
    public partial class ProgressForm : Form
    {
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private readonly Func<IProgress<ProgressInfo>, CancellationToken, Task> _work;
        private bool _finished;

        public Exception Error { get; private set; }
        public bool Canceled { get; private set; }

        public struct ProgressInfo
        {
            public double Fraction;
            public string Message;
            public ProgressInfo(double fraction, string message)
            {
                Fraction = fraction;
                Message = message;
            }
        }

        public ProgressForm()
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "ProgressForm");
        }

        private ProgressForm(string title, string message, Func<IProgress<ProgressInfo>, CancellationToken, Task> work)
            : this()
        {
            Text = title;
            labelMessage.Text = message;
            _work = work;
        }

        /// <summary>
        /// 処理を実行し、完了するまで待つ。キャンセルされたらfalse。処理中の例外はそのまま投げ直す。
        /// </summary>
        public static bool Run(IWin32Window owner, string title, string message,
            Func<IProgress<ProgressInfo>, CancellationToken, Task> work)
        {
            using (ProgressForm f = new ProgressForm(title, message, work))
            {
                f.ShowDialog(owner);
                if (f.Error != null) throw f.Error;
                return !f.Canceled;
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Progress<ProgressInfo> progress = new Progress<ProgressInfo>(delegate (ProgressInfo p)
            {
                int v = (int)Math.Max(0, Math.Min(1000, p.Fraction * 1000.0));
                progressBar1.Value = v;
                if (!string.IsNullOrEmpty(p.Message)) labelDetail.Text = p.Message;
            });

            try
            {
                await _work(progress, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                Canceled = true;
            }
            catch (Exception ex)
            {
                Error = ex;
            }

            _finished = true;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            buttonCancel.Enabled = false;
            labelDetail.Text = "キャンセルしています...";
            _cts.Cancel();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_finished && e.CloseReason == CloseReason.UserClosing)
            {
                // 処理中に×で閉じようとした場合は、キャンセル扱いにして、完了を待つ
                e.Cancel = true;
                buttonCancel_Click(this, EventArgs.Empty);
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _cts.Dispose();
        }
    }
}
