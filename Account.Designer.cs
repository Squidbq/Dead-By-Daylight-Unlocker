namespace GhostCosmetics
{
    partial class Account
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Account));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Login_Register = new Guna.UI2.WinForms.Guna2Button();
            this.txtbox_password = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtbox_username = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtbox_email = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl_Sign_Up = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtbox_license = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkbox_auto_login = new Guna.UI2.WinForms.Guna2CheckBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.btn_Close = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panel1.Controls.Add(this.btn_Login_Register);
            this.panel1.Controls.Add(this.txtbox_password);
            this.panel1.Controls.Add(this.txtbox_username);
            this.panel1.Controls.Add(this.txtbox_email);
            this.panel1.Controls.Add(this.lbl_Sign_Up);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.txtbox_license);
            this.panel1.Controls.Add(this.chkbox_auto_login);
            this.panel1.Location = new System.Drawing.Point(61, 32);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(337, 267);
            this.panel1.TabIndex = 0;
            // 
            // btn_Login_Register
            // 
            this.btn_Login_Register.BorderRadius = 5;
            this.btn_Login_Register.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Login_Register.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Login_Register.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Login_Register.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Login_Register.FillColor = System.Drawing.Color.SlateBlue;
            this.btn_Login_Register.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Login_Register.ForeColor = System.Drawing.Color.White;
            this.btn_Login_Register.Location = new System.Drawing.Point(80, 224);
            this.btn_Login_Register.Name = "btn_Login_Register";
            this.btn_Login_Register.Size = new System.Drawing.Size(235, 28);
            this.btn_Login_Register.TabIndex = 6;
            this.btn_Login_Register.Text = "Login";
            this.btn_Login_Register.Click += new System.EventHandler(this.btn_Login_Register_Click);
            // 
            // txtbox_password
            // 
            this.txtbox_password.BorderRadius = 10;
            this.txtbox_password.BorderThickness = 0;
            this.txtbox_password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbox_password.DefaultText = "";
            this.txtbox_password.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtbox_password.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_password.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.txtbox_password.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.txtbox_password.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_password.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_password.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbox_password.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_password.Location = new System.Drawing.Point(21, 181);
            this.txtbox_password.Name = "txtbox_password";
            this.txtbox_password.PasswordChar = '*';
            this.txtbox_password.PlaceholderText = "Password";
            this.txtbox_password.SelectedText = "";
            this.txtbox_password.Size = new System.Drawing.Size(294, 28);
            this.txtbox_password.TabIndex = 2;
            this.txtbox_password.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbox_password_KeyDown);
            // 
            // txtbox_username
            // 
            this.txtbox_username.BorderRadius = 10;
            this.txtbox_username.BorderThickness = 0;
            this.txtbox_username.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbox_username.DefaultText = "";
            this.txtbox_username.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtbox_username.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_username.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.txtbox_username.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.txtbox_username.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_username.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_username.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbox_username.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_username.Location = new System.Drawing.Point(21, 137);
            this.txtbox_username.Name = "txtbox_username";
            this.txtbox_username.PasswordChar = '\0';
            this.txtbox_username.PlaceholderText = "Username";
            this.txtbox_username.SelectedText = "";
            this.txtbox_username.Size = new System.Drawing.Size(294, 28);
            this.txtbox_username.TabIndex = 1;
            this.txtbox_username.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbox_username_KeyDown);
            // 
            // txtbox_email
            // 
            this.txtbox_email.BorderRadius = 10;
            this.txtbox_email.BorderThickness = 0;
            this.txtbox_email.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbox_email.DefaultText = "";
            this.txtbox_email.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtbox_email.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_email.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.txtbox_email.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.txtbox_email.Enabled = false;
            this.txtbox_email.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_email.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_email.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbox_email.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_email.Location = new System.Drawing.Point(21, 181);
            this.txtbox_email.Name = "txtbox_email";
            this.txtbox_email.PasswordChar = '\0';
            this.txtbox_email.PlaceholderText = "Email";
            this.txtbox_email.SelectedText = "";
            this.txtbox_email.Size = new System.Drawing.Size(294, 28);
            this.txtbox_email.TabIndex = 4;
            this.txtbox_email.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbox_email_KeyDown);
            // 
            // lbl_Sign_Up
            // 
            this.lbl_Sign_Up.AutoSize = true;
            this.lbl_Sign_Up.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Sign_Up.ForeColor = System.Drawing.Color.White;
            this.lbl_Sign_Up.Location = new System.Drawing.Point(219, 91);
            this.lbl_Sign_Up.Name = "lbl_Sign_Up";
            this.lbl_Sign_Up.Size = new System.Drawing.Size(43, 13);
            this.lbl_Sign_Up.TabIndex = 3;
            this.lbl_Sign_Up.Text = "Sign Up";
            this.lbl_Sign_Up.Click += new System.EventHandler(this.lbl_Sign_Up_Click);
            this.lbl_Sign_Up.MouseEnter += new System.EventHandler(this.lbl_Sign_Up_MouseEnter);
            this.lbl_Sign_Up.MouseLeave += new System.EventHandler(this.lbl_Sign_Up_MouseLeave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.label2.Location = new System.Drawing.Point(74, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Do not have an Account yet?";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SlateBlue;
            this.label1.Location = new System.Drawing.Point(94, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome Back";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GhostCosmetics.Properties.Resources.premiumLogo_BackgroundImage;
            this.pictureBox1.Location = new System.Drawing.Point(136, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(65, 51);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // txtbox_license
            // 
            this.txtbox_license.BorderRadius = 10;
            this.txtbox_license.BorderThickness = 0;
            this.txtbox_license.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbox_license.DefaultText = "";
            this.txtbox_license.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtbox_license.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_license.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.txtbox_license.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.txtbox_license.Enabled = false;
            this.txtbox_license.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtbox_license.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_license.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbox_license.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbox_license.Location = new System.Drawing.Point(21, 181);
            this.txtbox_license.Name = "txtbox_license";
            this.txtbox_license.PasswordChar = '\0';
            this.txtbox_license.PlaceholderText = "License";
            this.txtbox_license.SelectedText = "";
            this.txtbox_license.Size = new System.Drawing.Size(294, 28);
            this.txtbox_license.TabIndex = 3;
            this.txtbox_license.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbox_license_KeyDown);
            // 
            // chkbox_auto_login
            // 
            this.chkbox_auto_login.AutoSize = true;
            this.chkbox_auto_login.BackColor = System.Drawing.Color.Transparent;
            this.chkbox_auto_login.Checked = true;
            this.chkbox_auto_login.CheckedState.BorderColor = System.Drawing.Color.LimeGreen;
            this.chkbox_auto_login.CheckedState.BorderRadius = 2;
            this.chkbox_auto_login.CheckedState.BorderThickness = 0;
            this.chkbox_auto_login.CheckedState.FillColor = System.Drawing.Color.LimeGreen;
            this.chkbox_auto_login.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkbox_auto_login.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.chkbox_auto_login.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.chkbox_auto_login.Location = new System.Drawing.Point(23, 230);
            this.chkbox_auto_login.Name = "chkbox_auto_login";
            this.chkbox_auto_login.Size = new System.Drawing.Size(50, 17);
            this.chkbox_auto_login.TabIndex = 9;
            this.chkbox_auto_login.TabStop = false;
            this.chkbox_auto_login.Text = "Save";
            this.chkbox_auto_login.UncheckedState.BorderColor = System.Drawing.Color.White;
            this.chkbox_auto_login.UncheckedState.BorderRadius = 2;
            this.chkbox_auto_login.UncheckedState.BorderThickness = 0;
            this.chkbox_auto_login.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkbox_auto_login.UseVisualStyleBackColor = false;
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 20;
            this.guna2Elipse1.TargetControl = this.panel1;
            // 
            // btn_Close
            // 
            this.btn_Close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Close.FillColor = System.Drawing.Color.Transparent;
            this.btn_Close.IconColor = System.Drawing.Color.White;
            this.btn_Close.Location = new System.Drawing.Point(414, -1);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(45, 29);
            this.btn_Close.TabIndex = 1;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            this.btn_Close.MouseEnter += new System.EventHandler(this.btn_Close_MouseEnter);
            this.btn_Close.MouseLeave += new System.EventHandler(this.btn_Close_MouseLeave);
            // 
            // guna2Elipse2
            // 
            this.guna2Elipse2.BorderRadius = 12;
            this.guna2Elipse2.TargetControl = this;
            // 
            // timer1
            // 
            this.timer1.Interval = 10;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(1, -1);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(458, 27);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox2_MouseDown);
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.guna2Separator1.Location = new System.Drawing.Point(-7, 20);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(468, 10);
            this.guna2Separator1.TabIndex = 4;
            this.guna2Separator1.TabStop = false;
            // 
            // Account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(459, 331);
            this.Controls.Add(this.guna2Separator1);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account";
            this.Load += new System.EventHandler(this.Account_Load);
            this.Shown += new System.EventHandler(this.Account_Shown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_Sign_Up;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtbox_username;
        private Guna.UI2.WinForms.Guna2TextBox txtbox_password;
        private Guna.UI2.WinForms.Guna2Button btn_Login_Register;
        private Guna.UI2.WinForms.Guna2ControlBox btn_Close;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Guna.UI2.WinForms.Guna2TextBox txtbox_license;
        private Guna.UI2.WinForms.Guna2TextBox txtbox_email;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2CheckBox chkbox_auto_login;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
    }
}