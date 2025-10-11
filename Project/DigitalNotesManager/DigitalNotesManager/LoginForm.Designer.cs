namespace DigitalNotesManager
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.btnRegister = new System.Windows.Forms.Button();
            this.FormLogin = new System.Windows.Forms.GroupBox();
            this.btnForgetPaswd = new System.Windows.Forms.Button();
            this.btnLgoin = new System.Windows.Forms.Button();
            this.txtPaswd = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblEmail = new System.Windows.Forms.LinkLabel();
            this.lblPaswd = new System.Windows.Forms.LinkLabel();
            this.FormLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRegister
            // 
            this.btnRegister.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnRegister.Location = new System.Drawing.Point(51, 505);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(163, 27);
            this.btnRegister.TabIndex = 2;
            this.btnRegister.Text = "Don\'t Have Acount? Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // FormLogin
            // 
            this.FormLogin.Controls.Add(this.lblPaswd);
            this.FormLogin.Controls.Add(this.lblEmail);
            this.FormLogin.Controls.Add(this.btnForgetPaswd);
            this.FormLogin.Controls.Add(this.btnLgoin);
            this.FormLogin.Controls.Add(this.txtPaswd);
            this.FormLogin.Controls.Add(this.txtEmail);
            this.FormLogin.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormLogin.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormLogin.Location = new System.Drawing.Point(325, 73);
            this.FormLogin.Name = "FormLogin";
            this.FormLogin.Size = new System.Drawing.Size(471, 439);
            this.FormLogin.TabIndex = 1;
            this.FormLogin.TabStop = false;
            this.FormLogin.Text = "Login Form";
            // 
            // btnForgetPaswd
            // 
            this.btnForgetPaswd.BackColor = System.Drawing.Color.Transparent;
            this.btnForgetPaswd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnForgetPaswd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnForgetPaswd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnForgetPaswd.FlatAppearance.BorderSize = 0;
            this.btnForgetPaswd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForgetPaswd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnForgetPaswd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(171)))), ((int)(((byte)(213)))));
            this.btnForgetPaswd.Location = new System.Drawing.Point(166, 365);
            this.btnForgetPaswd.Name = "btnForgetPaswd";
            this.btnForgetPaswd.Size = new System.Drawing.Size(149, 27);
            this.btnForgetPaswd.TabIndex = 3;
            this.btnForgetPaswd.Text = "Forget The Password ?";
            this.btnForgetPaswd.UseVisualStyleBackColor = false;
            // 
            // btnLgoin
            // 
            this.btnLgoin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLgoin.Font = new System.Drawing.Font("Microsoft Tai Le", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLgoin.Location = new System.Drawing.Point(323, 281);
            this.btnLgoin.Name = "btnLgoin";
            this.btnLgoin.Size = new System.Drawing.Size(131, 33);
            this.btnLgoin.TabIndex = 4;
            this.btnLgoin.Text = "Log in";
            this.btnLgoin.UseVisualStyleBackColor = true;
            // 
            // txtPaswd
            // 
            this.txtPaswd.Font = new System.Drawing.Font("Microsoft Tai Le", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaswd.Location = new System.Drawing.Point(166, 213);
            this.txtPaswd.Name = "txtPaswd";
            this.txtPaswd.Size = new System.Drawing.Size(252, 30);
            this.txtPaswd.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Tai Le", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(166, 127);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(252, 30);
            this.txtEmail.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(-2, 57);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(269, 453);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 48F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(36, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 89);
            this.label1.TabIndex = 1;
            this.label1.Text = "DNM";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(177)))), ((int)(((byte)(217)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnRegister);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Cursor = System.Windows.Forms.Cursors.Default;
            this.panel1.Location = new System.Drawing.Point(0, -11);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(273, 546);
            this.panel1.TabIndex = 0;
            // 
            // lblEmail
            // 
            this.lblEmail.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(177)))), ((int)(((byte)(217)))));
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Tai Le", 13F);
            this.lblEmail.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblEmail.LinkColor = System.Drawing.Color.Black;
            this.lblEmail.Location = new System.Drawing.Point(22, 130);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(112, 23);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.TabStop = true;
            this.lblEmail.Text = "Email or user";
            this.lblEmail.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // lblPaswd
            // 
            this.lblPaswd.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(177)))), ((int)(((byte)(217)))));
            this.lblPaswd.AutoSize = true;
            this.lblPaswd.Font = new System.Drawing.Font("Microsoft Tai Le", 13F);
            this.lblPaswd.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblPaswd.LinkColor = System.Drawing.Color.Black;
            this.lblPaswd.Location = new System.Drawing.Point(22, 220);
            this.lblPaswd.Name = "lblPaswd";
            this.lblPaswd.Size = new System.Drawing.Size(86, 23);
            this.lblPaswd.TabIndex = 6;
            this.lblPaswd.TabStop = true;
            this.lblPaswd.Text = "Password";
            this.lblPaswd.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblPaswd_LinkClicked);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(841, 524);
            this.Controls.Add(this.FormLogin);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Login";
            this.TopMost = true;
            this.Resize += new System.EventHandler(this.LoginForm_Resize);
            this.FormLogin.ResumeLayout(false);
            this.FormLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.GroupBox FormLogin;
        private System.Windows.Forms.Button btnForgetPaswd;
        private System.Windows.Forms.Button btnLgoin;
        private System.Windows.Forms.TextBox txtPaswd;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.LinkLabel lblEmail;
        private System.Windows.Forms.LinkLabel lblPaswd;
    }
}

