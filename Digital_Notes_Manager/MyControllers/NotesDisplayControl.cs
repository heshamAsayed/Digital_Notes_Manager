using Digital_Notes_Manager.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Digital_Notes_Manager.MyControllers
{
    public class NotesDisplayControl : UserControl
    {
        private FlowLayoutPanel flowLayoutPanel;
        private List<NoteItem> notes = new List<NoteItem>();
        private ViewMode currentViewMode = ViewMode.Overview;
        private DisplayLayout currentLayout = DisplayLayout.List;
        private NoteItem selectedNote;

        // Events for Edit and Delete actions
        public event EventHandler<int> OnEditNote;
        public event EventHandler<int> OnDeleteNote;

        public enum ViewMode
        {
            TitleOnly = 0,
            Overview = 1,
            Complex = 2,
            Full = 3
        }

        public enum DisplayLayout
        {
            List = 0,
            Grid = 1
        }

        public ViewMode CurrentViewMode
        {
            get => currentViewMode;
            private set => currentViewMode = value;
        }

        public DisplayLayout CurrentLayout
        {
            get => currentLayout;
            set => currentLayout = value;
        }

        public class NoteItem
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Content { get; set; }
            public string Category { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime? ModifiedDate { get; set; }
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
            this.flowLayoutPanel.BackColor = Color.FromArgb(240, 242, 245);
            this.flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
            this.flowLayoutPanel.WrapContents = true;
            this.flowLayoutPanel.Padding = new Padding(20, 20, 20, 60);

            this.Controls.Add(this.flowLayoutPanel);
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Center align the content
            this.flowLayoutPanel.Resize += CenterAlignNotes;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        public void CenterAlignNotes(object sender, EventArgs e)
        {
            if (currentLayout == DisplayLayout.Grid && notes.Count > 0)
            {
                int availableWidth = flowLayoutPanel.ClientSize.Width - flowLayoutPanel.Padding.Horizontal;
                int minWidth = 260;
                int maxWidth = 350;
                int spacing = 15;

                int cardsPerRow = Math.Max(1, (availableWidth + spacing) / (minWidth + spacing));
                int cardWidth = Math.Min(maxWidth, (availableWidth - (spacing * (cardsPerRow - 1))) / cardsPerRow);
                cardWidth = Math.Max(minWidth, cardWidth);

                int totalRowWidth = (cardWidth * cardsPerRow) + (spacing * (cardsPerRow - 1));
                int leftPadding = Math.Max(20, (availableWidth - totalRowWidth) / 2 + 20);

                flowLayoutPanel.Padding = new Padding(leftPadding, 20, 20, 60);
            }
        }

        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;

            // Handle resize to update note widths
            this.Resize += (s, e) => RefreshDisplay(currentViewMode, currentLayout);
        }

        public void AddNote(int id, string title, string category, string content, DateTime createdDate, DateTime? modifiedDate = null)
        {
            notes.Add(new NoteItem
            {
                Id = id,
                Title = title,
                Category = category,
                Content = content,
                CreatedDate = createdDate,
                ModifiedDate = modifiedDate
            });
        }

        public void SetNotes(List<NotesDisplayControl.NoteItem> notesList)
        {
            notes = notesList ?? new List<NoteItem>();
        }

        public void RefreshDisplay(ViewMode mode, DisplayLayout layout)
        {
            currentViewMode = mode;
            currentLayout = layout;
            flowLayoutPanel.Controls.Clear();

            if (layout == DisplayLayout.Grid)
            {
                flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
                flowLayoutPanel.WrapContents = true;
            }
            else
            {
                flowLayoutPanel.FlowDirection = FlowDirection.TopDown;
                flowLayoutPanel.WrapContents = false;
                flowLayoutPanel.Padding = new Padding(20, 20, 20, 60);
            }

             //List<NoteItem> note2;
            //MainForm_Dashboard obj = new MainForm_Dashboard();
            //int OrderNumber = obj.OrderNumberMethod();
            //if (OrderNumber == 1)
            //    note2 = notes.OrderBy(x => x.Title).ToList();
            //else if(OrderNumber == 2)
            //    note2 = notes.OrderBy(x => x.Category).ToList();
            //else if(OrderNumber == 3)
            //    note2 = notes.OrderBy(x => x.CreatedDate).ToList();
            //else
            //    note2 = notes.OrderBy(x => x.Content.Length).ToList();


            foreach (var note in notes)
            {
                var noteControl = CreateNoteControl(note, mode, layout);
                flowLayoutPanel.Controls.Add(noteControl);
            }

            // Trigger centering calculation
            if (layout == DisplayLayout.Grid)
            {
                CenterAlignNotes(null, null);
            }
        }

        public void RefreshDisplay(ViewMode mode)
        {
            RefreshDisplay(mode, currentLayout);
        }

        public NoteItem GetSelectedNote()
        {
            return selectedNote;
        }

        private void SetSelectedNote(NoteItem note)
        {
            selectedNote = note;
        }

        public Control CreateNoteControl(NoteItem note, ViewMode mode, DisplayLayout layout)
        {
            var panel = new Panel();

            if (layout == DisplayLayout.Grid)
            {
                // Responsive width calculation
                int availableWidth = flowLayoutPanel.ClientSize.Width - flowLayoutPanel.Padding.Horizontal;
                int minWidth = 260;
                int maxWidth = 350;
                int spacing = 15;

                // Calculate cards per row
                int cardsPerRow = Math.Max(1, (availableWidth + spacing) / (minWidth + spacing));
                int cardWidth = Math.Min(maxWidth, (availableWidth - (spacing * (cardsPerRow - 1))) / cardsPerRow);
                cardWidth = Math.Max(minWidth, cardWidth);

                panel.Width = cardWidth;
                panel.Height = GetHeightForMode(mode);
                panel.Margin = new Padding(0, 0, 15, 15);
            }
            else
            {
                // List mode
                int availableWidth = flowLayoutPanel.ClientSize.Width - flowLayoutPanel.Padding.Horizontal - 25;
                panel.Width = Math.Max(280, availableWidth);
                panel.AutoSize = false;
                panel.Height = GetHeightForMode(mode);
                panel.Margin = new Padding(0, 0, 0, 12);
            }

            panel.BorderStyle = BorderStyle.None;
            panel.BackColor = Color.White;
            panel.Padding = new Padding(15);
            panel.Cursor = Cursors.Hand;

            // Enhanced shadow and border
            panel.Paint += (s, e) =>
            {
                var rect = panel.ClientRectangle;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Soft shadow
                using (var shadowPath = GetRoundedRect(new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 2, rect.Height - 2), 8))
                {
                    using (var shadowBrush = new SolidBrush(Color.FromArgb(18, 0, 0, 0)))
                    {
                        e.Graphics.FillPath(shadowBrush, shadowPath);
                    }
                }

                // Main body
                using (var path = GetRoundedRect(new Rectangle(rect.X, rect.Y, rect.Width - 3, rect.Height - 3), 8))
                {
                    using (var brush = new SolidBrush(panel.BackColor))
                    {
                        e.Graphics.FillPath(brush, path);
                    }

                    using (var pen = new Pen(Color.FromArgb(215, 220, 225), 1))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }

                // Accent line
                using (var accentBrush = new SolidBrush(GetCategoryColor(((NoteItem)panel.Tag).Category)))
                {
                    var accentRect = new Rectangle(8, 10, 4, rect.Height - 22);
                    using (var accentPath = GetRoundedRect(accentRect, 2))
                    {
                        e.Graphics.FillPath(accentBrush, accentPath);
                    }
                }
            };

            // Hover effect
            panel.MouseEnter += (s, e) => {
                panel.BackColor = Color.FromArgb(249, 250, 251);
                panel.Invalidate();
            };
            panel.MouseLeave += (s, e) => {
                panel.BackColor = Color.White;
                panel.Invalidate();
            };

            // Action buttons
            var actionPanel = new Panel
            {
                Width = panel.Width - 30,
                Height = 35,
                BackColor = Color.Transparent,
                Dock = DockStyle.Bottom
            };

            var btnEdit = CreateActionButton("✏️ Edit", Color.FromArgb(52, 152, 219), 0);
            btnEdit.Click += (s, e) => OnEditNote?.Invoke(this, note.Id);
            actionPanel.Controls.Add(btnEdit);

            var btnDelete = CreateActionButton("🗑️ Delete", Color.FromArgb(231, 76, 60), btnEdit.Width + 7);
            btnDelete.Click += (s, e) => OnDeleteNote?.Invoke(this, note.Id);
            actionPanel.Controls.Add(btnDelete);

            panel.Controls.Add(actionPanel);
            panel.Tag = note;

            int yPosition = 10;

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

            panel.Click += (s, e) => SetSelectedNote(note);

            return panel;
        }

        private Button CreateActionButton(string text, Color color, int xPosition)
        {
            var btn = new Button
            {
                Text = text,
                Width = 92,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(xPosition, 0)
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.15f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(color, 0.1f);

            return btn;
        }

        private int GetHeightForMode(ViewMode mode)
        {
            switch (mode)
            {
                case ViewMode.TitleOnly: return 110;
                case ViewMode.Overview: return 155;
                case ViewMode.Complex: return 205;
                case ViewMode.Full: return 285;
                default: return 155;
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        private Color GetCategoryColor(string category)
        {
            if (string.IsNullOrEmpty(category))
                return Color.FromArgb(149, 165, 166);

            int hash = category.GetHashCode();

            Color[] colors = new Color[]
            {
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(155, 89, 182),
                Color.FromArgb(46, 204, 113),
                Color.FromArgb(241, 196, 15),
                Color.FromArgb(230, 126, 34),
                Color.FromArgb(231, 76, 60),
                Color.FromArgb(26, 188, 156),
                Color.FromArgb(142, 68, 173)
            };

            return colors[Math.Abs(hash) % colors.Length];
        }

        private void AddTitleOnly(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label
            {
                Text = note.Title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Width = panel.Width - 42,
                Height = 30,
                Location = new Point(19, yPosition),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lblTitle);
            yPosition += 35;

            var lblDate = new Label
            {
                Text = $"📅 {note.CreatedDate:dd MMM yyyy}",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(149, 165, 166),
                AutoSize = true,
                Location = new Point(19, yPosition)
            };
            panel.Controls.Add(lblDate);
        }

        private void AddOverview(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label
            {
                Text = note.Title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Width = panel.Width - 42,
                Height = 30,
                Location = new Point(19, yPosition),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lblTitle);
            yPosition += 34;

            var categoryBadge = new Label
            {
                Text = $"  {note.Category}  ",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = GetCategoryColor(note.Category),
                AutoSize = true,
                Location = new Point(19, yPosition),
                Padding = new Padding(8, 4, 8, 4)
            };
            panel.Controls.Add(categoryBadge);
            yPosition += 31;

            var lblDate = new Label
            {
                Text = $"📅 Created: {note.CreatedDate:dd MMM yyyy, HH:mm}",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(149, 165, 166),
                AutoSize = true,
                Location = new Point(19, yPosition)
            };
            panel.Controls.Add(lblDate);
            yPosition += 19;

            if (note.ModifiedDate.HasValue)
            {
                var lblModified = new Label
                {
                    Text = $"✏️ Modified: {note.ModifiedDate.Value:dd MMM yyyy, HH:mm}",
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    AutoSize = true,
                    Location = new Point(19, yPosition)
                };
                panel.Controls.Add(lblModified);
            }
        }

        private void AddComplex(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label
            {
                Text = note.Title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Width = panel.Width - 42,
                Height = 30,
                Location = new Point(19, yPosition),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lblTitle);
            yPosition += 34;

            var categoryBadge = new Label
            {
                Text = $"  {note.Category}  ",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = GetCategoryColor(note.Category),
                AutoSize = true,
                Location = new Point(19, yPosition),
                Padding = new Padding(8, 4, 8, 4)
            };
            panel.Controls.Add(categoryBadge);
            yPosition += 34;

            string plainText = StripRtf(note.Content);
            string preview = plainText.Length > 80 ? plainText.Substring(0, 80) + "..." : plainText;

            var lblPreview = new Label
            {
                Text = preview,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = false,
                Width = panel.Width - 42,
                Height = 48,
                Location = new Point(19, yPosition)
            };
            panel.Controls.Add(lblPreview);
            yPosition += 52;

            var lblDate = new Label
            {
                Text = $"📅 {note.CreatedDate:dd MMM yyyy, HH:mm}",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(149, 165, 166),
                AutoSize = true,
                Location = new Point(19, yPosition)
            };
            panel.Controls.Add(lblDate);
        }

        private void AddFull(Panel panel, NoteItem note, ref int yPosition)
        {
            var lblTitle = new Label
            {
                Text = note.Title,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Width = panel.Width - 42,
                Height = 35,
                Location = new Point(19, yPosition),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lblTitle);
            yPosition += 39;

            var categoryBadge = new Label
            {
                Text = $"  📁 {note.Category}  ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = GetCategoryColor(note.Category),
                AutoSize = true,
                Location = new Point(19, yPosition),
                Padding = new Padding(10, 5, 10, 5)
            };
            panel.Controls.Add(categoryBadge);
            yPosition += 37;

            var separator = new Panel
            {
                Height = 1,
                Width = panel.Width - 42,
                BackColor = Color.FromArgb(220, 220, 225),
                Location = new Point(19, yPosition)
            };
            panel.Controls.Add(separator);
            yPosition += 11;

            string plainText = StripRtf(note.Content);
            var richTextBox = new RichTextBox
            {
                Text = plainText,
                Font = new Font("Segoe UI", 9F),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(250, 251, 252),
                Width = panel.Width - 42,
                Height = 92,
                Location = new Point(19, yPosition)
            };
            panel.Controls.Add(richTextBox);
            yPosition += 100;

            var lblDate = new Label
            {
                Text = $"📅 Created: {note.CreatedDate:dd MMMM yyyy, HH:mm}",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(19, yPosition)
            };
            panel.Controls.Add(lblDate);
            yPosition += 18;

            if (note.ModifiedDate.HasValue)
            {
                var lblModified = new Label
                {
                    Text = $"✏️ Last Modified: {note.ModifiedDate.Value:dd MMMM yyyy, HH:mm}",
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(127, 140, 141),
                    AutoSize = true,
                    Location = new Point(19, yPosition)
                };
                panel.Controls.Add(lblModified);
            }
        }

        private string StripRtf(string rtf)
        {
            try
            {
                if (string.IsNullOrEmpty(rtf) || !rtf.StartsWith("{\\rtf"))
                    return rtf;

                using (var richTextBox = new RichTextBox())
                {
                    richTextBox.Rtf = rtf;
                    return richTextBox.Text;
                }
            }
            catch
            {
                return rtf;
            }
        }

        public List<NoteItem> GetNotes()
        {
            return notes.ToList();
        }

        public void ClearNotes()
        {
            notes.Clear();
            flowLayoutPanel.Controls.Clear();
        }
    }
}