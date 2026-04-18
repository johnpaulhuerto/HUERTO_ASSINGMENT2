using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HUERTO_ASSIGNMENT2
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void OpenChildForm(string formName, Func<Form> factory)
        {
            Form existingForm = Application.OpenForms[formName];
            if (existingForm == null)
            {
                Form form = factory();
                form.MdiParent = this;
                form.Show();
            }
            else
            {
                existingForm.Activate();
            }
        }

        private void menuDailyPlanner_Click(object sender, EventArgs e)
        {
            OpenChildForm("DailyPlannerForm", () => new DailyPlannerForm());
        }

        private void menuHabitTracker_Click(object sender, EventArgs e)
        {
            OpenChildForm("HabitTrackerForm", () => new HabitTrackerForm());
        }

        private void menuNotes_Click(object sender, EventArgs e)
        {
            OpenChildForm("NotesForm", () => new NotesForm());
        }

        private void menuFocusTimer_Click(object sender, EventArgs e)
        {
            OpenChildForm("FocusTimerForm", () => new FocusTimerForm());
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void menuTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void menuTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            OpenChildForm("AboutForm", () => new AboutForm());
        }

        private void toolDailyPlanner_Click(object sender, EventArgs e)
        {
            menuDailyPlanner_Click(sender, e);
        }

        private void toolHabitTracker_Click(object sender, EventArgs e)
        {
            menuHabitTracker_Click(sender, e);
        }

        private void toolNotes_Click(object sender, EventArgs e)
        {
            menuNotes_Click(sender, e);
        }

        private void toolFocusTimer_Click(object sender, EventArgs e)
        {
            menuFocusTimer_Click(sender, e);
        }
    }
}
