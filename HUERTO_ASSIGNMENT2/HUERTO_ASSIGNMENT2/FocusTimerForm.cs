using System;
using System.Windows.Forms;

namespace HUERTO_ASSIGNMENT2
{
    public class FocusTimerForm : Form
    {
        private TextBox txtMinutes;
        private Button btnStart;
        private Button btnStop;
        private Label lblCountdown;
        private Timer timer;
        private int remainingSeconds = 0;

        public FocusTimerForm()
        {
            this.Name = "FocusTimerForm";
            this.Text = "Focus Timer";
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.txtMinutes = new TextBox() { Left = 20, Top = 20, Width = 100, Name = "txtMinutes" };
            this.btnStart = new Button() { Left = 130, Top = 20, Width = 80, Text = "Start", Name = "btnStart" };
            this.btnStop = new Button() { Left = 220, Top = 20, Width = 80, Text = "Stop", Name = "btnStop" };
            this.lblCountdown = new Label() { Left = 20, Top = 60, Width = 280, Height = 30, Text = "00:00:00", Name = "lblCountdown" };

            this.timer = new Timer();
            this.timer.Interval = 1000; // 1 second
            this.timer.Tick += Timer_Tick;

            this.btnStart.Click += BtnStart_Click;
            this.btnStop.Click += BtnStop_Click;

            this.Controls.Add(txtMinutes);
            this.Controls.Add(btnStart);
            this.Controls.Add(btnStop);
            this.Controls.Add(lblCountdown);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMinutes.Text))
                {
                    MessageBox.Show("Please enter minutes.");
                    return;
                }

                if (!int.TryParse(txtMinutes.Text.Trim(), out int minutes))
                {
                    MessageBox.Show("Please enter a valid number.");
                    return;
                }

                if (minutes <= 0)
                {
                    MessageBox.Show("Please enter a positive number of minutes.");
                    return;
                }

                remainingSeconds = minutes * 60;
                UpdateLabel();
                timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting timer: " + ex.Message);
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (remainingSeconds > 0)
                {
                    remainingSeconds--;
                    UpdateLabel();
                }
                else
                {
                    timer.Stop();
                    MessageBox.Show("Time's up!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Timer error: " + ex.Message);
            }
        }

        private void UpdateLabel()
        {
            TimeSpan ts = TimeSpan.FromSeconds(remainingSeconds);
            lblCountdown.Text = ts.ToString();
        }
    }
}
