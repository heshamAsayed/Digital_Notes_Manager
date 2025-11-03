using System;
using System.Drawing;
using System.Windows.Forms;

namespace Digital_Notes_Manager
{
    public partial class ForgotPasswordForm : Form
    {
        public string Email { get; private set; }

        public ForgotPasswordForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = 0.75;
            this.StartPosition = FormStartPosition.CenterParent;
            //InitializeCustomComponents();
            InitializeComponent();

        }

        private void InitializeCustomComponents()
        {
            this.Size = new Size(300, 150);

            Label lblEmail = new Label
            {
                Text = "Enter your email:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            TextBox txtEmail = new TextBox
            {
                Location = new Point(20, 45),
                Width = 260,
                Name = "txtEmail"
            };

            Button btnSubmit = new Button
            {
                Text = "Send Code",
                Location = new Point(20, 80),
                Width = 100,
                Height = 30
            };

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(130, 80),
                Width = 100,
                Height = 30
            };

            btnSubmit.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Please enter your email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Email = txtEmail.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { lblEmail, txtEmail, btnSubmit, btnCancel });
        }

        private void InitializeComponent()
        {
            InitializeComponent();

        }
    }
}