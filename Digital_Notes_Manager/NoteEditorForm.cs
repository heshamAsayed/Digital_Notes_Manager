using Digital_Notes_Manager.Models;
using Digital_Notes_Manager.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager
{
    public partial class NoteEditorForm : Form
    {
        private readonly DigitalNotesManagerSystemDBContext context;
        private Note currentNote;
        private bool isNewNote;
        private int currentUserId;

        // Constructor for new note
        public NoteEditorForm(int userId)
        {
            InitializeComponent();
            context = new DigitalNotesManagerSystemDBContext();
            isNewNote = true;
            currentUserId = userId;
            LoadCategories();
            UpdateFormTextToEnglish();
            InitializeFormatButtons();
            InitializeCategoryControls();
        }

        // Constructor for editing existing note
        public NoteEditorForm(Note note)
        {
            InitializeComponent();
            context = new DigitalNotesManagerSystemDBContext();
            isNewNote = false;
            currentUserId = note.UserId;
            currentNote = context.Notes.Include(n => n.Category).FirstOrDefault(n => n.Id == note.Id && n.UserId == note.UserId);
            if (currentNote == null)
            {
                MessageBox.Show("Note not found for editing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            LoadCategories();
            LoadNoteData();
            UpdateFormTextToEnglish();
            InitializeFormatButtons();
            InitializeCategoryControls();
        }

        private void InitializeCategoryControls()
        {
            txtNewCategory.PlaceholderText = "New category...";
            btnAddCategory.Click += btnAddCategory_Click;
            //AddCategoryQuckly.Click += btnAddCategory_Click;

            // Optional: Add category on Enter key press
            txtNewCategory.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    AddNewCategory();
                }
            };
        }

        private void UpdateFormTextToEnglish()
        {
            // Update form title and main labels
            this.Text = "Note Editor";
            lblTitle.Text = "✏️ Note Editor";
            lblNoteTitle.Text = "📝 Title:";
            lblCategory.Text = "📂 Category:";
            lblReminder.Text = "⏰ Reminder:";
            lblContent.Text = "📄 Content:";
            btnMoreFormatting.Text = "More...";

            // Update bottom buttons
            btnImportFromFile.Text = "📂 Import File";
            btnSetBackground.Text = "🎨 Background";
            btnVoiceToText.Text = "🎤 Voice to Text";
            btnSave.Text = "💾 Save";

            // Set all controls to left-to-right
            this.RightToLeft = RightToLeft.No;
            txtNoteTitle.RightToLeft = RightToLeft.No;
            categorySelector.RightToLeft = RightToLeft.No;
            rtbContent.RightToLeft = RightToLeft.No;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            // Custom header painting if needed
            // Currently just handling the event to remove the error
        }

        private void LoadCategories()
        {
            try
            {
                var categories = context.Categories.Where(c => c.UserId == currentUserId).ToList();
                categorySelector.Items.Clear();
                categorySelector.Items.Add("Uncategorized");
                categorySelector.Items.AddRange(categories.Select(c => c.Name).ToArray());
                categorySelector.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNoteData()
        {
            if (currentNote != null)
            {
                txtNoteTitle.Text = currentNote.Title;
                rtbContent.Rtf = currentNote.ContentRtf;
                if (currentNote.Category != null)
                {
                    int index = categorySelector.Items.IndexOf(currentNote.Category.Name);
                    if (index >= 0)
                        categorySelector.SelectedIndex = index;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new DigitalNotesManagerSystemDBContext())
                {
                    // ✅ التحقق من العنوان
                    if (string.IsNullOrWhiteSpace(txtNoteTitle.Text))
                    {
                        MessageBox.Show("Please enter a title for the note.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // ✅ تحديد الفئة المختارة من ComboBox
                    string selectedCategoryName = categorySelector.SelectedItem?.ToString();
                    Category selectedCategory = null;

                    if (!string.IsNullOrWhiteSpace(selectedCategoryName) && selectedCategoryName != "Uncategorized")
                    {
                        selectedCategory = context.Categories
                            .FirstOrDefault(c => c.Name.ToLower() == selectedCategoryName.ToLower() && c.UserId == currentUserId);

                        if (selectedCategory == null)
                        {
                            selectedCategory = new Category
                            {
                                Name = selectedCategoryName,
                                UserId = currentUserId
                            };
                            context.Categories.Add(selectedCategory);
                            context.SaveChanges(); // لازم هنا علشان ناخد الـ ID
                        }
                    }

                    // ✅ حفظ النوت (جديدة أو تعديل)
                    if (isNewNote || currentNote == null)
                    {
                        // 🆕 نوت جديدة
                        var note = new Note
                        {
                            Title = txtNoteTitle.Text.Trim(),
                            ContentRtf = rtbContent.Rtf ?? "",
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now,
                            UserId = currentUserId,
                            CategoryId = selectedCategory?.Id
                        };

                        context.Notes.Add(note);
                        context.SaveChanges(); // ✅ حفظ النوت الجديدة
                    }
                    else
                    {
                        // 🔄 تعديل نوت موجودة
                        var existingNote = context.Notes
                            .Include(n => n.Category)
                            .FirstOrDefault(n => n.Id == currentNote.Id);

                        if (existingNote != null)
                        {
                            // ✅ تحديث البيانات
                            existingNote.Title = txtNoteTitle.Text.Trim();
                            existingNote.ContentRtf = rtbContent.Rtf ?? "";
                            existingNote.ModifiedDate = DateTime.Now;

                            // ✅ تحديث الـ CategoryId (ممكن يتغير أو يكون null)
                            existingNote.CategoryId = selectedCategory?.Id;

                            // ✅ حفظ التعديلات
                            context.SaveChanges();
                        }
                        else
                        {
                            MessageBox.Show("⚠️ Note not found!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    MessageBox.Show("✅ Note saved successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ تحديث العرض
                    var mainForm = Application.OpenForms.OfType<MainForm_Dashboard>().FirstOrDefault();
                    mainForm?.RefreshNotes();

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                string inner = ex.InnerException?.Message ?? "";
                MessageBox.Show($"❌ Error saving note:\n{ex.Message}\n{inner}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (rtbContent.Text != null && rtbContent.Text != "")
            {

                if (MessageBox.Show("Are you sure you want to close without saving?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;
            }
            this.Close();
        }

        private void btnMoreFormatting_Click(object sender, EventArgs e)
        {
            FormattingForm formattingForm = new FormattingForm();
            formattingForm.SetTargetRichTextBox(rtbContent);
            formattingForm.StartPosition = FormStartPosition.Manual;
            formattingForm.Location = new Point(this.Location.X + 50, this.Location.Y + 50);
            formattingForm.ShowDialog();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void InitializeFormatButtons()
        {
            btnBold.Click += btnBold_Click;
            btnItalic.Click += btnItalic_Click;
            btnUnderline.Click += btnUnderline_Click;
            btnFontColor.Click += btnFontColor_Click;
            btnBackColor.Click += btnBackColor_Click;
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            if (rtbContent.SelectionFont != null)
            {
                Font currentFont = rtbContent.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Bold;
                rtbContent.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            if (rtbContent.SelectionFont != null)
            {
                Font currentFont = rtbContent.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Italic;
                rtbContent.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (rtbContent.SelectionFont != null)
            {
                Font currentFont = rtbContent.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Underline;
                rtbContent.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void btnFontColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = rtbContent.SelectionColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    rtbContent.SelectionColor = colorDialog.Color;
                }
            }
        }

        private void btnBackColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = rtbContent.SelectionBackColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    rtbContent.SelectionBackColor = colorDialog.Color;
                }
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            AddNewCategory();
            //MainForm_Dashboard obj = new MainForm_Dashboard();
            //obj.BtnAddCategory_ClickProperty(sender, e);
        }

        private void AddNewCategory()
        {
            // 1. تأكد من أن النص مش فاضي
            if (string.IsNullOrWhiteSpace(txtNewCategory.Text))
                return;

            string newCategoryName = txtNewCategory.Text.Trim();

            try
            {
                // 2. تحقق إذا كان الاسم موجود بالفعل في الـ ComboBox
                if (categorySelector.Items.Contains(newCategoryName))
                {
                    // موجود → بس نختاره
                    categorySelector.SelectedItem = newCategoryName;
                    Notifications.Notify($"Category \"{newCategoryName}\" is already selected.", this, NotificationType.Info);
                }
                else
                {
                    // مش موجود → نضيفه في الداتابيز
                    var newCategory = new Category
                    {
                        Name = newCategoryName,
                        UserId = currentUserId  // ربط الفئة بالمستخدم الحالي
                    };

                    context.Categories.Add(newCategory);
                    context.SaveChanges();

                    // نضيفه في الـ ComboBox ونختاره
                    categorySelector.Items.Add(newCategoryName);
                    categorySelector.SelectedItem = newCategoryName;

                    // إشعار نجاح الإضافة
                    Notifications.Notify($"Category \"{newCategoryName}\" added successfully!", this, NotificationType.Success);
                }

                // 3. ننظف الـ TextBox في النهاية
                txtNewCategory.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void categorySelector_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNewCategory_TextChanged(object sender, EventArgs e)
        {
            string filterText = txtNewCategory.Text.Trim();

            // إذا فاضي → اعرض كل الفئات
            if (string.IsNullOrEmpty(filterText))
            {
                LoadAllCategoriesIntoSelector();
                return;
            }

            try
            {
                // استخدم EF.Functions.Like للبحث (يدعم SQL Server)
                var matchingCategories = context.Categories
                    .Where(c => c.UserId == currentUserId &&
                                EF.Functions.Like(c.Name, $"%{filterText}%"))
                    .OrderBy(c => c.Name)
                    .Select(c => c.Name)
                    .ToList();

                // امسح الـ ComboBox وأضف النتايج
                categorySelector.Items.Clear();
                foreach (string name in matchingCategories)
                {
                    categorySelector.Items.Add(name);
                }

                // اختار أول نتيجة (اختياري)
                if (categorySelector.Items.Count > 0)
                {
                    categorySelector.SelectedIndex = 0;
                }

                // افتح القايمة تلقائيًا
                categorySelector.DroppedDown = true;

                // احفظ المؤشر في النهاية
                txtNewCategory.SelectionStart = txtNewCategory.Text.Length;
            }
            catch (Exception ex)
            {
                // لو في مشكلة في الـ DB، نعمل fallback للـ Client Evaluation
                LoadAllCategoriesIntoSelector(); // أو نعرض رسالة خطأ
            }
        }
        private void LoadAllCategoriesIntoSelector()
        {
            var allCategories = context.Categories
                .Where(c => c.UserId == currentUserId)
                .OrderBy(c => c.Name)
                .Select(c => c.Name)
                .ToList();

            categorySelector.Items.Clear();
            foreach (string name in allCategories)
            {
                categorySelector.Items.Add(name);
            }

            if (categorySelector.Items.Count > 0)
            {
                categorySelector.SelectedIndex = 0;
            }
        }
    }
}