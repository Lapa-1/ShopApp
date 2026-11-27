namespace ShopApp.WinForms
{
    partial class FormSelectRole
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
            panelCurrent = new Panel();
            lblCurrentLabel = new Label();
            lblCurrentRole = new Label();
            panelSelect = new Panel();
            lblSelectLabel = new Label();
            cmbRole = new ComboBox();
            panelInfo = new Panel();
            lblInfo = new Label();
            panelButtons = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            panelHeader.SuspendLayout();
            panelCurrent.SuspendLayout();
            panelSelect.SuspendLayout();
            panelInfo.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(108, 90, 200);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(500, 80);
            panelHeader.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(460, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔑  Выбор роли пользователя";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(220, 210, 255);
            lblSubtitle.Location = new Point(20, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(460, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Выберите роль для назначения пользователю";
            // 
            // panelCurrent
            // 
            panelCurrent.BackColor = Color.FromArgb(245, 243, 252);
            panelCurrent.Controls.Add(lblCurrentLabel);
            panelCurrent.Controls.Add(lblCurrentRole);
            panelCurrent.Location = new Point(20, 95);
            panelCurrent.Name = "panelCurrent";
            panelCurrent.Size = new Size(460, 50);
            panelCurrent.TabIndex = 2;
            // 
            // lblCurrentLabel
            // 
            lblCurrentLabel.AutoSize = true;
            lblCurrentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCurrentLabel.ForeColor = Color.FromArgb(80, 80, 80);
            lblCurrentLabel.Location = new Point(15, 16);
            lblCurrentLabel.Name = "lblCurrentLabel";
            lblCurrentLabel.Size = new Size(97, 15);
            lblCurrentLabel.TabIndex = 0;
            lblCurrentLabel.Text = "  Текущая роль:";
            // 
            // lblCurrentRole
            // 
            lblCurrentRole.AutoSize = true;
            lblCurrentRole.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCurrentRole.ForeColor = Color.FromArgb(108, 90, 200);
            lblCurrentRole.Location = new Point(130, 14);
            lblCurrentRole.Name = "lblCurrentRole";
            lblCurrentRole.Size = new Size(24, 20);
            lblCurrentRole.TabIndex = 1;
            lblCurrentRole.Text = "—";
            // 
            // panelSelect
            // 
            panelSelect.BackColor = Color.White;
            panelSelect.Controls.Add(lblSelectLabel);
            panelSelect.Controls.Add(cmbRole);
            panelSelect.Location = new Point(20, 160);
            panelSelect.Name = "panelSelect";
            panelSelect.Size = new Size(460, 100);
            panelSelect.TabIndex = 1;
            // 
            // lblSelectLabel
            // 
            lblSelectLabel.AutoSize = true;
            lblSelectLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectLabel.ForeColor = Color.FromArgb(80, 80, 80);
            lblSelectLabel.Location = new Point(15, 15);
            lblSelectLabel.Name = "lblSelectLabel";
            lblSelectLabel.Size = new Size(160, 15);
            lblSelectLabel.TabIndex = 0;
            lblSelectLabel.Text = "🎯  Выберите новую роль:";
            // 
            // cmbRole
            // 
            cmbRole.BackColor = Color.White;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 11F);
            cmbRole.ForeColor = Color.FromArgb(50, 50, 50);
            cmbRole.Location = new Point(15, 40);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(430, 28);
            cmbRole.TabIndex = 1;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // panelInfo
            // 
            panelInfo.BackColor = Color.FromArgb(255, 248, 220);
            panelInfo.Controls.Add(lblInfo);
            panelInfo.Location = new Point(20, 275);
            panelInfo.Name = "panelInfo";
            panelInfo.Size = new Size(460, 50);
            panelInfo.TabIndex = 0;
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(133, 100, 4);
            lblInfo.Location = new Point(15, 12);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(430, 30);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "⚠️  При назначении новой роли предыдущая роль будет удалена";
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(245, 245, 245);
            panelButtons.Controls.Add(btnOk);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 350);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(500, 70);
            panelButtons.TabIndex = 3;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(108, 90, 200);
            btnOk.Cursor = Cursors.Hand;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(270, 18);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 35);
            btnOk.TabIndex = 0;
            btnOk.Text = "✅  OK";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.FromArgb(80, 80, 80);
            btnCancel.Location = new Point(380, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌ Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormSelectRole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(500, 420);
            Controls.Add(panelInfo);
            Controls.Add(panelSelect);
            Controls.Add(panelCurrent);
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormSelectRole";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выбор роли";
            panelHeader.ResumeLayout(false);
            panelCurrent.ResumeLayout(false);
            panelCurrent.PerformLayout();
            panelSelect.ResumeLayout(false);
            panelSelect.PerformLayout();
            panelInfo.ResumeLayout(false);
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelCurrent;
        private Label lblCurrentLabel;
        private Label lblCurrentRole;
        private Panel panelSelect;
        private Label lblSelectLabel;
        private ComboBox cmbRole;
        private Panel panelInfo;
        private Label lblInfo;
        private Panel panelButtons;
        private Button btnOk;
        private Button btnCancel;
    }
}