using System;
using System.Windows.Forms;

namespace AudioLineCutter.Forms
{
    /// <summary>長めのテキスト(文字起こしのログなど)を、読み取り専用で表示するダイアログ。</summary>
    public partial class TextViewForm : Form
    {
        public TextViewForm(string title, string text)
        {
            InitializeComponent();
            WindowPlacement.Attach(this, "TextViewForm");
            Text = title;
            textBox1.Text = text ?? "";
            // 末尾(新しい内容)が見えるようにする
            textBox1.SelectionStart = textBox1.TextLength;
            textBox1.ScrollToCaret();
        }
    }
}
