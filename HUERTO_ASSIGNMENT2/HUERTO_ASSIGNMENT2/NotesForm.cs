using System;
using System.Windows.Forms;

namespace HUERTO_ASSIGNMENT2
{
    public class NotesForm : Form
    {
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnClear;

        public NotesForm()
        {
            this.Name = "NotesForm";
            this.Text = "Notes";
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.txtNotes = new TextBox() { Left = 20, Top = 20, Width = 540, Height = 300, Multiline = true, ScrollBars = ScrollBars.Vertical, Name = "txtNotes" };
            this.btnSave = new Button() { Left = 20, Top = 330, Width = 100, Text = "Save Note", Name = "btnSave" };
            this.btnClear = new Button() { Left = 130, Top = 330, Width = 100, Text = "Clear", Name = "btnClear" };

            this.btnSave.Click += BtnSave_Click;
            this.btnClear.Click += BtnClear_Click;

            this.Controls.Add(txtNotes);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnClear);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string notes = txtNotes.Text.Trim();
                if (string.IsNullOrEmpty(notes))
                {
                    MessageBox.Show("Note cannot be empty.");
                    return;
                }

                // Simple in-memory save: append to a file in application folder
                System.IO.File.AppendAllText("notes.txt", DateTime.Now.ToString() + "\r\n" + notes + "\r\n---\r\n");
                MessageBox.Show("Note saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving note: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtNotes.Clear();
        }
    }
}
