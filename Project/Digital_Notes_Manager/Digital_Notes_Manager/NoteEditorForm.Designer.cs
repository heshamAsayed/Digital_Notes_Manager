using System;
using System.Drawing;
using System.Windows.Forms;

namespace Digital_Notes_Manager
{
    partial class NoteEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip1 = new ToolTip(components);
            btnClose = new Button();
            btnMinimize = new Button();
            btnBold = new Button();
            btnItalic = new Button();
            btnUnderline = new Button();
            btnFontColor = new Button();
            btnBackColor = new Button();
            btnMoreFormatting = new Button();
            btnImportFromFile = new Button();
            btnSetBackground = new Button();
            btnVoiceToText = new Button();
            btnSave = new Button();
            btnAddCategory = new Button();
            openFileDialog1 = new OpenFileDialog();
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlFormatting = new Panel();
            pnlActions = new Panel();
            separatorTitle = new Panel();
            separatorCategory = new Panel();
            separatorReminder = new Panel();
            lblNoteTitle = new Label();
            lblCategory = new Label();
            lblReminder = new Label();
            lblContent = new Label();
            txtNoteTitle = new TextBox();
            txtNewCategory = new TextBox();
            rtbContent = new RichTextBox();
            categorySelector = new ComboBox();
            dtpReminder = new DateTimePicker();
            textBox1 = new TextBox();
            pnlHeader.SuspendLayout();
            pnlFormatting.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(231, 76, 60);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 57, 43);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(640, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(30, 30);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            toolTip1.SetToolTip(btnClose, "Close");
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnMinimize
            // 
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.BackColor = Color.FromArgb(52, 152, 219);
            btnMinimize.Cursor = Cursors.Hand;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Location = new Point(604, 10);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(30, 30);
            btnMinimize.TabIndex = 2;
            btnMinimize.Text = "−";
            toolTip1.SetToolTip(btnMinimize, "Minimize");
            btnMinimize.UseVisualStyleBackColor = false;
            btnMinimize.Click += btnMinimize_Click;
            // 
            // btnBold
            // 
            btnBold.BackColor = Color.FromArgb(52, 73, 94);
            btnBold.Cursor = Cursors.Hand;
            btnBold.FlatAppearance.BorderColor = Color.FromArgb(68, 85, 102);
            btnBold.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnBold.FlatStyle = FlatStyle.Flat;
            btnBold.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBold.ForeColor = Color.White;
            btnBold.Location = new Point(8, 7);
            btnBold.Name = "btnBold";
            btnBold.Size = new Size(40, 30);
            btnBold.TabIndex = 0;
            btnBold.Text = "B";
            toolTip1.SetToolTip(btnBold, "Bold (Ctrl+B)");
            btnBold.UseVisualStyleBackColor = false;
            // 
            // btnItalic
            // 
            btnItalic.BackColor = Color.FromArgb(52, 73, 94);
            btnItalic.Cursor = Cursors.Hand;
            btnItalic.FlatAppearance.BorderColor = Color.FromArgb(68, 85, 102);
            btnItalic.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnItalic.FlatStyle = FlatStyle.Flat;
            btnItalic.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            btnItalic.ForeColor = Color.White;
            btnItalic.Location = new Point(55, 7);
            btnItalic.Name = "btnItalic";
            btnItalic.Size = new Size(40, 30);
            btnItalic.TabIndex = 1;
            btnItalic.Text = "I";
            toolTip1.SetToolTip(btnItalic, "Italic (Ctrl+I)");
            btnItalic.UseVisualStyleBackColor = false;
            // 
            // btnUnderline
            // 
            btnUnderline.BackColor = Color.FromArgb(52, 73, 94);
            btnUnderline.Cursor = Cursors.Hand;
            btnUnderline.FlatAppearance.BorderColor = Color.FromArgb(68, 85, 102);
            btnUnderline.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnUnderline.FlatStyle = FlatStyle.Flat;
            btnUnderline.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
            btnUnderline.ForeColor = Color.White;
            btnUnderline.Location = new Point(102, 7);
            btnUnderline.Name = "btnUnderline";
            btnUnderline.Size = new Size(40, 30);
            btnUnderline.TabIndex = 2;
            btnUnderline.Text = "U";
            toolTip1.SetToolTip(btnUnderline, "Underline (Ctrl+U)");
            btnUnderline.UseVisualStyleBackColor = false;
            // 
            // btnFontColor
            // 
            btnFontColor.BackColor = Color.FromArgb(52, 73, 94);
            btnFontColor.Cursor = Cursors.Hand;
            btnFontColor.FlatAppearance.BorderColor = Color.FromArgb(68, 85, 102);
            btnFontColor.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnFontColor.FlatStyle = FlatStyle.Flat;
            btnFontColor.Font = new Font("Segoe UI", 10F);
            btnFontColor.ForeColor = Color.White;
            btnFontColor.Location = new Point(149, 7);
            btnFontColor.Name = "btnFontColor";
            btnFontColor.Size = new Size(40, 30);
            btnFontColor.TabIndex = 3;
            btnFontColor.Text = "🎨";
            toolTip1.SetToolTip(btnFontColor, "Font Color");
            btnFontColor.UseVisualStyleBackColor = false;
            // 
            // btnBackColor
            // 
            btnBackColor.BackColor = Color.FromArgb(52, 73, 94);
            btnBackColor.Cursor = Cursors.Hand;
            btnBackColor.FlatAppearance.BorderColor = Color.FromArgb(68, 85, 102);
            btnBackColor.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnBackColor.FlatStyle = FlatStyle.Flat;
            btnBackColor.Font = new Font("Segoe UI", 10F);
            btnBackColor.ForeColor = Color.White;
            btnBackColor.Location = new Point(196, 7);
            btnBackColor.Name = "btnBackColor";
            btnBackColor.Size = new Size(40, 30);
            btnBackColor.TabIndex = 4;
            btnBackColor.Text = "🖌";
            toolTip1.SetToolTip(btnBackColor, "Background Color");
            btnBackColor.UseVisualStyleBackColor = false;
            // 
            // btnMoreFormatting
            // 
            btnMoreFormatting.BackColor = Color.FromArgb(52, 73, 94);
            btnMoreFormatting.Cursor = Cursors.Hand;
            btnMoreFormatting.FlatAppearance.BorderColor = Color.FromArgb(68, 85, 102);
            btnMoreFormatting.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnMoreFormatting.FlatStyle = FlatStyle.Flat;
            btnMoreFormatting.Font = new Font("Segoe UI", 9F);
            btnMoreFormatting.ForeColor = Color.White;
            btnMoreFormatting.Location = new Point(243, 7);
            btnMoreFormatting.Name = "btnMoreFormatting";
            btnMoreFormatting.Size = new Size(80, 30);
            btnMoreFormatting.TabIndex = 5;
            btnMoreFormatting.Text = "More...";
            toolTip1.SetToolTip(btnMoreFormatting, "More Formatting Options");
            btnMoreFormatting.UseVisualStyleBackColor = false;
            btnMoreFormatting.Click += btnMoreFormatting_Click;
            // 
            // btnImportFromFile
            // 
            btnImportFromFile.BackColor = Color.FromArgb(58, 98, 140);
            btnImportFromFile.Cursor = Cursors.Hand;
            btnImportFromFile.FlatAppearance.BorderSize = 0;
            btnImportFromFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnImportFromFile.FlatStyle = FlatStyle.Flat;
            btnImportFromFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnImportFromFile.ForeColor = Color.White;
            btnImportFromFile.Location = new Point(15, 12);
            btnImportFromFile.Name = "btnImportFromFile";
            btnImportFromFile.Size = new Size(120, 35);
            btnImportFromFile.TabIndex = 0;
            btnImportFromFile.Text = "📂 Import File";
            toolTip1.SetToolTip(btnImportFromFile, "Import from File");
            btnImportFromFile.UseVisualStyleBackColor = false;
            // 
            // btnSetBackground
            // 
            btnSetBackground.BackColor = Color.FromArgb(58, 98, 140);
            btnSetBackground.Cursor = Cursors.Hand;
            btnSetBackground.FlatAppearance.BorderSize = 0;
            btnSetBackground.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnSetBackground.FlatStyle = FlatStyle.Flat;
            btnSetBackground.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSetBackground.ForeColor = Color.White;
            btnSetBackground.Location = new Point(145, 12);
            btnSetBackground.Name = "btnSetBackground";
            btnSetBackground.Size = new Size(100, 35);
            btnSetBackground.TabIndex = 1;
            btnSetBackground.Text = "🎨 Background";
            toolTip1.SetToolTip(btnSetBackground, "Set Background");
            btnSetBackground.UseVisualStyleBackColor = false;
            // 
            // btnVoiceToText
            // 
            btnVoiceToText.BackColor = Color.FromArgb(58, 98, 140);
            btnVoiceToText.Cursor = Cursors.Hand;
            btnVoiceToText.FlatAppearance.BorderSize = 0;
            btnVoiceToText.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnVoiceToText.FlatStyle = FlatStyle.Flat;
            btnVoiceToText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoiceToText.ForeColor = Color.White;
            btnVoiceToText.Location = new Point(255, 12);
            btnVoiceToText.Name = "btnVoiceToText";
            btnVoiceToText.Size = new Size(120, 35);
            btnVoiceToText.TabIndex = 2;
            btnVoiceToText.Text = "🎤 Voice to Text";
            toolTip1.SetToolTip(btnVoiceToText, "Voice to Text");
            btnVoiceToText.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(39, 174, 96);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 132, 71);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(540, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 3;
            btnSave.Text = "💾 Save";
            toolTip1.SetToolTip(btnSave, "Save Note (Ctrl+S)");
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnAddCategory
            // 
            btnAddCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCategory.BackColor = Color.FromArgb(70, 130, 180);
            btnAddCategory.Cursor = Cursors.Hand;
            btnAddCategory.FlatAppearance.BorderSize = 0;
            btnAddCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btnAddCategory.FlatStyle = FlatStyle.Flat;
            btnAddCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddCategory.ForeColor = Color.White;
            btnAddCategory.Location = new Point(470, 62);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(30, 25);
            btnAddCategory.TabIndex = 3;
            btnAddCategory.Text = "+";
            toolTip1.SetToolTip(btnAddCategory, "Add Category");
            btnAddCategory.UseVisualStyleBackColor = false;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(26, 35, 45);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(btnMinimize);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(680, 50);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "✏️ Note Editor";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFormatting
            // 
            pnlFormatting.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormatting.BackColor = Color.FromArgb(44, 62, 80);
            pnlFormatting.Controls.Add(btnBold);
            pnlFormatting.Controls.Add(btnItalic);
            pnlFormatting.Controls.Add(btnUnderline);
            pnlFormatting.Controls.Add(btnFontColor);
            pnlFormatting.Controls.Add(btnBackColor);
            pnlFormatting.Controls.Add(btnMoreFormatting);
            pnlFormatting.Location = new Point(20, 195);
            pnlFormatting.Name = "pnlFormatting";
            pnlFormatting.Padding = new Padding(5);
            pnlFormatting.Size = new Size(641, 45);
            pnlFormatting.TabIndex = 10;
            // 
            // pnlActions
            // 
            pnlActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlActions.BackColor = Color.FromArgb(35, 45, 60);
            pnlActions.Controls.Add(btnImportFromFile);
            pnlActions.Controls.Add(btnSetBackground);
            pnlActions.Controls.Add(btnVoiceToText);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Location = new Point(0, 460);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(680, 60);
            pnlActions.TabIndex = 13;
            // 
            // separatorTitle
            // 
            separatorTitle.BackColor = Color.FromArgb(80, 90, 100);
            separatorTitle.Location = new Point(20, 95);
            separatorTitle.Name = "separatorTitle";
            separatorTitle.Size = new Size(641, 1);
            separatorTitle.TabIndex = 3;
            // 
            // separatorCategory
            // 
            separatorCategory.BackColor = Color.FromArgb(80, 90, 100);
            separatorCategory.Location = new Point(20, 140);
            separatorCategory.Name = "separatorCategory";
            separatorCategory.Size = new Size(641, 1);
            separatorCategory.TabIndex = 6;
            // 
            // separatorReminder
            // 
            separatorReminder.BackColor = Color.FromArgb(80, 90, 100);
            separatorReminder.Location = new Point(20, 185);
            separatorReminder.Name = "separatorReminder";
            separatorReminder.Size = new Size(641, 1);
            separatorReminder.TabIndex = 9;
            // 
            // lblNoteTitle
            // 
            lblNoteTitle.AutoSize = true;
            lblNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNoteTitle.ForeColor = Color.FromArgb(236, 240, 241);
            lblNoteTitle.Location = new Point(20, 65);
            lblNoteTitle.Name = "lblNoteTitle";
            lblNoteTitle.Size = new Size(51, 15);
            lblNoteTitle.TabIndex = 1;
            lblNoteTitle.Text = "📝 Title:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(236, 240, 241);
            lblCategory.Location = new Point(20, 110);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(76, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "📂 Category:";
            // 
            // lblReminder
            // 
            lblReminder.AutoSize = true;
            lblReminder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReminder.ForeColor = Color.FromArgb(236, 240, 241);
            lblReminder.Location = new Point(20, 155);
            lblReminder.Name = "lblReminder";
            lblReminder.Size = new Size(81, 15);
            lblReminder.TabIndex = 7;
            lblReminder.Text = "⏰ Reminder:";
            // 
            // lblContent
            // 
            lblContent.AutoSize = true;
            lblContent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblContent.ForeColor = Color.FromArgb(236, 240, 241);
            lblContent.Location = new Point(20, 252);
            lblContent.Name = "lblContent";
            lblContent.Size = new Size(69, 15);
            lblContent.TabIndex = 11;
            lblContent.Text = "📄 Content:";
            // 
            // txtNoteTitle
            // 
            txtNoteTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNoteTitle.BackColor = Color.FromArgb(52, 73, 94);
            txtNoteTitle.BorderStyle = BorderStyle.FixedSingle;
            txtNoteTitle.Font = new Font("Segoe UI", 10F);
            txtNoteTitle.ForeColor = Color.White;
            txtNoteTitle.Location = new Point(100, 62);
            txtNoteTitle.Name = "txtNoteTitle";
            txtNoteTitle.RightToLeft = RightToLeft.No;
            txtNoteTitle.Size = new Size(561, 25);
            txtNoteTitle.TabIndex = 2;
            // 
            // txtNewCategory
            // 
            txtNewCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNewCategory.BackColor = Color.FromArgb(52, 73, 94);
            txtNewCategory.BorderStyle = BorderStyle.FixedSingle;
            txtNewCategory.Font = new Font("Segoe UI", 10F);
            txtNewCategory.ForeColor = Color.White;
            txtNewCategory.Location = new Point(310, 62);
            txtNewCategory.Name = "txtNewCategory";
            txtNewCategory.RightToLeft = RightToLeft.No;
            txtNewCategory.Size = new Size(150, 25);
            txtNewCategory.TabIndex = 2;
            // 
            // rtbContent
            // 
            rtbContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbContent.BackColor = Color.FromArgb(52, 73, 94);
            rtbContent.BorderStyle = BorderStyle.FixedSingle;
            rtbContent.Font = new Font("Segoe UI", 10F);
            rtbContent.ForeColor = Color.White;
            rtbContent.Location = new Point(20, 272);
            rtbContent.Name = "rtbContent";
            rtbContent.RightToLeft = RightToLeft.No;
            rtbContent.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbContent.Size = new Size(641, 180);
            rtbContent.TabIndex = 12;
            rtbContent.Text = "";
            // 
            // categorySelector
            // 
            categorySelector.BackColor = Color.FromArgb(52, 73, 94);
            categorySelector.DropDownStyle = ComboBoxStyle.DropDownList;
            categorySelector.FlatStyle = FlatStyle.Flat;
            categorySelector.Font = new Font("Segoe UI", 9F);
            categorySelector.ForeColor = Color.White;
            categorySelector.Location = new Point(100, 107);
            categorySelector.Name = "categorySelector";
            categorySelector.RightToLeft = RightToLeft.No;
            categorySelector.Size = new Size(200, 23);
            categorySelector.TabIndex = 5;
            // 
            // dtpReminder
            // 
            dtpReminder.CalendarForeColor = Color.White;
            dtpReminder.CalendarMonthBackground = Color.FromArgb(52, 73, 94);
            dtpReminder.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpReminder.Font = new Font("Segoe UI", 9F);
            dtpReminder.Format = DateTimePickerFormat.Custom;
            dtpReminder.Location = new Point(100, 152);
            dtpReminder.Name = "dtpReminder";
            dtpReminder.ShowCheckBox = true;
            dtpReminder.Size = new Size(200, 23);
            dtpReminder.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(44, 62, 80);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(323, 107);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(123, 25);
            textBox1.TabIndex = 14;
            // 
            // NoteEditorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 62, 80);
            ClientSize = new Size(680, 520);
            Controls.Add(textBox1);
            Controls.Add(pnlActions);
            Controls.Add(rtbContent);
            Controls.Add(lblContent);
            Controls.Add(pnlFormatting);
            Controls.Add(separatorReminder);
            Controls.Add(dtpReminder);
            Controls.Add(lblReminder);
            Controls.Add(separatorCategory);
            Controls.Add(categorySelector);
            Controls.Add(lblCategory);
            Controls.Add(separatorTitle);
            Controls.Add(txtNoteTitle);
            Controls.Add(lblNoteTitle);
            Controls.Add(pnlHeader);
            Controls.Add(txtNewCategory);
            Controls.Add(btnAddCategory);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "NoteEditorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "محرر الملاحظات";
            pnlHeader.ResumeLayout(false);
            pnlFormatting.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnClose;
        private Button btnMinimize;
        private Label lblNoteTitle;
        private TextBox txtNoteTitle;
        private TextBox txtNewCategory;
        private Button btnAddCategory;
        private Label lblCategory;
        private ComboBox categorySelector;
        private Label lblReminder;
        private DateTimePicker dtpReminder;
        private Panel pnlFormatting;
        private Button btnBold;
        private Button btnItalic;
        private Button btnUnderline;
        private Button btnFontColor;
        private Button btnBackColor;
        private Button btnMoreFormatting;
        private Label lblContent;
        private RichTextBox rtbContent;
        private Panel pnlActions;
        private Button btnSave;
        private Button btnImportFromFile;
        private Button btnSetBackground;
        private Button btnVoiceToText;
        private ToolTip toolTip1;
        private Panel separatorTitle;
        private Panel separatorCategory;
        private Panel separatorReminder;
        private OpenFileDialog openFileDialog1;
        private TextBox textBox1;
    }
}