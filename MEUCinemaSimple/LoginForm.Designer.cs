namespace MEUCinemaSimple
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelBrand = new Panel();
            lblBrandSmall = new Label();
            lblTitle = new Label();
            lblAccentLine = new Label();
            lblSubtitle = new Label();
            lblBrandText = new Label();
            lblWelcomeTitle = new Label();
            lblWelcomeSub = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            lblNoAccount = new Label();
            btnRegister = new Button();
            panelBrand.SuspendLayout();
            SuspendLayout();
            // 
            // panelBrand
            // 
            panelBrand.Controls.Add(lblBrandSmall);
            panelBrand.Controls.Add(lblTitle);
            panelBrand.Controls.Add(lblAccentLine);
            panelBrand.Controls.Add(lblSubtitle);
            panelBrand.Controls.Add(lblBrandText);
            panelBrand.Dock = DockStyle.Left;
            panelBrand.Location = new Point(0, 0);
            panelBrand.Name = "panelBrand";
            panelBrand.Size = new Size(380, 540);
            panelBrand.TabIndex = 0;
            panelBrand.Tag = "brand-panel";
            // 
            // lblBrandSmall
            // 
            lblBrandSmall.AutoSize = true;
            lblBrandSmall.Location = new Point(44, 58);
            lblBrandSmall.Name = "lblBrandSmall";
            lblBrandSmall.Size = new Size(154, 15);
            lblBrandSmall.TabIndex = 0;
            lblBrandSmall.Tag = "brand-caption";
            lblBrandSmall.Text = "MIDDLE EAST UNIVERSITY";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(40, 78);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(70, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Tag = "brand-title";
            lblTitle.Text = "MEU CINEMA";
            // 
            // lblAccentLine
            // 
            lblAccentLine.Location = new Point(46, 140);
            lblAccentLine.Name = "lblAccentLine";
            lblAccentLine.Size = new Size(56, 4);
            lblAccentLine.TabIndex = 2;
            lblAccentLine.Tag = "accent-line";
            lblAccentLine.Text = "";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(44, 158);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(140, 15);
            lblSubtitle.TabIndex = 3;
            lblSubtitle.Tag = "brand-accent";
            lblSubtitle.Text = "Movie Ticket Booking";
            // 
            // lblBrandText
            // 
            lblBrandText.Location = new Point(44, 404);
            lblBrandText.Name = "lblBrandText";
            lblBrandText.Size = new Size(300, 64);
            lblBrandText.TabIndex = 4;
            lblBrandText.Tag = "brand-muted";
            lblBrandText.Text = "Pick a movie, choose your seats and get your booking code in seconds.";
            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Location = new Point(448, 96);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(84, 15);
            lblWelcomeTitle.TabIndex = 1;
            lblWelcomeTitle.Tag = "title-lg";
            lblWelcomeTitle.Text = "Welcome back";
            // 
            // lblWelcomeSub
            // 
            lblWelcomeSub.AutoSize = true;
            lblWelcomeSub.Location = new Point(452, 140);
            lblWelcomeSub.Name = "lblWelcomeSub";
            lblWelcomeSub.Size = new Size(189, 15);
            lblWelcomeSub.TabIndex = 2;
            lblWelcomeSub.Tag = "subtitle";
            lblWelcomeSub.Text = "Sign in to book your seats.";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(450, 190);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(35, 15);
            lblEmail.TabIndex = 3;
            lblEmail.Tag = "field";
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(450, 212);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@example.com";
            txtEmail.Size = new Size(360, 23);
            txtEmail.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(450, 264);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(56, 15);
            lblPassword.TabIndex = 5;
            lblPassword.Tag = "field";
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(450, 286);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Your password";
            txtPassword.Size = new Size(360, 23);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(450, 334);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(108, 19);
            chkShowPassword.TabIndex = 7;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(450, 370);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(360, 44);
            btnLogin.TabIndex = 8;
            btnLogin.Tag = "primary";
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblNoAccount
            // 
            lblNoAccount.AutoSize = true;
            lblNoAccount.Location = new Point(450, 438);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(154, 15);
            lblNoAccount.TabIndex = 9;
            lblNoAccount.Tag = "subtitle";
            lblNoAccount.Text = "Don't have an account?";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(600, 432);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(150, 30);
            btnRegister.TabIndex = 10;
            btnRegister.Tag = "link";
            btnRegister.Text = "Create an account";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AcceptButton = btnLogin;
            ClientSize = new Size(880, 540);
            Controls.Add(btnRegister);
            Controls.Add(lblNoAccount);
            Controls.Add(btnLogin);
            Controls.Add(chkShowPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(lblWelcomeSub);
            Controls.Add(lblWelcomeTitle);
            Controls.Add(panelBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MEU CINEMA - Login";
            panelBrand.ResumeLayout(false);
            panelBrand.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelBrand;
        private Label lblBrandSmall;
        private Label lblTitle;
        private Label lblAccentLine;
        private Label lblSubtitle;
        private Label lblBrandText;
        private Label lblWelcomeTitle;
        private Label lblWelcomeSub;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Label lblNoAccount;
        private Button btnRegister;
    }
}
