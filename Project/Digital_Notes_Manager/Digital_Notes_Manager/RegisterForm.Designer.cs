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
            label1 = new Label();
            btnRegister = new Button();
            pictureBox1 = new PictureBox();
            FormLogin = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblImage = new LinkLabel();
            linkLabel5 = new LinkLabel();
            txtPaswd = new TextBox();
            txtEmail = new TextBox();
            txtName = new TextBox();
            txtPhone = new TextBox();
            linkLabel1 = new LinkLabel();
            linkLabel2 = new LinkLabel();
            linkLabel6 = new LinkLabel();
            txtImageFile = new TextBox();
            btnSubmit = new Button();
            OpenFileDialogRegister = new OpenFileDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            FormLogin.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = Color.FromArgb(105, 177, 217);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, -13);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 546);
            panel1.TabIndex = 2;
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
            pictureBox1.Cursor = Cursors.WaitCursor;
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
            FormLogin.Controls.Add(tableLayoutPanel1);
            FormLogin.Controls.Add(btnSubmit);
            FormLogin.Font = new Font("Microsoft Tai Le", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormLogin.Location = new Point(327, 54);
            FormLogin.Margin = new Padding(4, 3, 4, 3);
            FormLogin.Name = "FormLogin";
            FormLogin.Padding = new Padding(4, 3, 4, 3);
            FormLogin.Size = new Size(471, 453);
            FormLogin.TabIndex = 4;
            FormLogin.TabStop = false;
            FormLogin.Text = "Registration Form";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27.6457882F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72.35421F));
            tableLayoutPanel1.Controls.Add(lblImage, 0, 4);
            tableLayoutPanel1.Controls.Add(linkLabel5, 0, 1);
            tableLayoutPanel1.Controls.Add(txtPaswd, 1, 2);
            tableLayoutPanel1.Controls.Add(txtEmail, 1, 1);
            tableLayoutPanel1.Controls.Add(txtName, 1, 0);
            tableLayoutPanel1.Controls.Add(txtPhone, 1, 3);
            tableLayoutPanel1.Controls.Add(linkLabel1, 0, 0);
            tableLayoutPanel1.Controls.Add(linkLabel2, 0, 2);
            tableLayoutPanel1.Controls.Add(linkLabel6, 0, 3);
            tableLayoutPanel1.Controls.Add(txtImageFile, 1, 4);
            tableLayoutPanel1.Font = new Font("Microsoft Tai Le", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.ImeMode = ImeMode.Alpha;
            tableLayoutPanel1.Location = new Point(20, 84);
            tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tableLayoutPanel1.Size = new Size(463, 319);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // lblImage
            // 
            lblImage.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            lblImage.Anchor = AnchorStyles.Left;
            lblImage.AutoSize = true;
            lblImage.Font = new Font("Microsoft Tai Le", 14.25F);
            lblImage.ImageAlign = ContentAlignment.MiddleLeft;
            lblImage.LinkBehavior = LinkBehavior.HoverUnderline;
            lblImage.LinkColor = Color.Black;
            lblImage.Location = new Point(4, 274);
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
            linkLabel5.Anchor = AnchorStyles.Left;
            linkLabel5.AutoSize = true;
            linkLabel5.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel5.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel5.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel5.LinkColor = Color.Black;
            linkLabel5.Location = new Point(4, 83);
            linkLabel5.Margin = new Padding(4, 0, 4, 0);
            linkLabel5.Name = "linkLabel5";
            linkLabel5.Size = new Size(56, 23);
            linkLabel5.TabIndex = 5;
            linkLabel5.TabStop = true;
            linkLabel5.Text = "Email";
            linkLabel5.LinkClicked += linkLabel5_LinkClicked;
            // 
            // txtPaswd
            // 
            txtPaswd.Anchor = AnchorStyles.None;
            txtPaswd.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtPaswd.Location = new Point(149, 145);
            txtPaswd.Margin = new Padding(4, 3, 4, 3);
            txtPaswd.Name = "txtPaswd";
            txtPaswd.Size = new Size(293, 24);
            txtPaswd.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.None;
            txtEmail.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtEmail.Location = new Point(149, 82);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(293, 24);
            txtEmail.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.None;
            txtName.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtName.Location = new Point(149, 19);
            txtName.Margin = new Padding(4, 3, 4, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(293, 24);
            txtName.TabIndex = 10;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.None;
            txtPhone.Font = new Font("Microsoft Sans Serif", 11.25F);
            txtPhone.Location = new Point(149, 208);
            txtPhone.Margin = new Padding(4, 3, 4, 3);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(293, 24);
            txtPhone.TabIndex = 11;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            linkLabel1.Anchor = AnchorStyles.Left;
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel1.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel1.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(4, 20);
            linkLabel1.Margin = new Padding(4, 0, 4, 0);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(60, 23);
            linkLabel1.TabIndex = 12;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Name";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // linkLabel2
            // 
            linkLabel2.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            linkLabel2.Anchor = AnchorStyles.Left;
            linkLabel2.AutoSize = true;
            linkLabel2.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel2.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel2.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel2.LinkColor = Color.Black;
            linkLabel2.Location = new Point(4, 146);
            linkLabel2.Margin = new Padding(4, 0, 4, 0);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(90, 23);
            linkLabel2.TabIndex = 13;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Password";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // linkLabel6
            // 
            linkLabel6.ActiveLinkColor = Color.FromArgb(105, 177, 217);
            linkLabel6.Anchor = AnchorStyles.Left;
            linkLabel6.AutoSize = true;
            linkLabel6.Font = new Font("Microsoft Tai Le", 14.25F);
            linkLabel6.ImageAlign = ContentAlignment.MiddleLeft;
            linkLabel6.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel6.LinkColor = Color.Black;
            linkLabel6.Location = new Point(4, 209);
            linkLabel6.Margin = new Padding(4, 0, 4, 0);
            linkLabel6.Name = "linkLabel6";
            linkLabel6.Size = new Size(64, 23);
            linkLabel6.TabIndex = 14;
            linkLabel6.TabStop = true;
            linkLabel6.Text = "Phone";
            linkLabel6.LinkClicked += linkLabel6_LinkClicked;
            // 
            // txtImageFile
            // 
            txtImageFile.Anchor = AnchorStyles.None;
            txtImageFile.BorderStyle = BorderStyle.None;
            txtImageFile.Enabled = false;
            txtImageFile.Font = new Font("Microsoft Sans Serif", 10F);
            txtImageFile.HideSelection = false;
            txtImageFile.Location = new Point(148, 269);
            txtImageFile.Margin = new Padding(4, 3, 4, 3);
            txtImageFile.Multiline = true;
            txtImageFile.Name = "txtImageFile";
            txtImageFile.PlaceholderText = "No File Uploaded";
            txtImageFile.ReadOnly = true;
            txtImageFile.Size = new Size(295, 33);
            txtImageFile.TabIndex = 16;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Microsoft Tai Le", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(156, 409);
            btnSubmit.Margin = new Padding(4, 3, 4, 3);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(153, 38);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Regist Me";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // OpenFileDialogRegister
            // 
            OpenFileDialogRegister.FileName = "OpenFileDialogRegister";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(841, 524);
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
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label label1;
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
    }
}