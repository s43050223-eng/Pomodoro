

using System;
using System.Drawing; // 用來改變文字顏色 (Color.Red / Color.Black)
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // 宣告整數變數記住剩下的秒數（預設 25 分鐘 = 1500 秒）
        int seconds = 1500;
        // 記錄目前選擇的初始秒數，按「重設」時才知道要回到幾分鐘
        int selectedSeconds = 1500;

        public Form1()
        {
            InitializeComponent();
        }

        // 「開始」按鈕事件
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (seconds > 0)
            {
                tmrCount.Start();
            }
        }

        // 「暫停」按鈕事件
        private void btnPause_Click(object sender, EventArgs e)
        {
            tmrCount.Stop();
        }

        // 「重設」按鈕事件
        private void btnReset_Click(object sender, EventArgs e)
        {
            tmrCount.Stop();
            // 回到剛剛在 ComboBox 選擇的初始秒數
            seconds = selectedSeconds;

            // 重新計算並顯示時間
            int min = seconds / 60;
            int sec = seconds % 60;
            lblTime.Text = min.ToString("00") + ":" + sec.ToString("00");

            // 文字顏色改回黑色，清空提醒文字
            lblTime.ForeColor = Color.Black;
            lblMsg.Text = "";
        }

        // 【功能 3】下拉選單切換時間的事件
        private void cmbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 先停止計時器
            tmrCount.Stop();

            // 根據選擇的項目設定初始秒數（滿足王璽瑞的 15 分鐘或 60 分鐘需求）
            if (cmbMode.Text == "15分鐘")
            {
                selectedSeconds = 15 * 60;
            }
            else if (cmbMode.Text == "25分鐘")
            {
                selectedSeconds = 25 * 60;
            }
            else if (cmbMode.Text == "45分鐘")
            {
                selectedSeconds = 45 * 60;
            }
            else if (cmbMode.Text == "60分鐘")
            {
                selectedSeconds = 60 * 60;
            }

            // 更新目前剩餘秒數與畫面顯示
            seconds = selectedSeconds;
            int min = seconds / 60;
            lblTime.Text = min.ToString("00") + ":00";
            lblTime.ForeColor = Color.Black;
            lblMsg.Text = "";
        }

        // Timer 每秒觸發一次的事件
        private void tmrCount_Tick(object sender, EventArgs e)
        {
            if (seconds > 0)
            {
                seconds = seconds - 1;

                // 整數除法算「分」，餘數算「秒」
                int min = seconds / 60;
                int sec = seconds % 60;

                // 顯示分:秒（自動補 0）
                lblTime.Text = min.ToString("00") + ":" + sec.ToString("00");

                // 【功能 3】如果剩下不到 1 分鐘（60秒以內），把字變成紅色提醒
                if (seconds <= 60)
                {
                    lblTime.ForeColor = Color.Red;
                }
            }

            // 倒數到 0 時停止並提醒
            if (seconds == 0)
            {
                tmrCount.Stop();
                lblMsg.Text = "時間到，休息一下！";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cmbMode_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}