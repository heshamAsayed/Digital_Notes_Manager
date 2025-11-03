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
    public partial class FormattingForm : Form
    {
        private RichTextBox targetRichTextBox;
        private string originalRtf;  // لحفظ الحالة الأصلية الكاملة للـ RichTextBox
        private bool isOkClicked = false;  // للتمييز بين OK و Cancel/X

        public FormattingForm()
        {
            InitializeComponent();
            LoadFonts();
            InitializeFormatButtons();
            this.FormClosing += FormattingForm_FormClosing;  // إضافة event للتعامل مع إغلاق الفورم (مثل X)
        }

        private void LoadFonts()
        {
            // Load system fonts into font combo box
            foreach (FontFamily font in FontFamily.Families)
            {
                cmbFonts.Items.Add(font.Name);
            }

            // Add font sizes
            for (int i = 8; i <= 72; i += 2)
            {
                cmbFontSize.Items.Add(i);
            }

            // Select default values
            cmbFonts.SelectedItem = "Segoe UI";
            cmbFontSize.SelectedItem = 10;
        }

        private void InitializeFormatButtons()
        {
            // Style buttons
            btnBold.Click += (s, e) => ApplyFontStyle(FontStyle.Bold);
            btnItalic.Click += (s, e) => ApplyFontStyle(FontStyle.Italic);
            btnUnderline.Click += (s, e) => ApplyFontStyle(FontStyle.Underline);
            btnStrikeout.Click += (s, e) => ApplyFontStyle(FontStyle.Strikeout);

            // Font size controls
            btnIncreaseFontSize.Click += (s, e) => ChangeFontSize(true);
            btnDecreaseFontSize.Click += (s, e) => ChangeFontSize(false);
            cmbFontSize.SelectedIndexChanged += (s, e) => ApplyFontSize();
            cmbFonts.SelectedIndexChanged += (s, e) => ApplyFontFamily();

            // Alignment buttons
            btnAlignLeft.Click += (s, e) => ApplyAlignment(HorizontalAlignment.Left);
            btnAlignCenter.Click += (s, e) => ApplyAlignment(HorizontalAlignment.Center);
            btnAlignRight.Click += (s, e) => ApplyAlignment(HorizontalAlignment.Right);

            // Color buttons
            btnTextColor.Click += (s, e) => ShowColorDialog(true);
            btnTextBackColor.Click += (s, e) => ShowColorDialog(false);
        }

        private void ApplyFontStyle(FontStyle style)
        {
            if (targetRichTextBox != null && targetRichTextBox.SelectionFont != null)
            {
                Font currentFont = targetRichTextBox.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ style;
                targetRichTextBox.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);

                // تحديث الـ buttons لتعكس الاستايل الجديد فورًا
                UpdateStyleButtons();
            }
        }

        private void ChangeFontSize(bool increase)
        {
            if (targetRichTextBox != null && targetRichTextBox.SelectionFont != null)
            {
                Font currentFont = targetRichTextBox.SelectionFont;
                float newSize = currentFont.Size;
                if (increase)
                    newSize = Math.Min(72, newSize + 2);
                else
                    newSize = Math.Max(8, newSize - 2);

                targetRichTextBox.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);

                // Update combo box
                cmbFontSize.Text = newSize.ToString();
            }
        }

        private void ApplyFontSize()
        {
            if (targetRichTextBox != null && targetRichTextBox.SelectionFont != null && cmbFontSize.SelectedItem != null)
            {
                Font currentFont = targetRichTextBox.SelectionFont;
                float newSize = float.Parse(cmbFontSize.SelectedItem.ToString());
                targetRichTextBox.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);
            }
        }

        private void ApplyFontFamily()
        {
            if (targetRichTextBox != null && targetRichTextBox.SelectionFont != null && cmbFonts.SelectedItem != null)
            {
                Font currentFont = targetRichTextBox.SelectionFont;
                string newFamily = cmbFonts.SelectedItem.ToString();
                targetRichTextBox.SelectionFont = new Font(newFamily, currentFont.Size, currentFont.Style);
            }
        }

        private void ApplyAlignment(HorizontalAlignment alignment)
        {
            if (targetRichTextBox != null)
            {
                targetRichTextBox.SelectionAlignment = alignment;

                // تحديث الـ alignment buttons لتعكس الاختيار الجديد فورًا
                UpdateAlignmentButtons();
            }
        }

        private void ShowColorDialog(bool isTextColor)
        {
            if (targetRichTextBox != null)
            {
                using (ColorDialog colorDialog = new ColorDialog())
                {
                    if (colorDialog.ShowDialog() == DialogResult.OK)
                    {
                        if (isTextColor)
                        {
                            targetRichTextBox.SelectionColor = colorDialog.Color;
                            btnTextColor.BackColor = colorDialog.Color;
                        }
                        else
                        {
                            targetRichTextBox.SelectionBackColor = colorDialog.Color;
                            btnTextBackColor.BackColor = colorDialog.Color;
                        }
                    }
                }
            }
        }

        public void SetTargetRichTextBox(RichTextBox rtb)
        {
            targetRichTextBox = rtb;

            // حفظ الحالة الأصلية الكاملة (Rtf) في originalRtf للتراجع إذا لزم
            if (rtb != null)
            {
                originalRtf = rtb.Rtf ?? "";  // حفظ الـ Rtf الكامل كـ string (سهل التراجع عنه)
            }

            // Update controls to reflect current selection
            if (rtb.SelectionFont != null)
            {
                cmbFonts.Text = rtb.SelectionFont.FontFamily.Name;
                cmbFontSize.Text = rtb.SelectionFont.Size.ToString();

                // Update style buttons
                UpdateStyleButtons();

                // Update alignment buttons
                UpdateAlignmentButtons();

                // Update color buttons
                btnTextColor.BackColor = rtb.SelectionColor;
                btnTextBackColor.BackColor = rtb.SelectionBackColor;
            }
        }

        // دالة مساعدة لتحديث الـ style buttons بناءً على الـ selection الحالي
        private void UpdateStyleButtons()
        {
            if (targetRichTextBox?.SelectionFont != null)
            {
                btnBold.BackColor = targetRichTextBox.SelectionFont.Bold ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnItalic.BackColor = targetRichTextBox.SelectionFont.Italic ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnUnderline.BackColor = targetRichTextBox.SelectionFont.Underline ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnStrikeout.BackColor = targetRichTextBox.SelectionFont.Strikeout ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
            }
        }

        // دالة مساعدة لتحديث الـ alignment buttons بناءً على الـ selection الحالي
        private void UpdateAlignmentButtons()
        {
            if (targetRichTextBox != null)
            {
                btnAlignLeft.BackColor = targetRichTextBox.SelectionAlignment == HorizontalAlignment.Left ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnAlignCenter.BackColor = targetRichTextBox.SelectionAlignment == HorizontalAlignment.Center ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnAlignRight.BackColor = targetRichTextBox.SelectionAlignment == HorizontalAlignment.Right ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // لا تحذف originalRtf هنا، فقط أعد الـ Rtf الأصلي وأغلق
            if (targetRichTextBox != null && !string.IsNullOrEmpty(originalRtf))
            {
                targetRichTextBox.Rtf = originalRtf;  // تراجع إلى الحالة الأصلية
            }
            isOkClicked = false;  // للتأكيد على التراجع
            this.Close();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // التغييرات بالفعل مطبقة فورًا، فلا حاجة لفعل شيء إضافي غير الحذف من الذاكرة وإغلاق
            originalRtf = null;  // حذف الحالة الأصلية (التغييرات محفوظة نهائيًا)
            isOkClicked = true;
            this.Close();
        }

        // Event للتعامل مع إغلاق الفورم (مثل الضغط على X)
        private void FormattingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isOkClicked)
            {
                // إذا لم يكن OK، تراجع إلى الأصلي
                if (targetRichTextBox != null && !string.IsNullOrEmpty(originalRtf))
                {
                    targetRichTextBox.Rtf = originalRtf;
                }
            }
            // إذا كان OK، التغييرات محفوظة بالفعل
        }
    }
}