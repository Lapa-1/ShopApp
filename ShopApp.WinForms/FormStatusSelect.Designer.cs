namespace ShopApp.WinForms
{
    partial class FormStatusSelect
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
            panelStatusList = new Panel();
            btnNew = new Button();
            btnPaid = new Button();
            btnShipped = new Button();
            btnCompleted = new Button();
            btnCancelled = new Button();
            panelCurrent = new Panel();
            lblCurrentLabel = new Label();
            lblCurrentStatus = new Label();
            panelButtons = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            panelHeader.SuspendLayout();
            panelStatusList.SuspendLayout();
            panelCurrent.SuspendLayout();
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
            panelHeader.Size = new Size(450, 80);
            panelHeader.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(410, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔄  Изменение статуса заказа";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(220, 230, 255);
            lblSubtitle.Location = new Point(20, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(410, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Выберите новый статус для заказа";
            // 
            // panelStatusList
            // 
            panelStatusList.BackColor = Color.White;
            panelStatusList.Controls.Add(btnNew);
            panelStatusList.Controls.Add(btnPaid);
            panelStatusList.Controls.Add(btnShipped);
            panelStatusList.Controls.Add(btnCompleted);
            panelStatusList.Controls.Add(btnCancelled);
            panelStatusList.Location = new Point(20, 160);
            panelStatusList.Name = "panelStatusList";
            panelStatusList.Size = new Size(410, 243);
            panelStatusList.TabIndex = 0;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(0, 123, 255);
            btnNew.Cursor = Cursors.Hand;
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(10, 10);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(390, 38);
            btnNew.TabIndex = 0;
            btnNew.Tag = "новый";
            btnNew.Text = "📋  Новый";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnStatus_Click;
            // 
            // btnPaid
            // 
            btnPaid.BackColor = Color.FromArgb(40, 167, 69);
            btnPaid.Cursor = Cursors.Hand;
            btnPaid.FlatAppearance.BorderSize = 0;
            btnPaid.FlatStyle = FlatStyle.Flat;
            btnPaid.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPaid.ForeColor = Color.White;
            btnPaid.Location = new Point(10, 56);
            btnPaid.Name = "btnPaid";
            btnPaid.Size = new Size(390, 38);
            btnPaid.TabIndex = 1;
            btnPaid.Tag = "оплачен";
            btnPaid.Text = "💳  Оплачен";
            btnPaid.UseVisualStyleBackColor = false;
            btnPaid.Click += btnStatus_Click;
            // 
            // btnShipped
            // 
            btnShipped.BackColor = Color.FromArgb(255, 193, 7);
            btnShipped.Cursor = Cursors.Hand;
            btnShipped.FlatAppearance.BorderSize = 0;
            btnShipped.FlatStyle = FlatStyle.Flat;
            btnShipped.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnShipped.ForeColor = Color.Black;
            btnShipped.Location = new Point(10, 102);
            btnShipped.Name = "btnShipped";
            btnShipped.Size = new Size(390, 38);
            btnShipped.TabIndex = 2;
            btnShipped.Tag = "отгружен";
            btnShipped.Text = "  Отгружен";
            btnShipped.UseVisualStyleBackColor = false;
            btnShipped.Click += btnStatus_Click;
            // 
            // btnCompleted
            // 
            btnCompleted.BackColor = Color.FromArgb(108, 90, 200);
            btnCompleted.Cursor = Cursors.Hand;
            btnCompleted.FlatAppearance.BorderSize = 0;
            btnCompleted.FlatStyle = FlatStyle.Flat;
            btnCompleted.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCompleted.ForeColor = Color.White;
            btnCompleted.Location = new Point(10, 148);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(390, 38);
            btnCompleted.TabIndex = 3;
            btnCompleted.Tag = "завершён";
            btnCompleted.Text = "✅  Завершён";
            btnCompleted.UseVisualStyleBackColor = false;
            btnCompleted.Click += btnStatus_Click;
            // 
            // btnCancelled
            // 
            btnCancelled.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelled.Cursor = Cursors.Hand;
            btnCancelled.FlatAppearance.BorderSize = 0;
            btnCancelled.FlatStyle = FlatStyle.Flat;
            btnCancelled.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancelled.ForeColor = Color.White;
            btnCancelled.Location = new Point(10, 194);
            btnCancelled.Name = "btnCancelled";
            btnCancelled.Size = new Size(390, 38);
            btnCancelled.TabIndex = 4;
            btnCancelled.Tag = "отменён";
            btnCancelled.Text = "❌  Отменён";
            btnCancelled.UseVisualStyleBackColor = false;
            btnCancelled.Click += btnStatus_Click;
            // 
            // panelCurrent
            // 
            panelCurrent.BackColor = Color.FromArgb(245, 248, 252);
            panelCurrent.Controls.Add(lblCurrentLabel);
            panelCurrent.Controls.Add(lblCurrentStatus);
            panelCurrent.Location = new Point(20, 95);
            panelCurrent.Name = "panelCurrent";
            panelCurrent.Size = new Size(410, 50);
            panelCurrent.TabIndex = 1;
            // 
            // lblCurrentLabel
            // 
            lblCurrentLabel.AutoSize = true;
            lblCurrentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCurrentLabel.ForeColor = Color.FromArgb(80, 80, 80);
            lblCurrentLabel.Location = new Point(15, 16);
            lblCurrentLabel.Name = "lblCurrentLabel";
            lblCurrentLabel.Size = new Size(119, 15);
            lblCurrentLabel.TabIndex = 0;
            lblCurrentLabel.Text = "📌  Текущий статус:";
            // 
            // lblCurrentStatus
            // 
            lblCurrentStatus.AutoSize = true;
            lblCurrentStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCurrentStatus.ForeColor = Color.FromArgb(45, 100, 180);
            lblCurrentStatus.Location = new Point(140, 14);
            lblCurrentStatus.Name = "lblCurrentStatus";
            lblCurrentStatus.Size = new Size(57, 20);
            lblCurrentStatus.TabIndex = 1;
            lblCurrentStatus.Text = "новый";
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(245, 245, 245);
            panelButtons.Controls.Add(btnOk);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 415);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(450, 70);
            panelButtons.TabIndex = 2;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(45, 100, 180);
            btnOk.Cursor = Cursors.Hand;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(210, 18);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(110, 35);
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
            btnCancel.Location = new Point(330, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌  Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormStatusSelect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(450, 485);
            Controls.Add(panelStatusList);
            Controls.Add(panelCurrent);
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormStatusSelect";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выбор статуса";
            panelHeader.ResumeLayout(false);
            panelStatusList.ResumeLayout(false);
            panelCurrent.ResumeLayout(false);
            panelCurrent.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelStatusList;
        private Button btnNew;
        private Button btnPaid;
        private Button btnShipped;
        private Button btnCompleted;
        private Button btnCancelled;
        private Panel panelCurrent;
        private Label lblCurrentLabel;
        private Label lblCurrentStatus;
        private Panel panelButtons;
        private Button btnOk;
        private Button btnCancel;
    }
}