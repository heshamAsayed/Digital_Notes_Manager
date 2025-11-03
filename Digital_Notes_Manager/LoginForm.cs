using Digital_Notes_Manager.Models;
using Digital_Notes_Manager.Utilities;
using Digital_Notes_Manager.Valaidation;
using Microsoft.EntityFrameworkCore;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Digital_Notes_Manager.Models;
namespace Digital_Notes_Manager
{
    public partial class LoginForm : Form
    {
        DigitalNotesManagerSystemDBContext context;
        ContainerForm containerform;
        User? cureentUser;
        public LoginForm()
        {
            InitializeComponent();
            context = new DigitalNotesManagerSystemDBContext();
            //cureentUser = null;

        }
        public LoginForm(User? user, ref DigitalNotesManagerSystemDBContext? context ,ContainerForm container)
        {
            InitializeComponent();
            this.context = new DigitalNotesManagerSystemDBContext(); 
            cureentUser =(User)user!;
            txtEmail.Text = cureentUser.Email;
            txtPaswd.Text = cureentUser.Password;
            containerform = container;
        }

        /// <summary>
        /// Constructor with message: shows a notification when the login form is opened.
        /// </summary>
        //public LoginForm(string message, User? user, DigitalNotesManagerSystemDBContext? context) : this(user, ref context)
        //{
        //    Notifications.Notify(message, this,NotificationType.Success);
        //}

        /// <summary>
        /// Constructor with ContainerForm reference for navigation between forms.
        /// </summary>
        public LoginForm(ContainerForm from) : this()
        {
            containerform = from;
        }


        /// <summary>
        /// Handles login button click: disables the button, performs async login using EF Core,
        /// updates UI after completion, and opens the dashboard if credentials are valid.
        /// </summary>
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                ToggleLoginButton(false); // Disable button and show loading text

                //await Task.Yield();

                // ===== Use EF Core async method directly for non-blocking DB call =====
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Email == txtEmail.Text.Trim() && u.Password == txtPaswd.Text.Trim());

                //var user = GetUserAsync(txtEmail.Text.Trim(), txtPaswd.Text.Trim());
                if (user != null)
                {
                    OpenDashboard(user);
                }
                else
                {
                    Notifications.Notify("Invalid email or password", this,NotificationType.Error);
                }
            }
            catch (Exception ex)
            {
                Notifications.Notify($"Login error: {ex.Message}", this,NotificationType.Error);
            }
            finally
            {
                ToggleLoginButton(true); // Re-enable button after operation
            }
        }

        /// <summary>
        /// Validates that email and password fields are not empty.
        /// </summary>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPaswd.Text))
            {
                Notifications.Notify("Please enter both email and password.", this,NotificationType.Warning);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Enables or disables the login button and updates its text for loading feedback.
        /// </summary>
        private void ToggleLoginButton(bool enabled)
        {
            btnLogin.Text = enabled ? "Log in" : "Logging in...";
            btnLogin.Enabled = enabled;
        }
        /// <summary>
        /// Opens the main dashboard form for the logged-in user and hides the login form.
        /// </summary>
        private void OpenDashboard(User user)
        {
            MainForm_Dashboard dashboard;
            if (user.IsNewUser)
            {
                user.IsNewUser = false;
                context.SaveChanges();
                dashboard = new MainForm_Dashboard(user, "Welcome You, ");
            }
            else
                dashboard = new MainForm_Dashboard(user, "Welcome back, ");
            dashboard.WindowState = FormWindowState.Maximized;
            dashboard.FormBorderStyle = FormBorderStyle.None;
            dashboard.StartPosition = FormStartPosition.CenterScreen;

            containerform.Hide();// hide ConatinerForm
            this.Close();
            dashboard.Show();
        }

        /// <summary>
        /// Handles the Register button click: opens the registration form inside the container panel.
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm form = new RegisterForm(containerform);
            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            ContainerForm.PanelForm.Controls.Clear();
            ContainerForm.PanelForm.Controls.Add(form);
            form.Show();
        }

        /// <summary>
        /// Adjusts the layout of the login form dynamically when resized.
        /// </summary>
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

        /// <summary>
        /// Focuses the email textbox when the link label is clicked.
        /// </summary>
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtEmail.Focus();
        }

        /// <summary>
        /// Focuses the password textbox when the password label link is clicked.
        /// </summary>
        private void lblPaswd_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtPaswd.Focus();
        }

        /// <summary>
        /// Handles changes to the email textbox (for potential validation or live feedback).
        /// </summary>
        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            // Add any validation logic here if needed
        }

        /// <summary>
        /// Toggles password visibility and updates the icon when clicked.
        /// </summary>
        private void PictBoxShowOrHide_Click(object sender, EventArgs e)
        {
            if (!bool.Parse(PictBoxShowOrHide.Tag.ToString()))
            {
                PictBoxShowOrHide.Tag = true;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.hide;
                txtPaswd.UseSystemPasswordChar = false;
            }
            else
            {
                PictBoxShowOrHide.Tag = false;
                PictBoxShowOrHide.BackgroundImage = Properties.Resources.view;
                txtPaswd.UseSystemPasswordChar = true;
            }
        }

        /// <summary>
        /// Handles the "Forgot Password" button click: checks if email exists and notifies the user.
        /// </summary>
        private void btnForgetPaswd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                Notifications.Notify("Please enter your email address first.", this,NotificationType.Info);
                txtEmail.Focus();
                return;
            }

            var user = context.Users.FirstOrDefault(u => u.Email == txtEmail.Text.Trim());
            if (user != null)
            {
                Notifications.Notify("Your password has been sent to your email address.", this,NotificationType.Warning);
            }
            else
            {
                Notifications.Notify("No account found with this email address.", this,NotificationType.Error);
            }
        }

    }
}
