namespace HUERTO_ASSIGNMENT2
{
    partial class MDIProductivityDashboard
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDailyPlanner = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHabitTracker = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNotes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFocusTimer = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTileVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.toolDailyPlanner = new System.Windows.Forms.ToolStripButton();
            this.toolHabitTracker = new System.Windows.Forms.ToolStripButton();
            this.toolNotes = new System.Windows.Forms.ToolStripButton();
            this.toolFocusTimer = new System.Windows.Forms.ToolStripButton();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.windowToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(800, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // dashboardToolStripMenuItem
            // 
            this.dashboardToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDailyPlanner,
            this.menuHabitTracker,
            this.menuNotes,
            this.menuFocusTimer,
            this.menuExit});
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Text = "Dashboard";
            // 
            // menuDailyPlanner
            // 
            this.menuDailyPlanner.Name = "menuDailyPlanner";
            this.menuDailyPlanner.Size = new System.Drawing.Size(180, 22);
            this.menuDailyPlanner.Text = "Daily Planner";
            this.menuDailyPlanner.Click += new System.EventHandler(this.menuDailyPlanner_Click);
            // 
            // menuHabitTracker
            // 
            this.menuHabitTracker.Name = "menuHabitTracker";
            this.menuHabitTracker.Size = new System.Drawing.Size(180, 22);
            this.menuHabitTracker.Text = "Habit Tracker";
            this.menuHabitTracker.Click += new System.EventHandler(this.menuHabitTracker_Click);
            // 
            // menuNotes
            // 
            this.menuNotes.Name = "menuNotes";
            this.menuNotes.Size = new System.Drawing.Size(180, 22);
            this.menuNotes.Text = "Notes";
            this.menuNotes.Click += new System.EventHandler(this.menuNotes_Click);
            // 
            // menuFocusTimer
            // 
            this.menuFocusTimer.Name = "menuFocusTimer";
            this.menuFocusTimer.Size = new System.Drawing.Size(180, 22);
            this.menuFocusTimer.Text = "Focus Timer";
            this.menuFocusTimer.Click += new System.EventHandler(this.menuFocusTimer_Click);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(180, 22);
            this.menuExit.Text = "Exit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // windowToolStripMenuItem
            // 
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCascade,
            this.menuTileHorizontal,
            this.menuTileVertical});
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Text = "Window";
            // 
            // menuCascade
            // 
            this.menuCascade.Name = "menuCascade";
            this.menuCascade.Text = "Cascade";
            this.menuCascade.Click += new System.EventHandler(this.menuCascade_Click);
            // 
            // menuTileHorizontal
            // 
            this.menuTileHorizontal.Name = "menuTileHorizontal";
            this.menuTileHorizontal.Text = "Tile Horizontal";
            this.menuTileHorizontal.Click += new System.EventHandler(this.menuTileHorizontal_Click);
            // 
            // menuTileVertical
            // 
            this.menuTileVertical.Name = "menuTileVertical";
            this.menuTileVertical.Text = "Tile Vertical";
            this.menuTileVertical.Click += new System.EventHandler(this.menuTileVertical_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAbout});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Text = "About";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolDailyPlanner,
            this.toolHabitTracker,
            this.toolNotes,
            this.toolFocusTimer});
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(800, 25);
            this.toolStrip.TabIndex = 1;
            this.toolStrip.Text = "toolStrip";
            // 
            // toolDailyPlanner
            // 
            this.toolDailyPlanner.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolDailyPlanner.Name = "toolDailyPlanner";
            this.toolDailyPlanner.Text = "Daily Planner";
            this.toolDailyPlanner.Click += new System.EventHandler(this.toolDailyPlanner_Click);
            // 
            // toolHabitTracker
            // 
            this.toolHabitTracker.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolHabitTracker.Name = "toolHabitTracker";
            this.toolHabitTracker.Text = "Habit Tracker";
            this.toolHabitTracker.Click += new System.EventHandler(this.toolHabitTracker_Click);
            // 
            // toolNotes
            // 
            this.toolNotes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolNotes.Name = "toolNotes";
            this.toolNotes.Text = "Notes";
            this.toolNotes.Click += new System.EventHandler(this.toolNotes_Click);
            // 
            // toolFocusTimer
            // 
            this.toolFocusTimer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolFocusTimer.Name = "toolFocusTimer";
            this.toolFocusTimer.Text = "Focus Timer";
            this.toolFocusTimer.Click += new System.EventHandler(this.toolFocusTimer_Click);
            // 
            // MDIProductivityDashboard
            // 
            this.IsMdiContainer = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MDIProductivityDashboard";
            this.Text = "Productivity & Habit Tracker System";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuDailyPlanner;
        private System.Windows.Forms.ToolStripMenuItem menuHabitTracker;
        private System.Windows.Forms.ToolStripMenuItem menuNotes;
        private System.Windows.Forms.ToolStripMenuItem menuFocusTimer;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuCascade;
        private System.Windows.Forms.ToolStripMenuItem menuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem menuTileVertical;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton toolDailyPlanner;
        private System.Windows.Forms.ToolStripButton toolHabitTracker;
        private System.Windows.Forms.ToolStripButton toolNotes;
        private System.Windows.Forms.ToolStripButton toolFocusTimer;
    }
}

