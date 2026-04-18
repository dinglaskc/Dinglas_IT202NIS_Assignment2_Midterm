using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dinglas_IT202NIS_Assignment2_Midterm
{
    public partial class FocusTimerForm : Form
    {
        private int totalSecondsRemaining;
        private bool isPaused = false;
        public FocusTimerForm()
        {
            InitializeComponent();
            systemTimer.Interval = 1000;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (systemTimer.Enabled)
            {
                systemTimer.Stop();
                btnStart.Text = "Resume";
            }
            else
            {
                if (totalSecondsRemaining <= 0)
                {

                    int h = string.IsNullOrEmpty(txtHours.Text) ? 0 : int.Parse(txtHours.Text);
                    int m = string.IsNullOrEmpty(txtMins.Text) ? 0 : int.Parse(txtMins.Text);
                    int s = string.IsNullOrEmpty(txtSecs.Text) ? 0 : int.Parse(txtSecs.Text);

                    totalSecondsRemaining = (h * 3600) + (m * 60) + s;

                }

                if (totalSecondsRemaining > 0)
                {
                    systemTimer.Start();
                    btnStart.Text = "Stop";
                }
                if (totalSecondsRemaining > 0)
                {
                    prgStatus.Maximum = totalSecondsRemaining;

                    prgStatus.Value = totalSecondsRemaining;

                    systemTimer.Start();
                    btnStart.Text = "Stop";
                }
            }
        }

        private void systemTimer_Tick(object sender, EventArgs e)
        {
            if (totalSecondsRemaining > 0)
            {
                // Subtract exactly 1 second
                totalSecondsRemaining--;

                // Update the Progress Bar
                // We use a check to ensure Value never exceeds Maximum (prevents crashes)
                if (totalSecondsRemaining <= prgStatus.Maximum)
                {
                    prgStatus.Value = totalSecondsRemaining;
                }

                // Format the time as HH:MM:SS
                TimeSpan time = TimeSpan.FromSeconds(totalSecondsRemaining);
                lblDisplay.Text = string.Format("{0:00}:{1:00}:{2:00}",
                    (int)time.TotalHours,
                    time.Minutes,
                    time.Seconds);
            }
            else
            {
                // Time is finished
                systemTimer.Stop();
                lblDisplay.Text = "00:00:00";
                prgStatus.Value = 0;
                btnStart.Text = "Start";
                MessageBox.Show("Time's up!", "Focus Timer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnReset_Click_1(object sender, EventArgs e)
        {
            systemTimer.Stop();

            totalSecondsRemaining = 0;

            lblDisplay.Text = "00:00:00";
            btnStart.Text = "Start";

            prgStatus.Value = totalSecondsRemaining;

            txtHours.Clear();
            txtMins.Clear();
            txtSecs.Clear();
        }

        private void FocusTimerForm_Load(object sender, EventArgs e)
        {

        }
    }
}
