using Digital_Notes_Manager.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
//using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Digital_Notes_Manager
{
    public partial class RegisterForm : Form
    {

        DigitalNotesManagerSystemDBContext _context;
        public RegisterForm()
        {
            InitializeComponent();
            _context = new DigitalNotesManagerSystemDBContext();
            lblImage.LinkClicked += ImageUpload_Click;
            //txtImageFile.MouseClick += ImageUpload_Click;
            txtImageFile.MouseDown += ImageUpload_Click;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            LoginForm form = new LoginForm();
            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            MaInForm.PanelForm.Controls.Clear();
            MaInForm.PanelForm.Controls.Add(form);
            form.Show();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            panel1.Width = this.Width / 3;
            pictureBox1.Width = panel1.Width;
            btnRegister.Left = (panel1.Width - btnRegister.Width) / 2;
            if (this.WindowState == FormWindowState.Maximized)
            {
                // the 3 is under the test for edit the panel1.Width to dynamic value
                FormLogin.Left = (this.Width - FormLogin.Width) / 3 + panel1.Width;
                FormLogin.Top = (panel1.Height - FormLogin.Height) / 2;// + panel1.Height;
                //FormLogin.Top = Screen.PrimaryScreen.WorkingArea.Height / 2 - this.Height / 2;
            }
            else
            {
                //FormLogin.Left = this.ClientSize.Width / 2 - FormLogin.Width / 2;
                FormLogin.Left = panel1.Width + this.Width / 10;
                FormLogin.Top = this.ClientSize.Height / 2 - FormLogin.Height / 2;
            }
        }

        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtEmail.Focus();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtName.Focus();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtPaswd.Focus();
        }

        private void linkLabel6_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtPhone.Focus();
        }



        private string FileImgaePath;
        private void ImageUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialogRegister.Title = "Select Profile Picture";
            OpenFileDialogRegister.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.tif;*.webp;*.ico";
            //OpenFileDialogRegister.ShowDialog()

            if (OpenFileDialogRegister.ShowDialog() == DialogResult.OK)
            {
                FileImgaePath = OpenFileDialogRegister.FileName;
                txtImageFile.Text = FileImgaePath.Split($"\\").Last();
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            string username = txtEmail.Text.Split($"@").First().Trim();
            if (!txtEmail.Text.Contains("@"))
            {
                lblErrorEmail.Text = " The Email Must be Contain a '@' !";
                lblErrorEmail.Visible = true;
            }
            else
            {

                if (username.Length < 3 || username.Any(char.IsWhiteSpace) || username.Any(char.IsPunctuation) || username.IsNullOrEmpty())
                {
                    lblErrorEmail.Text = "Invalid Email";
                    lblErrorEmail.Visible = true;
                }
                else
                {
                    lblErrorEmail.Visible = false;
                    //lblErrorEmail.Text = " The Email Must be Contain a '@' !";
                }
                //lblErrorEmail.Visible = false;
            }
        }

        private void txtPaswd_TextChanged(object sender, EventArgs e)
        {
            lblErrorPassword.Text = "Password must be at least 8 characters long.";
            if (txtPaswd.Text.Length < 8)
                lblErrorPassword.Visible = true;
            else
                lblErrorPassword.Visible = false;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtName.Text.Any(char.IsDigit) || txtName.Text.IsNullOrEmpty())
            {
                lblErrorName.Text = "The Name Can't Contian a Numbers of Symbols.";
                lblErrorName.Visible = true;
            }
            else
                lblErrorName.Visible = false;


        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            if (txtPhone.Text.Any(char.IsLetter) || txtPhone.Text.IsNullOrEmpty())
            {
                lblErrorPhone.Text = "The Phone Not Correct.";
                lblErrorPhone.Visible = true;
            }
            else
                lblErrorPhone.Visible = false;
        }
        private void AdjustTextBoxSize(TextBox textBox)
        {
            // Search this what do do it?
            //using (Graphics g = textBox.CreateGraphics())
            //{
            //    SizeF size = g.MeasureString(textBox.Text, textBox.Font);
            //    textBox.Width = (int)size.Width + 10; // Adding some padding
            //}
            Size size = TextRenderer.MeasureText(textBox.Text, textBox.Font);
            textBox.Width = size.Width + 10;
            textBox.Height = size.Height + 10;
        }
        private void txtImageFile_TextChanged(object sender, EventArgs e)
        {
            string extin = txtImageFile.Text.Split($".").Last();
            if (!new string[] { "jpg", "jpeg", "png", "bmp", "gif", "tiff", "tif", "webp", "ico" }.Contains(extin.ToLower()))
                lblErrorImageFile.Visible = true;
            else
                lblErrorImageFile.Visible = false;

            AdjustTextBoxSize(txtImageFile);
        }

        private bool IsFormValid()
        {
            bool valid = true;
            if (lblErrorEmail.Visible || lblErrorPassword.Visible || lblErrorName.Visible || lblErrorPhone.Visible || lblErrorImageFile.Visible)
                valid = false;
            if (!(txtPaswd.Text.Any(char.IsDigit) &&
                txtPaswd.Text.Any(char.IsUpper) &&
                txtPaswd.Text.Any(char.IsLower) &&
                txtPaswd.Text.Any(ch => !Char.IsLetterOrDigit(ch))))
            {
                lblErrorPassword.Text = "Password must contain at least one digit, one uppercase letter, one lowercase letter, and one special character.";
                lblErrorPassword.Visible = true;
                valid = false;
            }


            if (txtName.Text == string.Empty)
            {
                lblErrorName.Text = "Name Field is Required";
                lblErrorName.Visible = true;
                valid = false;
            }
            if (txtEmail.Text == string.Empty)
            {
                lblErrorEmail.Text = "Email Field is Required";
                lblErrorEmail.Visible = true;
                valid = false;
            }
            if (txtPaswd.Text == string.Empty)
            {
                //lblErrorPassword.Text = null;
                lblErrorPassword.Text = "Password Field is Required";
                lblErrorPassword.Visible = true;
                valid = false;
            }


            if (!valid)
                return false;
            else
                return true;
        }


        //private async void Notfy(string message)
        //{
        private async void Notfy(string message)
        {
            ///      This is Notification For NotifyIcon in Windows Form Application
            //NotifyIcon notifyIcon = new NotifyIcon();
            //notifyIcon.Icon = SystemIcons.Information;
            //notifyIcon.BalloonTipTitle = "Registration Status";
            //notifyIcon.BalloonTipText = message;
            //notifyIcon.Visible = true;
            //notifyIcon.ShowBalloonTip(3000);
            //// Dispose the NotifyIcon after showing the balloon tip
            //Task.Delay(4000).ContinueWith(t => notifyIcon.Dispose());

            Label msgLabel = new Label();
            msgLabel.Text = message;
            msgLabel.AutoSize = true;
            //msgLabel.BackColor = Color.FromArgb(40, 40, 40); 
            msgLabel.BackColor = Color.FromArgb(150, 0, 0, 0); // أسود شبه شفاف
            msgLabel.ForeColor = Color.White;
            msgLabel.Font = new System.Drawing.Font("Segoe UI", 11, FontStyle.Bold);
            msgLabel.Padding = new Padding(15, 8, 15, 8);
            msgLabel.BorderStyle = BorderStyle.FixedSingle;
            //msgLabel.

            // وضعها في منتصف الفورم
            msgLabel.Location = new Point(
                (this.ClientSize.Width - msgLabel.PreferredWidth) / 2,
                (this.ClientSize.Height - msgLabel.PreferredHeight) / 2
            );

            // إضافتها للفورم
            this.Controls.Add(msgLabel);
            msgLabel.BringToFront();

            // انتظار ثانيتين
            await Task.Delay(2000);

            // إزالتها
            this.Controls.Remove(msgLabel);
            msgLabel.Dispose();

        }



        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (IsFormValid())
            {
                _context.Users.Add(new Models.User
                {
                    Name = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Password = txtPaswd.Text,
                    Phone = txtPhone.Text.Trim(),
                    ImagePath = FileImgaePath
                });

                try
                {
                    _context.SaveChanges();
                    LoginForm form = new LoginForm();
                    form.Dock = DockStyle.Fill;
                    form.TopLevel = false;
                    MaInForm.PanelForm.Controls.Clear();
                    MaInForm.PanelForm.Controls.Add(form);
                    form.Show();
                    Notfy("Registration Successful!");
                }
                catch (Exception ex)
                {
                    Notfy("Registration Failed! Error: " + ex.Message);
                }
            }
            else
            {
                Notfy("Please correct the errors in the form.");
            }
        }

        private void PictBoxShowOrHide_Click(object sender, EventArgs e)
        {
            if (!bool.Parse(PictBoxShowOrHide.Tag!.ToString()!))
            {
                PictBoxShowOrHide.Tag = true;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.hide;
                //txtPaswd.UseSystemPasswordChar = false;
                txtPaswd.PasswordChar = '\0';
            }
            else
            {
                PictBoxShowOrHide.Tag = false;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.view;
                txtPaswd.PasswordChar = '*';
                //txtPaswd.UseSystemPasswordChar = true;
            }
        }
    }
}
