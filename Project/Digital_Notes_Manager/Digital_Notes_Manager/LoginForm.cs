using Digital_Notes_Manager.Valaidation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
//using System.Runtime.InteropServices;

namespace Digital_Notes_Manager
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm form = new RegisterForm();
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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtEmail.Focus();
        }

        private void lblPaswd_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtPaswd.Focus();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        //private void btnShowORHide_Click(object sender, EventArgs e)
        //{
        //    btnShowORHide.FlatStyle = FlatStyle.Flat;
        //    btnShowORHide.FlatAppearance.BorderSize = 0;
        //    btnShowORHide.BackColor = Color.Transparent;
        //    btnShowORHide.sizem

        //    if (!bool.Parse(btnShowORHide.Tag!.ToString()!))
        //    {
        //        btnShowORHide.Tag = true;
        //        btnShowORHide.Image = Properties.Resources.hide;
        //        txtPaswd.UseSystemPasswordChar = false;
        //    }
        //    else
        //    {
        //        btnShowORHide.Tag = false;
        //        btnShowORHide.Image = Properties.Resources.view;
        //        txtPaswd.UseSystemPasswordChar = true;
        //    }
        //}

        private void PictBoxShowOrHide_Click(object sender, EventArgs e)
        {
            if (!bool.Parse(PictBoxShowOrHide.Tag!.ToString()!))
            {
                PictBoxShowOrHide.Tag = true;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.hide;
                txtPaswd.UseSystemPasswordChar = false;
                //txtPaswd.PasswordChar = Password
            }
            else
            {
                PictBoxShowOrHide.Tag = false;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.view;
                txtPaswd.UseSystemPasswordChar = true;
            }

        }

        private void btnForgetPaswd_Click(object sender, EventArgs e)
        {
            using (var forgotPwdForm = new ForgotPasswordForm())
            {
                if (forgotPwdForm.ShowDialog() == DialogResult.OK)
                {
                    string email = forgotPwdForm.Email;
                    
                    // TODO: Generate and send verification code to email
                    string verificationCode = GenerateVerificationCode();
                    // SendVerificationCodeByEmail(email, verificationCode);

                    using (var verificationForm = new VerificationCodeForm(email))
                    {
                        if (verificationForm.ShowDialog() == DialogResult.OK)
                        {
                            string enteredCode = verificationForm.EnteredCode;
                            
                            // TODO: Replace with actual verification
                            if (enteredCode == verificationCode)
                            {
                                MessageBox.Show("Code verified successfully!\nPlease log in with your credentials.", 
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Invalid verification code. Please try again.", 
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private string GenerateVerificationCode()
        {
            // Generate a 6-digit verification code
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}
