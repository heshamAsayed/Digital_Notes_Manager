namespace Digital_Notes_Manager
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
            btnRegister = new Button();
            FormLogin = new GroupBox();
            PictBoxShowOrHide = new PictureBox();
            btnShowORHide = new Button();
            lblPaswd = new LinkLabel();
            lblEmail = new LinkLabel();
            btnForgetPaswd = new Button();
            btnLogin = new Button();
            txtPaswd = new TextBox();
            txtEmail = new TextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            FormLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PictBoxShowOrHide).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRegister.BackColor = Color.Transparent;
            btnRegister.BackgroundImageLayout = ImageLayout.None;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.FromArgb(0, 192, 0);
            btnRegister.Location = new Point(31, 493);
            btnRegister.Margin = new Padding(4, 3, 4, 3);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(190, 31);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Don't Have Acount? Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // FormLogin
            // 
            FormLogin.Controls.Add(PictBoxShowOrHide);
            FormLogin.Controls.Add(btnShowORHide);
            FormLogin.Controls.Add(lblPaswd);
            FormLogin.Controls.Add(lblEmail);
            FormLogin.Controls.Add(btnForgetPaswd);
            FormLogin.Controls.Add(btnLogin);
            FormLogin.Controls.Add(txtPaswd);
            FormLogin.Controls.Add(txtEmail);
            FormLogin.Font = new Font("Microsoft Tai Le", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormLogin.Location = new Point(325, 73);
            FormLogin.Margin = new Padding(4, 3, 4, 3);
            FormLogin.Name = "FormLogin";
            FormLogin.Padding = new Padding(4, 3, 4, 3);
            FormLogin.Size = new Size(471, 439);
            FormLogin.TabIndex = 1;
            FormLogin.TabStop = false;
            FormLogin.Text = "Login Form";
            // 
            // PictBoxShowOrHide
            // 
            PictBoxShowOrHide.BackgroundImage = Properties.Resources.view;
            PictBoxShowOrHide.BackgroundImageLayout = ImageLayout.Zoom;
            PictBoxShowOrHide.Cursor = Cursors.Hand;
            PictBoxShowOrHide.Location = new Point(421, 247);
            PictBoxShowOrHide.Name = "PictBoxShowOrHide";
            PictBoxShowOrHide.Size = new Size(29, 27);
            PictBoxShowOrHide.TabIndex = 8;
            PictBoxShowOrHide.TabStop = false;
            PictBoxShowOrHide.Tag = "false";
            PictBoxShowOrHide.Click += PictBoxShowOrHide_Click;
            // 
            // btnShowORHide
            // 
            btnShowORHide.BackColor = Color.Transparent;
            btnShowORHide.BackgroundImage = Properties.Resources.view;
            btnShowORHide.BackgroundImageLayout = ImageLayout.Zoom;
            btnShowORHide.Cursor = Cursors.Hand;
            btnShowORHide.FlatAppearance.BorderSize = 0;
            btnShowORHide.FlatStyle = FlatStyle.Flat;
            btnShowORHide.Location = new Point(421, 247);
            btnShowORHide.Name = "btnShowORHide";
            btnShowORHide.Size = new Size(29, 30);
            btnShowORHide.TabIndex = 7;
            btnShowORHide.Tag = "false";
            btnShowORHide.UseVisualStyleBackColor = false;
            // 
            // lblPaswd
            // 
            lblPaswd.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            lblPaswd.AutoSize = true;
            lblPaswd.Font = new Font("Microsoft Tai Le", 13F);
            lblPaswd.LinkBehavior = LinkBehavior.HoverUnderline;
            lblPaswd.LinkColor = Color.Black;
            lblPaswd.Location = new Point(26, 254);
            lblPaswd.Margin = new Padding(4, 0, 4, 0);
            lblPaswd.Name = "lblPaswd";
            lblPaswd.Size = new Size(86, 23);
            lblPaswd.TabIndex = 6;
            lblPaswd.TabStop = true;
            lblPaswd.Text = "Password";
            lblPaswd.LinkClicked += lblPaswd_LinkClicked;
            // 
            // lblEmail
            // 
            lblEmail.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Microsoft Tai Le", 13F);
            lblEmail.LinkBehavior = LinkBehavior.HoverUnderline;
            lblEmail.LinkColor = Color.Black;
            lblEmail.Location = new Point(26, 150);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(112, 23);
            lblEmail.TabIndex = 5;
            lblEmail.TabStop = true;
            lblEmail.Text = "Email or user";
            lblEmail.LinkClicked += linkLabel1_LinkClicked;
            // 
            // btnForgetPaswd
            // 
            btnForgetPaswd.BackColor = Color.Transparent;
            btnForgetPaswd.BackgroundImageLayout = ImageLayout.None;
            btnForgetPaswd.Cursor = Cursors.Hand;
            btnForgetPaswd.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            btnForgetPaswd.FlatAppearance.BorderSize = 0;
            btnForgetPaswd.FlatStyle = FlatStyle.Flat;
            btnForgetPaswd.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            btnForgetPaswd.ForeColor = Color.FromArgb(101, 171, 213);
            btnForgetPaswd.Location = new Point(169, 392);
            btnForgetPaswd.Margin = new Padding(4, 3, 4, 3);
            btnForgetPaswd.Name = "btnForgetPaswd";
            btnForgetPaswd.Size = new Size(174, 31);
            btnForgetPaswd.TabIndex = 3;
            btnForgetPaswd.Text = "Forget The Password ?";
            btnForgetPaswd.UseVisualStyleBackColor = false;
            btnForgetPaswd.Click += btnForgetPaswd_Click;
            // 
            // btnLogin
            // 
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Font = new Font("Microsoft Tai Le", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(157, 326);
            btnLogin.Margin = new Padding(4, 3, 4, 3);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(153, 38);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPaswd
            // 
            txtPaswd.Font = new Font("Microsoft Tai Le", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPaswd.Location = new Point(157, 247);
            txtPaswd.Margin = new Padding(4, 3, 4, 3);
            txtPaswd.Name = "txtPaswd";
            txtPaswd.Size = new Size(268, 30);
            txtPaswd.TabIndex = 3;
            txtPaswd.Text = "Hesh@m1234";
            txtPaswd.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Microsoft Tai Le", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(157, 150);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(293, 30);
            txtEmail.TabIndex = 2;
            txtEmail.Text = "heshmahmed146@gmail.com";
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.ImageLoginAndRegister;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(-2, 66);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(269, 453);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Comic Sans MS", 48F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(42, 22);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(192, 89);
            label1.TabIndex = 1;
            label1.Text = "DNM";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = Color.FromArgb(105, 177, 217);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, -13);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 546);
            panel1.TabIndex = 0;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(841, 524);
            Controls.Add(FormLogin);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Login";
            TopMost = true;
            Resize += LoginForm_Resize;
            FormLogin.ResumeLayout(false);
            FormLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PictBoxShowOrHide).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.GroupBox FormLogin;
        private System.Windows.Forms.Button btnForgetPaswd;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtPaswd;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.LinkLabel lblEmail;
        private System.Windows.Forms.LinkLabel lblPaswd;
        private Button btnShowORHide;
        private PictureBox PictBoxShowOrHide;
    }
}

