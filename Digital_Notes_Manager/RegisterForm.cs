using Digital_Notes_Manager.Models;
using Digital_Notes_Manager.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager
{
    public partial class RegisterForm : Form
    {
        DigitalNotesManagerSystemDBContext _context;

        public RegisterForm(ContainerForm containerForm)
        {
            InitializeComponent();
            _context = new DigitalNotesManagerSystemDBContext();
            lblImage.LinkClicked += ImageUpload_Click;
            txtImageFile.MouseDown += ImageUpload_Click;
            this.containerForm = containerForm;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtName.Text.Any(char.IsDigit) || txtName.Text.IsNullOrEmpty())
            {
                lblErrorName.Text = "The Name Can't Contain Numbers or Symbols.";
                lblErrorName.Visible = true;
            }
            else
            {
                lblErrorName.Visible = false;
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            string username = txtEmail.Text.Split($"@").First().Trim();
            if (!txtEmail.Text.Contains("@"))
            {
                lblErrorEmail.Text = "The Email Must Contain a '@'!";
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
                }
            }
        }

        private void txtPaswd_TextChanged(object sender, EventArgs e)
        {
            lblErrorPassword.Text = "Password must be at least 8 characters long.";
            if (txtPaswd.Text.Length < 8)
            {
                lblErrorPassword.Visible = true;
            }
            else
            {
                lblErrorPassword.Visible = false;
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            if (txtPhone.Text.Any(char.IsLetter))
            {
                lblErrorPhone.Text = "The Phone Number Cannot Contain Letters";
                lblErrorPhone.Visible = true;
            }
            else if (txtPhone.Text.Length > 0 && txtPhone.Text.Length < 11)
            {
                lblErrorPhone.Text = "Phone Number Must Be At Least 11 Digits";
                lblErrorPhone.Visible = true;
            }
            else
            {
                lblErrorPhone.Visible = false;
            }
        }

        private void txtImageFile_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtImageFile.Text))
            {
                string extension = txtImageFile.Text.Split('.').Last().ToLower();
                string[] validExtensions = { "jpg", "jpeg", "png", "bmp", "gif", "tiff", "tif", "webp", "ico" };

                if (!validExtensions.Contains(extension))
                {
                    lblErrorImageFile.Text = "Invalid Image Format";
                    lblErrorImageFile.Visible = true;
                }
                else
                {
                    lblErrorImageFile.Visible = false;
                }
            }

            AdjustTextBoxSize(txtImageFile);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            LoginForm form = new LoginForm(containerForm);
            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            ContainerForm.PanelForm.Controls.Clear();
            ContainerForm.PanelForm.Controls.Add(form);
            form.Show();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            panel1.Width = this.Width / 3;
            pictureBox1.Width = panel1.Width;
            btnRegister.Left = (panel1.Width - btnRegister.Width) / 2;
            if (this.WindowState == FormWindowState.Maximized)
            {
                FormLogin.Left = (this.Width - FormLogin.Width) / 3 + panel1.Width;
                FormLogin.Top = (panel1.Height - FormLogin.Height) / 2;
            }
            else
            {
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

            if (OpenFileDialogRegister.ShowDialog() == DialogResult.OK)
            {
                FileImgaePath = OpenFileDialogRegister.FileName;
                txtImageFile.Text = FileImgaePath.Split($"\\").Last();
            }
        }

        //private void btnSubmit_Click(object sender, EventArgs e)
        //{
        //    if (!IsFormValid()) return;

        //    try
        //    {
        //        var newUser = new User
        //        {
        //            Name = txtName.Text.Trim(),
        //            Email = txtEmail.Text.ToLower().Trim(),
        //            Password = txtPaswd.Text,
        //            Phone = txtPhone.Text.Trim(),
        //            ImagePath = FileImgaePath,
        //            IsNewUser = true
        //        };
        //        //Notifications.Notfy("this Try side before context add ", this);


        //        _context.Users.Add(newUser);
        //        _context.SaveChanges();


        //        // أعد تحميل اليوزر من نفس الـ context
        //        var registeredUser = _context.Users
        //            .FirstOrDefault(u => u.Email == newUser.Email);


        //        if (registeredUser != null)
        //        {

        //            //Notifications.Notfy("this If in Try side ", this);
        //            // انتقل للـ LoginForm ومرر اليوزر
        //            LoginForm form = new LoginForm(registeredUser, _context);
 
        //            form.Dock = DockStyle.Fill;
        //            form.TopLevel = false;
        //                ContainerForm.PanelForm.Controls.Clear();
        //                ContainerForm.PanelForm.Controls.Add(form);
        //                //ContainerForm.PanelForm.Refresh();
        //                form.Show();

        //        }
        //        else
        //        {
        //            MessageBox.Show("error in save User");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //Notifications.Notfy("this catch side ", this);
        //        Notifications.Notify("this catch =>   Registration Failed: " + ex.Message, this, NotificationType.Error);
        //    }
        //}

        private async void btnSubmit_Click(object sender, EventArgs e)
{
    if (!IsFormValid()) return;

    try
    {
        var newUser = new User
        {
            Name = txtName.Text.Trim(),
            Email = txtEmail.Text.ToLower().Trim(),
            Password = txtPaswd.Text.Trim(),  // أضفت Trim() هنا علشان التوافق مع اللوجن (شوف النقطة 2)
            Phone = txtPhone.Text.Trim(),
            ImagePath = FileImgaePath,
            IsNewUser = true
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();  // غيرتها لـ async
        _context.SaveChanges();

                // أعد تحميل اليوزر async
        var registeredUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == newUser.Email);

        if (registeredUser != null)
        {
            LoginForm form = new LoginForm(registeredUser,ref _context, containerForm);
            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            ContainerForm.PanelForm.Controls.Clear();
            ContainerForm.PanelForm.Controls.Add(form);
            form.Show();
        }
        else
        {
            MessageBox.Show("error in save User");
        }
    }
    catch (Exception ex)
    {
        Notifications.Notify("Registration Failed: " + ex.Message, this, NotificationType.Error);
    }
}
        ContainerForm containerForm;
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
                lblErrorPassword.Text = "Password Field is Required";
                lblErrorPassword.Visible = true;
                valid = false;
            }

            return valid;
        }

        private void PictBoxShowOrHide_Click(object sender, EventArgs e)
        {
            if (!bool.Parse(PictBoxShowOrHide.Tag.ToString()))
            {
                PictBoxShowOrHide.Tag = true;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.hide;
                txtPaswd.PasswordChar = '\0';
            }
            else
            {
                PictBoxShowOrHide.Tag = false;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.view;
                txtPaswd.PasswordChar = '*';
            }
        }

        private void AdjustTextBoxSize(TextBox textBox)
        {
            Size size = TextRenderer.MeasureText(textBox.Text, textBox.Font);
            textBox.Width = size.Width + 10;
            textBox.Height = size.Height + 10;
        }
    }
}
