namespace Dinglas_IT202NIS_Assignment2_Midterm
{
    partial class HabitTrackerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.flowLayoutPanelHabits = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // flowLayoutPanelHabits
            // 
            this.flowLayoutPanelHabits.Location = new System.Drawing.Point(101, 152);
            this.flowLayoutPanelHabits.Name = "flowLayoutPanelHabits";
            this.flowLayoutPanelHabits.Size = new System.Drawing.Size(409, 215);
            this.flowLayoutPanelHabits.TabIndex = 16;
            // 
            // btnAddHabit
            // 
            this.btnAddHabit.BackColor = System.Drawing.Color.OrangeRed;
            this.btnAddHabit.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddHabit.ForeColor = System.Drawing.Color.White;
            this.btnAddHabit.Location = new System.Drawing.Point(136, 112);
            this.btnAddHabit.Name = "btnAddHabit";
            this.btnAddHabit.Size = new System.Drawing.Size(123, 34);
            this.btnAddHabit.TabIndex = 15;
            this.btnAddHabit.Text = "Add";
            this.btnAddHabit.UseVisualStyleBackColor = false;
            this.btnAddHabit.Click += new System.EventHandler(this.btnAddHabit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(357, 112);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(123, 34);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtHabitName
            // 
            this.txtHabitName.Location = new System.Drawing.Point(101, 80);
            this.txtHabitName.Name = "txtHabitName";
            this.txtHabitName.Size = new System.Drawing.Size(409, 20);
            this.txtHabitName.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(98, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Habit Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 30);
            this.label1.TabIndex = 11;
            this.label1.Text = "Habit Tracker";
            // 
            // HabitTrackerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 413);
            this.Controls.Add(this.flowLayoutPanelHabits);
            this.Controls.Add(this.btnAddHabit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtHabitName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "HabitTrackerForm";
            this.Text = "HabitTrackerForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelHabits;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}