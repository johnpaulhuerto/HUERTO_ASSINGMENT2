using System;
using System.Windows.Forms;

namespace HUERTO_ASSIGNMENT2
{
    public class HabitTrackerForm : Form
    {
        private TextBox txtHabitName;
        private Button btnAddHabit;
        private Button btnMarkDone;
        private ListBox lstHabits;

        public HabitTrackerForm()
        {
            this.Name = "HabitTrackerForm";
            this.Text = "Habit Tracker";
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.txtHabitName = new TextBox() { Left = 20, Top = 20, Width = 200, Name = "txtHabitName" };
            this.btnAddHabit = new Button() { Left = 230, Top = 20, Width = 100, Text = "Add Habit", Name = "btnAddHabit" };
            this.btnMarkDone = new Button() { Left = 340, Top = 20, Width = 100, Text = "Mark as Done", Name = "btnMarkDone" };
            this.lstHabits = new ListBox() { Left = 20, Top = 60, Width = 420, Height = 240, Name = "lstHabits" };

            this.btnAddHabit.Click += BtnAddHabit_Click;
            this.btnMarkDone.Click += BtnMarkDone_Click;

            this.Controls.Add(txtHabitName);
            this.Controls.Add(btnAddHabit);
            this.Controls.Add(btnMarkDone);
            this.Controls.Add(lstHabits);
        }

        private void BtnAddHabit_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtHabitName.Text.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Habit name cannot be empty.");
                    return;
                }

                lstHabits.Items.Add(name + " - Pending");
                txtHabitName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding habit: " + ex.Message);
            }
        }

        private void BtnMarkDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstHabits.SelectedIndex < 0)
                {
                    MessageBox.Show("Select a habit to mark as done.");
                    return;
                }

                int idx = lstHabits.SelectedIndex;
                string item = lstHabits.Items[idx].ToString();
                if (item.Contains("Done"))
                {
                    MessageBox.Show("Habit already marked as done.");
                    return;
                }

                lstHabits.Items[idx] = item.Replace("Pending", "Done");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error marking habit: " + ex.Message);
            }
        }
    }
}
