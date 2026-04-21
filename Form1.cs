using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogViewerTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 実務でよくある「ログ読み込み」処理の簡易版
            try
            {
                // 仮のログデータ（本来はファイルから読み込む）
                string[] logData = {
            "2026/04/15 10:00:12  Speed=45  RPM=2100  Temp=78",
            "2026/04/15 10:00:13  Speed=47  RPM=2200  Temp=79",
            "2026/04/15 10:00:14  Speed=50  RPM=2300  Temp=80"
        };

                // テキストボックスに表示
                textBox1.Clear();
                foreach (string line in logData)
                {
                    textBox1.AppendText(line + Environment.NewLine);
                }

                label1.Text = "ログ読み込み完了";
            }
            catch (Exception ex)
            {
                label1.Text = "エラー: " + ex.Message;
            }
        }
    }
}
