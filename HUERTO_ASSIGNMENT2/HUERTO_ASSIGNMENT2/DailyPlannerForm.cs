using System;
using System.Windows.Forms;

namespace HUERTO_ASSIGNMENT2
{
    public class DailyPlannerForm : Form
    {
        private TextBox txtTaskName;
        private ComboBox cmbPriority;
        private Button btnAddTask;
        private Button btnClear;
        private ListBox lstTasks;

        public DailyPlannerForm()
        {
            this.Name = "DailyPlannerForm";
            this.Text = "Daily Planner";
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.txtTaskName = new TextBox() { Left = 20, Top = 20, Width = 200, Name = "txtTaskName" };
            this.cmbPriority = new ComboBox() { Left = 230, Top = 20, Width = 100, Name = "cmbPriority", DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbPriority.Items.AddRange(new string[] { "High", "Medium", "Low" });
            this.btnAddTask = new Button() { Left = 20, Top = 60, Width = 100, Text = "Add Task", Name = "btnAddTask" };
            this.btnClear = new Button() { Left = 130, Top = 60, Width = 100, Text = "Clear", Name = "btnClear" };
            this.lstTasks = new ListBox() { Left = 20, Top = 100, Width = 310, Height = 200, Name = "lstTasks" };

            this.btnAddTask.Click += BtnAddTask_Click;
            this.btnClear.Click += BtnClear_Click;

            this.Controls.Add(txtTaskName);
            this.Controls.Add(cmbPriority);
            this.Controls.Add(btnAddTask);
            this.Controls.Add(btnClear);
            this.Controls.Add(lstTasks);
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtTaskName.Text.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Task name cannot be empty.");
                    return;
                }

                if (cmbPriority.SelectedItem == null)
                {
                    MessageBox.Show("Please select a priority.");
                    return;
                }

                string item = $"{name} - {cmbPriority.SelectedItem}";
                lstTasks.Items.Add(item);
                txtTaskName.Clear();
                cmbPriority.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding task: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtTaskName.Clear();
            cmbPriority.SelectedIndex = -1;
        }
    }
}
