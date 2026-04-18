using System;
using System.Windows.Forms;

namespace HUERTO_ASSIGNMENT2
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Name = "AboutForm";
            this.Text = "About";
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Label lblDesc = new Label() { Left = 20, Top = 20, Width = 400, Text = "Productivity & Habit Tracker System - A simple MDI app to manage tasks, habits, notes and focus timer." };
            Label lblDev = new Label() { Left = 20, Top = 50, Width = 400, Text = "Developer: Your Name" };
            Label lblVer = new Label() { Left = 20, Top = 80, Width = 200, Text = "Version: 1.0" };

            this.Controls.Add(lblDesc);
            this.Controls.Add(lblDev);
            this.Controls.Add(lblVer);
        }
    }
}
