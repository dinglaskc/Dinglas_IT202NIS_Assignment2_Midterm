using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dinglas_IT202NIS_Assignment2_Midterm
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DailyPlanner();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            DailyPlanner();
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HabitTracker();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            HabitTracker();
        }
        private void DailyPlanner()
        {
            DailyPlannerForm dailyPlannerForm = new DailyPlannerForm();
            dailyPlannerForm.MdiParent = this;
            dailyPlannerForm.Show();
        }

        private void HabitTracker()
        {
            HabitTrackerForm hb = new HabitTrackerForm();
            hb.MdiParent = this;
            hb.Show();
        }

        private void Notes()
        {
            NotesForm nf = new NotesForm();
            nf.MdiParent = this;
            nf.Show();
        }
        private void FocusTimer()
        {
            FocusTimerForm ft = new FocusTimerForm();
            ft.MdiParent = this;
            ft.Show();
        }

        private void About()
        {
            AboutForm af = new AboutForm();
            af.MdiParent = this;
            af.Show();
        }
        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Notes();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Notes();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FocusTimer();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            FocusTimer();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About();
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            About();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Our cherished users are our first priority! Please do not hesitate to contact us if you have any queries or issues. We will try our best to help you in any way we can, and you can reach us via our website or social media accounts. We are grateful that you used our application!");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }
    }
}
