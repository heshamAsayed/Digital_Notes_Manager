using System.Drawing;
using System.Windows.Forms;

namespace Digital_Notes_Manager
{
    partial class FormattingForm : Form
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
            groupBoxFont = new GroupBox();
            cmbFonts = new ComboBox();
            lblFontSize = new Label();
            cmbFontSize = new ComboBox();
            btnIncreaseFontSize = new Button();
            btnDecreaseFontSize = new Button();
            groupBoxStyle = new GroupBox();
            btnBold = new Button();
            btnItalic = new Button();
            btnUnderline = new Button();
            btnStrikeout = new Button();
            groupBoxAlignment = new GroupBox();
            btnAlignLeft = new Button();
            btnAlignCenter = new Button();
            btnAlignRight = new Button();
            panelTop = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            panelContent = new Panel();
            groupBoxTextColors = new GroupBox();
            btnTextColor = new Button();
            btnTextBackColor = new Button();
            groupBoxFont.SuspendLayout();
            groupBoxStyle.SuspendLayout();
            groupBoxAlignment.SuspendLayout();
            panelTop.SuspendLayout();
            panelContent.SuspendLayout();
            groupBoxTextColors.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxFont
            // 
            groupBoxFont.BackColor = Color.FromArgb(45, 45, 48);
            groupBoxFont.Controls.Add(cmbFonts);
            groupBoxFont.Controls.Add(lblFontSize);
            groupBoxFont.Controls.Add(cmbFontSize);
            groupBoxFont.Controls.Add(btnIncreaseFontSize);
            groupBoxFont.Controls.Add(btnDecreaseFontSize);
            groupBoxFont.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBoxFont.ForeColor = Color.FromArgb(220, 220, 220);
            groupBoxFont.Location = new Point(10, 10);
            groupBoxFont.Name = "groupBoxFont";
            groupBoxFont.Size = new Size(200, 130);
            groupBoxFont.TabIndex = 0;
            groupBoxFont.TabStop = false;
            groupBoxFont.Text = "Font";
            // 
            // cmbFonts
            // 
            cmbFonts.BackColor = Color.FromArgb(60, 60, 65);
            cmbFonts.Font = new Font("Segoe UI", 9F);
            cmbFonts.ForeColor = Color.White;
            cmbFonts.Location = new Point(10, 25);
            cmbFonts.Name = "cmbFonts";
            cmbFonts.Size = new Size(180, 23);
            cmbFonts.TabIndex = 0;
            // 
            // lblFontSize
            // 
            lblFontSize.Font = new Font("Segoe UI", 9F);
            lblFontSize.ForeColor = Color.FromArgb(220, 220, 220);
            lblFontSize.Location = new Point(10, 60);
            lblFontSize.Name = "lblFontSize";
            lblFontSize.Size = new Size(59, 20);
            lblFontSize.TabIndex = 1;
            lblFontSize.Text = "Font Size";
            lblFontSize.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbFontSize
            // 
            cmbFontSize.BackColor = Color.FromArgb(60, 60, 65);
            cmbFontSize.Font = new Font("Segoe UI", 9F);
            cmbFontSize.ForeColor = Color.White;
            cmbFontSize.Location = new Point(87, 60);
            cmbFontSize.Name = "cmbFontSize";
            cmbFontSize.Size = new Size(103, 23);
            cmbFontSize.TabIndex = 2;
            // 
            // btnIncreaseFontSize
            // 
            btnIncreaseFontSize.BackColor = Color.FromArgb(70, 130, 180);
            btnIncreaseFontSize.FlatStyle = FlatStyle.Flat;
            btnIncreaseFontSize.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIncreaseFontSize.ForeColor = Color.White;
            btnIncreaseFontSize.Location = new Point(10, 89);
            btnIncreaseFontSize.Name = "btnIncreaseFontSize";
            btnIncreaseFontSize.Size = new Size(85, 32);
            btnIncreaseFontSize.TabIndex = 2;
            btnIncreaseFontSize.Text = "A+";
            btnIncreaseFontSize.UseVisualStyleBackColor = false;
            // 
            // btnDecreaseFontSize
            // 
            btnDecreaseFontSize.BackColor = Color.FromArgb(70, 130, 180);
            btnDecreaseFontSize.FlatStyle = FlatStyle.Flat;
            btnDecreaseFontSize.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnDecreaseFontSize.ForeColor = Color.White;
            btnDecreaseFontSize.Location = new Point(105, 89);
            btnDecreaseFontSize.Name = "btnDecreaseFontSize";
            btnDecreaseFontSize.Size = new Size(85, 32);
            btnDecreaseFontSize.TabIndex = 3;
            btnDecreaseFontSize.Text = "A-";
            btnDecreaseFontSize.UseVisualStyleBackColor = false;
            // 
            // groupBoxStyle
            // 
            groupBoxStyle.BackColor = Color.FromArgb(45, 45, 48);
            groupBoxStyle.Controls.Add(btnBold);
            groupBoxStyle.Controls.Add(btnItalic);
            groupBoxStyle.Controls.Add(btnUnderline);
            groupBoxStyle.Controls.Add(btnStrikeout);
            groupBoxStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBoxStyle.ForeColor = Color.FromArgb(220, 220, 220);
            groupBoxStyle.Location = new Point(220, 10);
            groupBoxStyle.Name = "groupBoxStyle";
            groupBoxStyle.Size = new Size(200, 130);
            groupBoxStyle.TabIndex = 1;
            groupBoxStyle.TabStop = false;
            groupBoxStyle.Text = "Style";
            // 
            // btnBold
            // 
            btnBold.BackColor = Color.FromArgb(60, 60, 65);
            btnBold.FlatStyle = FlatStyle.Flat;
            btnBold.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            btnBold.ForeColor = Color.White;
            btnBold.Location = new Point(10, 25);
            btnBold.Name = "btnBold";
            btnBold.Size = new Size(80, 40);
            btnBold.TabIndex = 0;
            btnBold.Text = "Bold";
            btnBold.UseVisualStyleBackColor = false;
            // 
            // btnItalic
            // 
            btnItalic.BackColor = Color.FromArgb(60, 60, 65);
            btnItalic.FlatStyle = FlatStyle.Flat;
            btnItalic.Font = new Font("Segoe UI", 7.5F, FontStyle.Italic);
            btnItalic.ForeColor = Color.White;
            btnItalic.Location = new Point(100, 25);
            btnItalic.Name = "btnItalic";
            btnItalic.Size = new Size(80, 40);
            btnItalic.TabIndex = 1;
            btnItalic.Text = "Italic";
            btnItalic.UseVisualStyleBackColor = false;
            // 
            // btnUnderline
            // 
            btnUnderline.BackColor = Color.FromArgb(60, 60, 65);
            btnUnderline.FlatStyle = FlatStyle.Flat;
            btnUnderline.Font = new Font("Segoe UI", 7.5F, FontStyle.Underline);
            btnUnderline.ForeColor = Color.White;
            btnUnderline.Location = new Point(10, 81);
            btnUnderline.Name = "btnUnderline";
            btnUnderline.Size = new Size(80, 40);
            btnUnderline.TabIndex = 2;
            btnUnderline.Text = "Underline";
            btnUnderline.UseVisualStyleBackColor = false;
            // 
            // btnStrikeout
            // 
            btnStrikeout.BackColor = Color.FromArgb(60, 60, 65);
            btnStrikeout.FlatStyle = FlatStyle.Flat;
            btnStrikeout.Font = new Font("Segoe UI", 7.5F, FontStyle.Strikeout);
            btnStrikeout.ForeColor = Color.White;
            btnStrikeout.Location = new Point(100, 81);
            btnStrikeout.Name = "btnStrikeout";
            btnStrikeout.Size = new Size(80, 40);
            btnStrikeout.TabIndex = 3;
            btnStrikeout.Text = "Strike";
            btnStrikeout.UseVisualStyleBackColor = false;
            // 
            // groupBoxAlignment
            // 
            groupBoxAlignment.BackColor = Color.FromArgb(45, 45, 48);
            groupBoxAlignment.Controls.Add(btnAlignLeft);
            groupBoxAlignment.Controls.Add(btnAlignCenter);
            groupBoxAlignment.Controls.Add(btnAlignRight);
            groupBoxAlignment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBoxAlignment.ForeColor = Color.FromArgb(220, 220, 220);
            groupBoxAlignment.Location = new Point(430, 10);
            groupBoxAlignment.Name = "groupBoxAlignment";
            groupBoxAlignment.Size = new Size(200, 68);
            groupBoxAlignment.TabIndex = 2;
            groupBoxAlignment.TabStop = false;
            groupBoxAlignment.Text = "Alignment";
            // 
            // btnAlignLeft
            // 
            btnAlignLeft.BackColor = Color.FromArgb(60, 60, 65);
            btnAlignLeft.FlatStyle = FlatStyle.Flat;
            btnAlignLeft.Font = new Font("Segoe UI", 8F);
            btnAlignLeft.ForeColor = Color.White;
            btnAlignLeft.Location = new Point(4, 24);
            btnAlignLeft.Name = "btnAlignLeft";
            btnAlignLeft.Size = new Size(60, 36);
            btnAlignLeft.TabIndex = 0;
            btnAlignLeft.Text = "Left";
            btnAlignLeft.UseVisualStyleBackColor = false;
            // 
            // btnAlignCenter
            // 
            btnAlignCenter.BackColor = Color.FromArgb(60, 60, 65);
            btnAlignCenter.FlatStyle = FlatStyle.Flat;
            btnAlignCenter.Font = new Font("Segoe UI", 8F);
            btnAlignCenter.ForeColor = Color.White;
            btnAlignCenter.Location = new Point(69, 24);
            btnAlignCenter.Name = "btnAlignCenter";
            btnAlignCenter.Size = new Size(60, 36);
            btnAlignCenter.TabIndex = 1;
            btnAlignCenter.Text = "Center";
            btnAlignCenter.UseVisualStyleBackColor = false;
            // 
            // btnAlignRight
            // 
            btnAlignRight.BackColor = Color.FromArgb(60, 60, 65);
            btnAlignRight.FlatStyle = FlatStyle.Flat;
            btnAlignRight.Font = new Font("Segoe UI", 8F);
            btnAlignRight.ForeColor = Color.White;
            btnAlignRight.Location = new Point(134, 24);
            btnAlignRight.Name = "btnAlignRight";
            btnAlignRight.Size = new Size(60, 36);
            btnAlignRight.TabIndex = 2;
            btnAlignRight.Text = "Right";
            btnAlignRight.UseVisualStyleBackColor = false;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(32, 33, 36);
            panelTop.Controls.Add(btnOk);
            panelTop.Controls.Add(btnCancel);
            panelTop.Dock = DockStyle.Bottom;
            panelTop.Location = new Point(0, 163);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(650, 37);
            panelTop.TabIndex = 1;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(70, 130, 180);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(380, 0);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(90, 37);
            btnOk.TabIndex = 0;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(180, 50, 50);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(176, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 37);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panelContent
            // 
            panelContent.Controls.Add(groupBoxFont);
            panelContent.Controls.Add(groupBoxStyle);
            panelContent.Controls.Add(groupBoxAlignment);
            panelContent.Controls.Add(groupBoxTextColors);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(650, 163);
            panelContent.TabIndex = 0;
            // 
            // groupBoxTextColors
            // 
            groupBoxTextColors.BackColor = Color.FromArgb(45, 45, 48);
            groupBoxTextColors.Controls.Add(btnTextColor);
            groupBoxTextColors.Controls.Add(btnTextBackColor);
            groupBoxTextColors.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBoxTextColors.ForeColor = Color.FromArgb(220, 220, 220);
            groupBoxTextColors.Location = new Point(430, 80);
            groupBoxTextColors.Name = "groupBoxTextColors";
            groupBoxTextColors.Size = new Size(200, 60);
            groupBoxTextColors.TabIndex = 3;
            groupBoxTextColors.TabStop = false;
            groupBoxTextColors.Text = "Colors";
            // 
            // btnTextColor
            // 
            btnTextColor.BackColor = Color.Red;
            btnTextColor.Cursor = Cursors.Hand;
            btnTextColor.FlatAppearance.BorderColor = Color.DarkRed;
            btnTextColor.FlatStyle = FlatStyle.Flat;
            btnTextColor.Font = new Font("Segoe UI", 8.5F);
            btnTextColor.ForeColor = Color.White;
            btnTextColor.Location = new Point(14, 22);
            btnTextColor.Name = "btnTextColor";
            btnTextColor.Size = new Size(85, 29);
            btnTextColor.TabIndex = 10;
            btnTextColor.Text = "Text Color";
            btnTextColor.UseVisualStyleBackColor = false;
            // 
            // btnTextBackColor
            // 
            btnTextBackColor.BackColor = Color.Yellow;
            btnTextBackColor.Cursor = Cursors.Hand;
            btnTextBackColor.FlatAppearance.BorderColor = Color.Goldenrod;
            btnTextBackColor.FlatStyle = FlatStyle.Flat;
            btnTextBackColor.Font = new Font("Segoe UI", 8.5F);
            btnTextBackColor.ForeColor = Color.Black;
            btnTextBackColor.Location = new Point(109, 22);
            btnTextBackColor.Name = "btnTextBackColor";
            btnTextBackColor.Size = new Size(85, 29);
            btnTextBackColor.TabIndex = 11;
            btnTextBackColor.Text = "Back Color";
            btnTextBackColor.UseVisualStyleBackColor = false;
            // 
            // FormattingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 33, 36);
            ClientSize = new Size(650, 200);
            Controls.Add(panelContent);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormattingForm";
            StartPosition = FormStartPosition.CenterParent;
            groupBoxFont.ResumeLayout(false);
            groupBoxStyle.ResumeLayout(false);
            groupBoxAlignment.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            groupBoxTextColors.ResumeLayout(false);
            ResumeLayout(false);
        }

        // GroupBoxes
        private GroupBox groupBoxFont;
        private GroupBox groupBoxStyle;
        private GroupBox groupBoxAlignment;

        // Font Controls
        private ComboBox cmbFonts;
        private Button btnIncreaseFontSize;
        private Button btnDecreaseFontSize;
        private Label lblFontSize;
        private ComboBox cmbFontSize;

        // Style Buttons
        private Button btnBold;
        private Button btnItalic;
        private Button btnUnderline;
        private Button btnStrikeout;

        // Alignment Buttons
        private Button btnAlignLeft;
        private Button btnAlignCenter;
        private Button btnAlignRight;

        // Panel & Action Buttons
        private Panel panelTop;
        private Button btnOk;
        private Button btnCancel;
        private Panel panelContent;
        // Color Buttons
        private GroupBox groupBoxTextColors;
        private Button btnTextColor;
        private Button btnTextBackColor;

    }
}