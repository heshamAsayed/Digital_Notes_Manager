namespace Digital_Notes_Manager
{
    partial class ContainerForm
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
            TitleBar = new Panel();
            label1 = new Label();
            panel3 = new Panel();
            btnMinimize = new Button();
            btnMaximize = new Button();
            btnClose = new Button();
            PanelForms = new Panel();
            TitleBar.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // TitleBar
            // 
            TitleBar.BackColor = Color.FromArgb(105, 177, 217);
            TitleBar.BorderStyle = BorderStyle.Fixed3D;
            TitleBar.Controls.Add(label1);
            TitleBar.Controls.Add(panel3);
            TitleBar.Dock = DockStyle.Top;
            TitleBar.Location = new Point(0, 0);
            TitleBar.Name = "TitleBar";
            TitleBar.Size = new Size(857, 36);
            TitleBar.TabIndex = 6;
            TitleBar.Paint += TitleBar_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(10, 7);
            label1.Name = "label1";
            label1.Size = new Size(167, 20);
            label1.TabIndex = 1;
            label1.Text = "Digital Notes Manager";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel3.AutoSize = true;
            panel3.BackColor = Color.Transparent;
            panel3.Controls.Add(btnMinimize);
            panel3.Controls.Add(btnMaximize);
            panel3.Controls.Add(btnClose);
            panel3.Location = new Point(738, 0);
            panel3.Margin = new Padding(0);
            panel3.Name = "panel3";
            panel3.Size = new Size(108, 32);
            panel3.TabIndex = 0;
            // 
            // btnMinimize
            // 
            btnMinimize.BackgroundImageLayout = ImageLayout.Stretch;
            btnMinimize.Cursor = Cursors.Hand;
            btnMinimize.DialogResult = DialogResult.Cancel;
            btnMinimize.Dock = DockStyle.Left;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMinimize.ForeColor = Color.Gray;
            btnMinimize.Location = new Point(0, 0);
            btnMinimize.Margin = new Padding(0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(31, 32);
            btnMinimize.TabIndex = 5;
            btnMinimize.Text = "--";
            btnMinimize.UseVisualStyleBackColor = true;
            // 
            // btnMaximize
            // 
            btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnMaximize.BackgroundImageLayout = ImageLayout.Stretch;
            btnMaximize.Cursor = Cursors.Hand;
            btnMaximize.DialogResult = DialogResult.Cancel;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMaximize.ForeColor = Color.Gray;
            btnMaximize.Location = new Point(40, -2);
            btnMaximize.Margin = new Padding(0);
            btnMaximize.Name = "btnMaximize";
            btnMaximize.Size = new Size(32, 29);
            btnMaximize.TabIndex = 4;
            btnMaximize.Text = "⬜";
            btnMaximize.UseVisualStyleBackColor = true;
            btnMaximize.Click += btnMaximize_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.BackColor = Color.Transparent;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Microsoft Sans Serif", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.Gray;
            btnClose.Location = new Point(75, 0);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(33, 32);
            btnClose.TabIndex = 0;
            btnClose.Text = "✕";
            btnClose.UseMnemonic = false;
            btnClose.UseVisualStyleBackColor = false;
            // 
            // PanelForms
            // 
            PanelForms.AutoSize = true;
            PanelForms.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            PanelForms.Cursor = Cursors.Arrow;
            PanelForms.Dock = DockStyle.Fill;
            PanelForms.Location = new Point(0, 36);
            PanelForms.Name = "PanelForms";
            PanelForms.Size = new Size(857, 507);
            PanelForms.TabIndex = 7;
            PanelForms.Paint += PanelForms_Paint;
            // 
            // ContainerForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(857, 543);
            ControlBox = false;
            Controls.Add(PanelForms);
            Controls.Add(TitleBar);
            Cursor = Cursors.Hand;
            FormBorderStyle = FormBorderStyle.None;
            Name = "ContainerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MaInForm";
            TitleBar.ResumeLayout(false);
            TitleBar.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel TitleBar;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel PanelForms;
        private System.Windows.Forms.Label label1;
    }
}