namespace ShopApp.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelLeft = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblVersion = new Label();
            panelRight = new Panel();
            lblWelcome = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnShowPassword = new Button();
            btnLogin = new Button();
            btnRegister = new Button();
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(45, 100, 180);
            panelLeft.Controls.Add(lblTitle);
            panelLeft.Controls.Add(lblSubtitle);
            panelLeft.Controls.Add(lblVersion);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(280, 500);
            panelLeft.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 210);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(240, 40);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "ShopApp";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(220, 230, 255);
            lblSubtitle.Location = new Point(20, 250);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(240, 60);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Система управления\nмагазином";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblVersion
            // 
            lblVersion.Font = new Font("Segoe UI", 8F);
            lblVersion.ForeColor = Color.FromArgb(180, 200, 240);
            lblVersion.Location = new Point(20, 450);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(240, 30);
            lblVersion.TabIndex = 3;
            lblVersion.Text = "Версия 1.0 | © 2026";
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(lblWelcome);
            panelRight.Controls.Add(lblEmail);
            panelRight.Controls.Add(txtEmail);
            panelRight.Controls.Add(lblPassword);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(btnShowPassword);
            panelRight.Controls.Add(btnLogin);
            panelRight.Controls.Add(btnRegister);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(280, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(440, 500);
            panelRight.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(45, 100, 180);
            lblWelcome.Location = new Point(40, 50);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(400, 40);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Добро пожаловать!";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(80, 80, 80);
            lblEmail.Location = new Point(40, 130);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(100, 15);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "📧  Email (логин)";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(40, 155);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(380, 27);
            txtEmail.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(80, 80, 80);
            lblPassword.Location = new Point(40, 210);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(69, 15);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "🔒  Пароль";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(40, 235);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(330, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackColor = Color.FromArgb(230, 230, 230);
            btnShowPassword.Cursor = Cursors.Hand;
            btnShowPassword.FlatAppearance.BorderSize = 0;
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.Font = new Font("Segoe UI", 9F);
            btnShowPassword.Location = new Point(375, 235);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(45, 30);
            btnShowPassword.TabIndex = 5;
            btnShowPassword.Text = "👁";
            btnShowPassword.UseVisualStyleBackColor = false;
            btnShowPassword.Click += btnShowPassword_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(45, 100, 180);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 300);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(380, 45);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "🚀  Войти в систему";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.White;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderColor = Color.FromArgb(45, 100, 180);
            btnRegister.FlatAppearance.BorderSize = 2;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F);
            btnRegister.ForeColor = Color.FromArgb(45, 100, 180);
            btnRegister.Location = new Point(40, 360);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(380, 40);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "✨  Нет аккаунта? Зарегистрироваться";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(720, 500);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ShopApp - Вход в систему";
            panelLeft.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private Panel panelRight;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblWelcome;
        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblVersion;
        private Button btnShowPassword;
    }
}