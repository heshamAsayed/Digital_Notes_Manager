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

        public FormattingForm()
        {
            InitializeComponent();
            LoadFonts();
            InitializeFormatButtons();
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
            
            // Update controls to reflect current selection
            if (rtb.SelectionFont != null)
            {
                cmbFonts.Text = rtb.SelectionFont.FontFamily.Name;
                cmbFontSize.Text = rtb.SelectionFont.Size.ToString();

                // Update style buttons
                btnBold.BackColor = rtb.SelectionFont.Bold ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnItalic.BackColor = rtb.SelectionFont.Italic ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnUnderline.BackColor = rtb.SelectionFont.Underline ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnStrikeout.BackColor = rtb.SelectionFont.Strikeout ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);

                // Update alignment buttons
                btnAlignLeft.BackColor = rtb.SelectionAlignment == HorizontalAlignment.Left ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnAlignCenter.BackColor = rtb.SelectionAlignment == HorizontalAlignment.Center ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);
                btnAlignRight.BackColor = rtb.SelectionAlignment == HorizontalAlignment.Right ? Color.FromArgb(70, 130, 180) : Color.FromArgb(60, 60, 65);

                // Update color buttons
                btnTextColor.BackColor = rtb.SelectionColor;
                btnTextBackColor.BackColor = rtb.SelectionBackColor;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
