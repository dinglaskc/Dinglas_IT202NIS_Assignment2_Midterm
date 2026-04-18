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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        string highTasks = "";
        string midTasks = "";
        string lowTasks = "";

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTask.Text) || cmbPriority.SelectedItem == null)
            {
                MessageBox.Show("Please type a task and select a priority level.");
                return;
            }
            string taskName = txtTask.Text;
            string priority = cmbPriority.SelectedItem.ToString();

            if (priority == "High")
            {
                highTasks += "HIGH         ----------        " + taskName + Environment.NewLine;
            }
            else if (priority == "Mid")
            {
                midTasks += "MID         ----------        " + taskName + Environment.NewLine;
            }
            else if (priority == "Low")
            {
                lowTasks += "LOW         ----------        " + taskName + Environment.NewLine;
            }
            else
            {
                MessageBox.Show("Invaoid priority level.");
                return;
            }


            rtbDisplay.AppendText(taskName + Environment.NewLine);

            rtbDisplay.Clear();
            rtbDisplay.Text = highTasks + midTasks + lowTasks;

            txtTask.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
