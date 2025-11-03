namespace Digital_Notes_Manager
{
    partial class RegisterForm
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
            panel1 = new Panel();
            lblLogoTitle = new Label();
            btnRegister = new Button();
            pictureBox1 = new PictureBox();
            FormLogin = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            lblErrorName = new Label();
            txtName = new TextBox();
            lblImage = new LinkLabel();
            linkLabel5 = new LinkLabel();
            linkLabel1 = new LinkLabel();
            linkLabel6 = new LinkLabel();
            panel3 = new Panel();
            lblErrorEmail = new Label();
            txtEmail = new TextBox();
            panel4 = new Panel();
            PictBoxShowOrHide = new PictureBox();
            lblErrorPassword = new Label();
            txtPaswd = new TextBox();
            panel5 = new Panel();
            lblErrorPhone = new Label();
            txtPhone = new TextBox();
            panel6 = new Panel();
            lblErrorImageFile = new Label();
            txtImageFile = new TextBox();
            linkLabel2 = new LinkLabel();
            btnSubmit = new Button();
            OpenFileDialogRegister = new OpenFileDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            FormLogin.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PictBoxShowOrHide).BeginInit();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = Color.FromArgb(105, 177, 217);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblLogoTitle);
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, -13);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 546);
            panel1.TabIndex = 2;
            // 
            // lblLogoTitle
            // 
            lblLogoTitle.AutoSize = true;
            lblLogoTitle.FlatStyle = FlatStyle.Popup;
            lblLogoTitle.Font = new Font("Comic Sans MS", 48F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogoTitle.Location = new Point(42, 22);
            lblLogoTitle.Margin = new Padding(4, 0, 4, 0);
            lblLogoTitle.Name = "lblLogoTitle";
            lblLogoTitle.Size = new Size(192, 89);
            lblLogoTitle.TabIndex = 1;
            lblLogoTitle.Text = "DNM";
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
            btnRegister.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Underline, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.FromArgb(0, 64, 0);
            btnRegister.Location = new Point(42, 493);
            btnRegister.Margin = new Padding(4, 3, 4, 3);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(190, 31);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Have Acount? Log in";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.ImageLoginAndRegister;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(-2, 66);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(269, 453);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.UseWaitCursor = true;
            // 
            // FormLogin
            // 
            FormLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FormLogin.Controls.Add(tableLayoutPanel1);
            FormLogin.Controls.Add(btnSubmit);
            FormLogin.Font = new Font("Microsoft Tai Le", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormLogin.Location = new Point(297, 26);
            FormLogin.Margin = new Padding(4, 3, 4, 3);
            FormLogin.Name = "FormLogin";
            FormLogin.Padding = new Padding(4, 3, 4, 3);
            FormLogin.Size = new Size(494, 481);
            FormLogin.TabIndex = 4;
            FormLogin.TabStop = false;
            FormLogin.Text = "Registration Form";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27.6457882F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72.35421F));
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Controls.Add(lblImage, 0, 4);
            tableLayoutPanel1.Controls.Add(linkLabel5, 0, 1);
            tableLayoutPanel1.Controls.Add(linkLabel1, 0, 0);
            tableLayoutPanel1.Controls.Add(linkLabel6, 0, 3);
            tableLayoutPanel1.Controls.Add(panel3, 1, 1);
            tableLayoutPanel1.Controls.Add(panel4, 1, 2);
            tableLayoutPanel1.Controls.Add(panel5, 1, 3);
            tableLayoutPanel1.Controls.Add(panel6, 1, 4);
            tableLayoutPanel1.Controls.Add(linkLabel2, 0, 2);
            tableLayoutPanel1.Font = new Font("Microsoft Tai Le", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.ImeMode = ImeMode.Alpha;
            tableLayoutPanel1.Location = new Point(19, 68);
            tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 21.1805553F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20.48611F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 35.76389F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 22.5694447F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 57F));
            tableLayoutPanel1.Size = new Size(463, 340);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblErrorName);
            panel2.Controls.Add(txtName);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(131, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(329, 53);
            panel2.TabIndex = 5;
            // 
            // lblErrorName
            // 
            lblErrorName.Anchor = AnchorStyles.Bottom;
            lblErrorName.AutoSize = true;
            lblErrorName.Font = new Font("Microsoft Tai Le", 8F);
            lblErrorName.ForeColor = Color.Red;
            lblErrorName.Location = new Point(30, 32);
            lblErrorName.MaximumSize = new Size(260, 0);
            lblErrorName.Name = "lblErrorName";
            lblErrorName.Size = new Size(248, 14);
            lblErrorName.TabIndex = 5;
            lblErrorName.Text = "The Name Can't Contian a Numbers of Symbols";
            lblErrorName.Visible = false;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top;
            txtName.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtName.Location = new Point(17, 0);
            txtName.Margin = new Padding(4, 3, 4, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(293, 24);
            txtName.TabIndex = 10;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // lblImage
            // 
            lblImage.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            lblImage.AutoSize = true;
            lblImage.Font = new Font("Microsoft Tai Le", 14.25F);
            lblImage.ImageAlign = ContentAlignment.MiddleLeft;
            lblImage.LinkBehavior = LinkBehavior.HoverUnderline;
            lblImage.LinkColor = Color.Black;
            lblImage.Location = new Point(4, 280);
            lblImage.Margin = new Padding(4, 0, 4, 0);
            lblImage.Name = "lblImage";
            lblImage.Size = new Size(114, 23);
            lblImage.TabIndex = 15;
            lblImage.TabStop = true;
            lblImage.Text = "Your Picture";
            // 
            // linkLabel5
            // 
            linkLabel5.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            linkLabel5.AutoSize = true;
            linkLabel5.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel5.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel5.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel5.LinkColor = Color.Black;
            linkLabel5.Location = new Point(4, 59);
            linkLabel5.Margin = new Padding(4, 0, 4, 0);
            linkLabel5.Name = "linkLabel5";
            linkLabel5.Size = new Size(56, 23);
            linkLabel5.TabIndex = 5;
            linkLabel5.TabStop = true;
            linkLabel5.Text = "Email";
            linkLabel5.LinkClicked += linkLabel5_LinkClicked;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel1.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel1.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(4, 0);
            linkLabel1.Margin = new Padding(4, 0, 4, 0);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(60, 23);
            linkLabel1.TabIndex = 12;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Name";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // linkLabel6
            // 
            linkLabel6.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            linkLabel6.AutoSize = true;
            linkLabel6.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel6.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel6.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel6.LinkColor = Color.Black;
            linkLabel6.Location = new Point(4, 217);
            linkLabel6.Margin = new Padding(4, 0, 4, 0);
            linkLabel6.Name = "linkLabel6";
            linkLabel6.Size = new Size(64, 23);
            linkLabel6.TabIndex = 14;
            linkLabel6.TabStop = true;
            linkLabel6.Text = "Phone";
            linkLabel6.LinkClicked += linkLabel6_LinkClicked;
            // 
            // panel3
            // 
            panel3.Controls.Add(lblErrorEmail);
            panel3.Controls.Add(txtEmail);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(131, 62);
            panel3.Name = "panel3";
            panel3.Size = new Size(329, 51);
            panel3.TabIndex = 17;
            // 
            // lblErrorEmail
            // 
            lblErrorEmail.Anchor = AnchorStyles.Bottom;
            lblErrorEmail.AutoSize = true;
            lblErrorEmail.Font = new Font("Microsoft Tai Le", 8F);
            lblErrorEmail.ForeColor = Color.Red;
            lblErrorEmail.Location = new Point(30, 32);
            lblErrorEmail.MaximumSize = new Size(260, 0);
            lblErrorEmail.Name = "lblErrorEmail";
            lblErrorEmail.Size = new Size(182, 14);
            lblErrorEmail.TabIndex = 3;
            lblErrorEmail.Text = " The Email Must be Contain a '@' !";
            lblErrorEmail.Visible = false;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top;
            txtEmail.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtEmail.Location = new Point(17, 3);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(293, 24);
            txtEmail.TabIndex = 2;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // panel4
            // 
            panel4.Controls.Add(PictBoxShowOrHide);
            panel4.Controls.Add(lblErrorPassword);
            panel4.Controls.Add(txtPaswd);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(131, 119);
            panel4.Name = "panel4";
            panel4.Size = new Size(329, 95);
            panel4.TabIndex = 18;
            // 
            // PictBoxShowOrHide
            // 
            PictBoxShowOrHide.BackgroundImage = Properties.Resources.view;
            PictBoxShowOrHide.BackgroundImageLayout = ImageLayout.Zoom;
            PictBoxShowOrHide.Cursor = Cursors.Hand;
            PictBoxShowOrHide.Location = new Point(298, 3);
            PictBoxShowOrHide.Name = "PictBoxShowOrHide";
            PictBoxShowOrHide.Size = new Size(31, 25);
            PictBoxShowOrHide.TabIndex = 9;
            PictBoxShowOrHide.TabStop = false;
            PictBoxShowOrHide.Tag = "false";
            PictBoxShowOrHide.Click += PictBoxShowOrHide_Click;
            // 
            // lblErrorPassword
            // 
            lblErrorPassword.Anchor = AnchorStyles.Bottom;
            lblErrorPassword.AutoSize = true;
            lblErrorPassword.Font = new Font("Microsoft Tai Le", 8F);
            lblErrorPassword.ForeColor = Color.Red;
            lblErrorPassword.Location = new Point(30, 32);
            lblErrorPassword.MaximumSize = new Size(260, 0);
            lblErrorPassword.Name = "lblErrorPassword";
            lblErrorPassword.Size = new Size(231, 14);
            lblErrorPassword.TabIndex = 4;
            lblErrorPassword.Text = "Password must be at least 8 characters long";
            lblErrorPassword.Visible = false;
            // 
            // txtPaswd
            // 
            txtPaswd.Anchor = AnchorStyles.Top;
            txtPaswd.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtPaswd.Location = new Point(19, 3);
            txtPaswd.Margin = new Padding(4, 3, 4, 3);
            txtPaswd.Name = "txtPaswd";
            txtPaswd.PasswordChar = '*';
            txtPaswd.Size = new Size(280, 24);
            txtPaswd.TabIndex = 3;
            txtPaswd.TextChanged += txtPaswd_TextChanged;
            // 
            // panel5
            // 
            panel5.Controls.Add(lblErrorPhone);
            panel5.Controls.Add(txtPhone);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(131, 220);
            panel5.Name = "panel5";
            panel5.Size = new Size(329, 57);
            panel5.TabIndex = 19;
            // 
            // lblErrorPhone
            // 
            lblErrorPhone.Anchor = AnchorStyles.Bottom;
            lblErrorPhone.AutoSize = true;
            lblErrorPhone.Font = new Font("Microsoft Tai Le", 8F);
            lblErrorPhone.ForeColor = Color.Red;
            lblErrorPhone.Location = new Point(30, 32);
            lblErrorPhone.MaximumSize = new Size(260, 0);
            lblErrorPhone.Name = "lblErrorPhone";
            lblErrorPhone.Size = new Size(123, 14);
            lblErrorPhone.TabIndex = 12;
            lblErrorPhone.Text = "The Phone Not Correct";
            lblErrorPhone.Visible = false;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top;
            txtPhone.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtPhone.Location = new Point(17, 0);
            txtPhone.Margin = new Padding(40, 3, 4, 3);
            txtPhone.MaxLength = 13;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(293, 24);
            txtPhone.TabIndex = 11;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // panel6
            // 
            panel6.Controls.Add(lblErrorImageFile);
            panel6.Controls.Add(txtImageFile);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(131, 283);
            panel6.Name = "panel6";
            panel6.Size = new Size(329, 54);
            panel6.TabIndex = 20;
            // 
            // lblErrorImageFile
            // 
            lblErrorImageFile.Anchor = AnchorStyles.Bottom;
            lblErrorImageFile.AutoSize = true;
            lblErrorImageFile.Font = new Font("Microsoft Tai Le", 8F);
            lblErrorImageFile.ForeColor = Color.Red;
            lblErrorImageFile.Location = new Point(29, 36);
            lblErrorImageFile.MaximumSize = new Size(260, 0);
            lblErrorImageFile.Name = "lblErrorImageFile";
            lblErrorImageFile.Size = new Size(112, 14);
            lblErrorImageFile.TabIndex = 17;
            lblErrorImageFile.Text = " Not Acceptable File ";
            lblErrorImageFile.Visible = false;
            // 
            // txtImageFile
            // 
            txtImageFile.Anchor = AnchorStyles.Top;
            txtImageFile.BorderStyle = BorderStyle.None;
            txtImageFile.Font = new Font("Microsoft Sans Serif", 10F);
            txtImageFile.HideSelection = false;
            txtImageFile.Location = new Point(19, 1);
            txtImageFile.Margin = new Padding(4, 3, 4, 3);
            txtImageFile.Multiline = true;
            txtImageFile.Name = "txtImageFile";
            txtImageFile.PlaceholderText = "No File Uploaded";
            txtImageFile.ReadOnly = true;
            txtImageFile.Size = new Size(295, 34);
            txtImageFile.TabIndex = 16;
            txtImageFile.TextChanged += txtImageFile_TextChanged;
            // 
            // linkLabel2
            // 
            linkLabel2.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            linkLabel2.AutoSize = true;
            linkLabel2.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel2.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel2.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel2.LinkColor = Color.Black;
            linkLabel2.Location = new Point(4, 116);
            linkLabel2.Margin = new Padding(4, 0, 4, 0);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(90, 23);
            linkLabel2.TabIndex = 13;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Password";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Microsoft Tai Le", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(150, 440);
            btnSubmit.Margin = new Padding(4, 3, 4, 3);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(153, 38);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Regist Me";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // OpenFileDialogRegister
            // 
            OpenFileDialogRegister.FileName = "OpenFileDialogRegister";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(855, 524);
            Controls.Add(panel1);
            Controls.Add(FormLogin);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            Resize += LoginForm_Resize;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            FormLogin.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PictBoxShowOrHide).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblLogoTitle;
        private System.Windows.Forms.GroupBox FormLogin;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TextBox txtPaswd;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.LinkLabel linkLabel5;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.LinkLabel linkLabel6;
        private OpenFileDialog OpenFileDialogRegister;
        private TextBox txtImageFile;
        private LinkLabel lblImage;
        private Panel panel2;
        private Label lblErrorName;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Label lblErrorEmail;
        private Label lblErrorPassword;
        private Label lblErrorPhone;
        private Label lblErrorImageFile;
        private PictureBox PictBoxShowOrHide;
    }
}