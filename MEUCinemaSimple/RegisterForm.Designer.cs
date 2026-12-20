namespace MEUCinemaSimple
{
    partial class RegisterForm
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
            panelTop = new Panel();
            lblTitle = new Label();
            lblTopSub = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            lblRule = new Label();
            btnRegister = new Button();
            btnCancel = new Button();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblTitle);
            panelTop.Controls.Add(lblTopSub);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(480, 96);
            panelTop.TabIndex = 0;
            panelTop.Tag = "brand-panel";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(98, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Tag = "brand-title-sm";
            lblTitle.Text = "Create Account";
            // 
            // lblTopSub
            // 
            lblTopSub.AutoSize = true;
            lblTopSub.Location = new Point(34, 60);
            lblTopSub.Name = "lblTopSub";
            lblTopSub.Size = new Size(245, 15);
            lblTopSub.TabIndex = 1;
            lblTopSub.Tag = "brand-accent";
            lblTopSub.Text = "Join MEU CINEMA to book your seats.";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(32, 120);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(63, 15);
            lblFullName.TabIndex = 1;
            lblFullName.Tag = "field";
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(32, 142);
            txtFullName.MaxLength = 120;
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Your full name";
            txtFullName.Size = new Size(416, 23);
            txtFullName.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(32, 192);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(35, 15);
            lblEmail.TabIndex = 3;
            lblEmail.Tag = "field";
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(32, 214);
            txtEmail.MaxLength = 255;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@example.com";
            txtEmail.Size = new Size(416, 23);
            txtEmail.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(32, 264);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(56, 15);
            lblPassword.TabIndex = 5;
            lblPassword.Tag = "field";
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(32, 286);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "At least 8 characters";
            txtPassword.Size = new Size(416, 23);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(32, 336);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(112, 15);
            lblConfirm.TabIndex = 7;
            lblConfirm.Tag = "field";
            lblConfirm.Text = "Confirm Password";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(32, 358);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PlaceholderText = "Type the password again";
            txtConfirm.Size = new Size(416, 23);
            txtConfirm.TabIndex = 8;
            txtConfirm.UseSystemPasswordChar = true;
            // 
            // lblRule
            // 
            lblRule.AutoSize = true;
            lblRule.Location = new Point(32, 404);
            lblRule.Name = "lblRule";
            lblRule.Size = new Size(364, 15);
            lblRule.TabIndex = 9;
            lblRule.Tag = "hint";
            lblRule.Text = "Use at least 8 characters, with letters and numbers.";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(32, 438);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(416, 44);
            btnRegister.TabIndex = 10;
            btnRegister.Tag = "primary";
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(32, 490);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(416, 40);
            btnCancel.TabIndex = 11;
            btnCancel.Tag = "secondary";
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AcceptButton = btnRegister;
            CancelButton = btnCancel;
            ClientSize = new Size(480, 556);
            Controls.Add(btnCancel);
            Controls.Add(btnRegister);
            Controls.Add(lblRule);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "MEU CINEMA - Register";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTop;
        private Label lblTitle;
        private Label lblTopSub;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Label lblRule;
        private Button btnRegister;
        private Button btnCancel;
    }
}
