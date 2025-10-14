using System;
using System.Drawing;
using System.Windows.Forms;

namespace Digital_Notes_Manager
{
    public partial class VerificationCodeForm : Form
    {
        public string EnteredCode { get; private set; }
        private string userEmail;

        public VerificationCodeForm(string email)
        {
            this.userEmail = email;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = 0.75;
            this.StartPosition = FormStartPosition.CenterParent;
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Size = new Size(400, 300);  // Increased form size
            
            Label lblInfo = new Label
            {
                Text = $"Verification code has been sent to:\n{MaskEmail(userEmail)}",
                Location = new Point(50, 40),  // Adjusted position
                Width = 300,  // Increased width
                Height = 40
            };

            Label lblCode = new Label
            {
                Text = "Enter verification code:",
                Location = new Point(50, 100),  // Adjusted position
                AutoSize = true
            };

            TextBox txtCode = new TextBox
            {
                Location = new Point(50, 130),  // Adjusted position
                Width = 300,  // Increased width
                Name = "txtCode",
                Font = new Font(this.Font.FontFamily, 12)  // Increased font size
            };

            Button btnVerify = new Button
            {
                Text = "Verify",
                Location = new Point(50, 180),  // Adjusted position
                Width = 140,  // Increased width
                Height = 35  // Increased height
            };
            
            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(210, 180),  // Adjusted position
                Width = 140,  // Increased width
                Height = 35  // Increased height
            };

            btnVerify.Click += (s, e) => 
            {
                if (string.IsNullOrWhiteSpace(txtCode.Text))
                {
                    MessageBox.Show("Please enter the verification code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.EnteredCode = txtCode.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { lblInfo, lblCode, txtCode, btnVerify, btnCancel });
        }

        private string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return string.Empty;
            
            var parts = email.Split('@');
            if (parts.Length != 2) return email;

            var name = parts[0];
            var domain = parts[1];
            
            if (name.Length <= 3) return email;
            
            return $"{name.Substring(0, 2)}{"*".PadLeft(name.Length - 2, '*')}@{domain}";
        }
    }
}