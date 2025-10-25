using Digital_Notes_Manager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager.MyControllers
{
    public class NotesDisplayControl : UserControl
    {
        private FlowLayoutPanel flowLayoutPanel;
        private List<NoteItem> notes = new List<NoteItem>();
        private ViewMode currentViewMode = ViewMode.Overview;
        private NoteItem selectedNote;

        public enum ViewMode
        {
            TitleOnly = 0,
            Overview = 1,
            Complex = 2,
            Full = 3
        }

        public ViewMode CurrentViewMode 
        { 
            get => currentViewMode;
            private set => currentViewMode = value;
        }

        public class NoteItem
        {
            public string Title { get; set; }
            public string Content { get; set; }
            public string Category { get; set; }
            public DateTime CreatedDate { get; set; }
        }

        public NotesDisplayControl()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.flowLayoutPanel = new FlowLayoutPanel();
            this.SuspendLayout();

            this.flowLayoutPanel.AutoScroll = true;
            this.flowLayoutPanel.Dock = DockStyle.Fill;
            this.flowLayoutPanel.BackColor = Color.FromArgb(248, 249, 250);
            this.flowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            this.flowLayoutPanel.WrapContents = false;

            this.Controls.Add(this.flowLayoutPanel);
            this.BackColor = Color.FromArgb(248, 249, 250);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
        }

        public void AddNote(string title, string category, string content, DateTime createdDate)
        {
            notes.Add(new NoteItem
            {
                Title = title,
                Category = category,
                Content = content,
                CreatedDate = createdDate
            });
        }

        public void SetNotes(List<NoteItem> notesList)
        {
            notes = notesList;
        }

        public void RefreshDisplay(ViewMode mode)
        {
            currentViewMode = mode;
            flowLayoutPanel.Controls.Clear();

            foreach (var note in notes)
            {
                var noteControl = CreateNoteControl(note, mode);
                noteControl.Click += (s, e) => OpenNoteEditor(note);
                flowLayoutPanel.Controls.Add(noteControl);
            }
        }

        private void OpenNoteEditor(NoteItem note)
        {
            try
            {
                using (var context = new DigitalNotesManagerSystemDBContext())
                {
                    var existingNote = context.Notes
                        .FirstOrDefault(n => n.Title == note.Title && 
                                          n.ContentRtf == note.Content);

                    if (existingNote != null)
                    {
                        // Open existing note in editor
                        NoteEditorForm editor = new NoteEditorForm(existingNote);
                        editor.WindowState = FormWindowState.Normal;
                        editor.StartPosition = FormStartPosition.CenterScreen;
                        editor.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening note: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public NoteItem GetSelectedNote()
        {
            return selectedNote;
        }

        private void SetSelectedNote(NoteItem note)
        {
            selectedNote = note;
        }

        private Control CreateNoteControl(NoteItem note, ViewMode mode)
        {
            var panel = new Panel();
            panel.Width = flowLayoutPanel.Width - 20;
            panel.AutoSize = true;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.BackColor = Color.White;
            panel.Padding = new Padding(12);
            panel.Margin = new Padding(0, 0, 0, 8);
            panel.Cursor = Cursors.Hand;

            // Add hover effect
            panel.MouseEnter += (s, e) => {
                panel.BackColor = Color.FromArgb(245, 245, 245);
            };
            panel.MouseLeave += (s, e) => {
                panel.BackColor = Color.White;
            };

            int yPosition = 5;

            switch (mode)
            {
                case ViewMode.TitleOnly:
                    AddTitleOnly(panel, note, ref yPosition);
                    break;
                case ViewMode.Overview:
                    AddOverview(panel, note, ref yPosition);
                    break;
                case ViewMode.Complex:
                    AddComplex(panel, note, ref yPosition);
                    break;
                case ViewMode.Full:
                    AddFull(panel, note, ref yPosition);
                    break;
            }

            // Add click handler to select note
            panel.Click += (s, e) => {
                SetSelectedNote(note);
                // Existing click handling
            };

            return panel;
        }

        private void AddTitleOnly(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label();
            lblTitle.Text = note.Title;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(32, 34, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(5, yPosition);
            panel.Controls.Add(lblTitle);
            yPosition += 25;

            var lblDate = new Label();
            lblDate.Text = note.CreatedDate.ToString("dd/MM/yyyy");
            lblDate.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblDate.ForeColor = Color.FromArgb(100, 100, 100);
            lblDate.AutoSize = true;
            lblDate.Location = new Point(5, yPosition);
            panel.Controls.Add(lblDate);

            panel.Height = 50;
        }

        private void AddOverview(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label();
            lblTitle.Text = note.Title;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(32, 34, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(5, yPosition);
            panel.Controls.Add(lblTitle);
            yPosition += 28;

            var lblCategory = new Label();
            lblCategory.Text = "Category: " + note.Category;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.ForeColor = Color.FromArgb(70, 130, 180);
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(5, yPosition);
            panel.Controls.Add(lblCategory);
            yPosition += 24;

            var lblDate = new Label();
            lblDate.Text = note.CreatedDate.ToString("dd/MM/yyyy HH:mm");
            lblDate.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblDate.ForeColor = Color.FromArgb(100, 100, 100);
            lblDate.AutoSize = true;
            lblDate.Location = new Point(5, yPosition);
            panel.Controls.Add(lblDate);

            panel.Height = 80;
        }

        private void AddComplex(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label();
            lblTitle.Text = note.Title;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(32, 34, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(5, yPosition);
            panel.Controls.Add(lblTitle);
            yPosition += 28;

            var lblCategory = new Label();
            lblCategory.Text = "Category: " + note.Category;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.ForeColor = Color.FromArgb(70, 130, 180);
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(5, yPosition);
            panel.Controls.Add(lblCategory);
            yPosition += 24;

            string preview = note.Content.Length > 100 ? note.Content.Substring(0, 100) + "..." : note.Content;
            var lblPreview = new Label();
            lblPreview.Text = preview;
            lblPreview.Font = new Font("Segoe UI", 9F);
            lblPreview.ForeColor = Color.FromArgb(60, 60, 60);
            lblPreview.AutoSize = true;
            lblPreview.MaximumSize = new Size(panel.Width - 20, 40);
            lblPreview.Location = new Point(5, yPosition);
            panel.Controls.Add(lblPreview);
            yPosition += 50;

            var lblDate = new Label();
            lblDate.Text = note.CreatedDate.ToString("dd/MM/yyyy HH:mm");
            lblDate.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblDate.ForeColor = Color.FromArgb(100, 100, 100);
            lblDate.AutoSize = true;
            lblDate.Location = new Point(5, yPosition);
            panel.Controls.Add(lblDate);

            panel.Height = 130;
        }

        private void AddFull(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label();
            lblTitle.Text = note.Title;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(32, 34, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(5, yPosition);
            panel.Controls.Add(lblTitle);
            yPosition += 30;

            var lblCategory = new Label();
            lblCategory.Text = "Category: " + note.Category;
            lblCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(70, 130, 180);
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(5, yPosition);
            panel.Controls.Add(lblCategory);
            yPosition += 26;

            var richTextBox = new RichTextBox();
            richTextBox.Text = note.Content;
            richTextBox.Font = new Font("Segoe UI", 9F);
            richTextBox.ReadOnly = true;
            richTextBox.BorderStyle = BorderStyle.None;
            richTextBox.BackColor = Color.FromArgb(250, 250, 252);
            richTextBox.Width = panel.Width - 20;
            richTextBox.Height = Math.Min(150, Math.Max(50, note.Content.Length / 50));
            richTextBox.Location = new Point(5, yPosition);
            panel.Controls.Add(richTextBox);
            yPosition += richTextBox.Height + 10;

            var lblDate = new Label();
            lblDate.Text = "التاريخ: " + note.CreatedDate.ToString("dd/MM/yyyy HH:mm");
            lblDate.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblDate.ForeColor = Color.FromArgb(100, 100, 100);
            lblDate.AutoSize = true;
            lblDate.Location = new Point(5, yPosition);
            panel.Controls.Add(lblDate);

            panel.Height = yPosition + 30;
        }

        public List<NoteItem> GetNotes()
        {
            return notes.ToList();
        }
    }
}