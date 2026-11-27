namespace ShopApp.WinForms
{
    partial class FormRegister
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
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            groupAccount = new GroupBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnShowPassword = new Button();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            btnShowConfirmPassword = new Button();
            groupPersonal = new GroupBox();
            lblFio = new Label();
            txtFio = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblBirthDate = new Label();
            dtpBirthDate = new DateTimePicker();
            panelButtons = new Panel();
            btnRegister = new Button();
            btnCancel = new Button();
            panelHeader.SuspendLayout();
            groupAccount.SuspendLayout();
            groupPersonal.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(45, 100, 180);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(600, 80);
            panelHeader.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(560, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "👤  Регистрация нового пользователя";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(220, 230, 255);
            lblSubtitle.Location = new Point(20, 45);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(560, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Заполните все поля для создания аккаунта";
            // 
            // groupAccount
            // 
            groupAccount.Controls.Add(lblEmail);
            groupAccount.Controls.Add(txtEmail);
            groupAccount.Controls.Add(lblPassword);
            groupAccount.Controls.Add(txtPassword);
            groupAccount.Controls.Add(btnShowPassword);
            groupAccount.Controls.Add(lblConfirmPassword);
            groupAccount.Controls.Add(txtConfirmPassword);
            groupAccount.Controls.Add(btnShowConfirmPassword);
            groupAccount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupAccount.ForeColor = Color.FromArgb(45, 100, 180);
            groupAccount.Location = new Point(20, 95);
            groupAccount.Name = "groupAccount";
            groupAccount.Size = new Size(560, 180);
            groupAccount.TabIndex = 1;
            groupAccount.TabStop = false;
            groupAccount.Text = "🔐  Данные для входа";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.ForeColor = Color.FromArgb(80, 80, 80);
            lblEmail.Location = new Point(15, 30);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(109, 15);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "📧  Email (логин): *";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(200, 27);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(340, 25);
            txtEmail.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F);
            lblPassword.ForeColor = Color.FromArgb(80, 80, 80);
            lblPassword.Location = new Point(15, 68);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(182, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "🔒  Пароль: * (мин. 6 символов)";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(200, 65);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(290, 25);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackColor = Color.FromArgb(230, 230, 230);
            btnShowPassword.Cursor = Cursors.Hand;
            btnShowPassword.FlatAppearance.BorderSize = 0;
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.Font = new Font("Segoe UI", 9F);
            btnShowPassword.Location = new Point(495, 65);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(45, 25);
            btnShowPassword.TabIndex = 4;
            btnShowPassword.Text = "👁";
            btnShowPassword.UseVisualStyleBackColor = false;
            btnShowPassword.Click += btnShowPassword_Click;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9F);
            lblConfirmPassword.ForeColor = Color.FromArgb(80, 80, 80);
            lblConfirmPassword.Location = new Point(15, 108);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(166, 15);
            lblConfirmPassword.TabIndex = 5;
            lblConfirmPassword.Text = "🔒  Подтверждение пароля: *";
            btnShowConfirmPassword.Click += btnShowConfirmPassword_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(200, 105);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(290, 25);
            txtConfirmPassword.TabIndex = 6;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnShowConfirmPassword
            // 
            btnShowConfirmPassword.BackColor = Color.FromArgb(230, 230, 230);
            btnShowConfirmPassword.Cursor = Cursors.Hand;
            btnShowConfirmPassword.FlatAppearance.BorderSize = 0;
            btnShowConfirmPassword.FlatStyle = FlatStyle.Flat;
            btnShowConfirmPassword.Font = new Font("Segoe UI", 9F);
            btnShowConfirmPassword.Location = new Point(495, 105);
            btnShowConfirmPassword.Name = "btnShowConfirmPassword";
            btnShowConfirmPassword.Size = new Size(45, 25);
            btnShowConfirmPassword.TabIndex = 7;
            btnShowConfirmPassword.Text = "👁";
            btnShowConfirmPassword.UseVisualStyleBackColor = false;
            // 
            // groupPersonal
            // 
            groupPersonal.Controls.Add(lblFio);
            groupPersonal.Controls.Add(txtFio);
            groupPersonal.Controls.Add(lblPhone);
            groupPersonal.Controls.Add(txtPhone);
            groupPersonal.Controls.Add(lblBirthDate);
            groupPersonal.Controls.Add(dtpBirthDate);
            groupPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupPersonal.ForeColor = Color.FromArgb(45, 100, 180);
            groupPersonal.Location = new Point(20, 285);
            groupPersonal.Name = "groupPersonal";
            groupPersonal.Size = new Size(560, 140);
            groupPersonal.TabIndex = 0;
            groupPersonal.TabStop = false;
            groupPersonal.Text = "👤  Личная информация";
            // 
            // lblFio
            // 
            lblFio.AutoSize = true;
            lblFio.Font = new Font("Segoe UI", 9F);
            lblFio.ForeColor = Color.FromArgb(80, 80, 80);
            lblFio.Location = new Point(15, 30);
            lblFio.Name = "lblFio";
            lblFio.Size = new Size(63, 15);
            lblFio.TabIndex = 0;
            lblFio.Text = "📝  ФИО: *";
            // 
            // txtFio
            // 
            txtFio.Font = new Font("Segoe UI", 10F);
            txtFio.Location = new Point(200, 27);
            txtFio.Name = "txtFio";
            txtFio.Size = new Size(340, 25);
            txtFio.TabIndex = 1;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F);
            lblPhone.ForeColor = Color.FromArgb(80, 80, 80);
            lblPhone.Location = new Point(15, 65);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(84, 15);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "📞  Телефон: *";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(200, 62);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(340, 25);
            txtPhone.TabIndex = 3;
            txtPhone.Text = "+7 (";
            // 
            // lblBirthDate
            // 
            lblBirthDate.AutoSize = true;
            lblBirthDate.Font = new Font("Segoe UI", 9F);
            lblBirthDate.ForeColor = Color.FromArgb(80, 80, 80);
            lblBirthDate.Location = new Point(15, 100);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Size = new Size(171, 15);
            lblBirthDate.TabIndex = 4;
            lblBirthDate.Text = "📅  Дата рождения: * (18+ лет)";
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Font = new Font("Segoe UI", 10F);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(200, 97);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(200, 25);
            dtpBirthDate.TabIndex = 5;
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(245, 245, 245);
            panelButtons.Controls.Add(btnRegister);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 430);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(600, 70);
            panelButtons.TabIndex = 2;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(40, 167, 69);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(290, 18);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(145, 35);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "✅  Зарегистрироваться";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.FromArgb(80, 80, 80);
            btnCancel.Location = new Point(445, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(135, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌  Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(600, 500);
            Controls.Add(groupPersonal);
            Controls.Add(groupAccount);
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Регистрация";
            panelHeader.ResumeLayout(false);
            groupAccount.ResumeLayout(false);
            groupAccount.PerformLayout();
            groupPersonal.ResumeLayout(false);
            groupPersonal.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private GroupBox groupAccount;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnShowPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Button btnShowConfirmPassword;
        private GroupBox groupPersonal;
        private Label lblFio;
        private TextBox txtFio;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblBirthDate;
        private DateTimePicker dtpBirthDate;
        private Panel panelButtons;
        private Button btnRegister;
        private Button btnCancel;
    }
}