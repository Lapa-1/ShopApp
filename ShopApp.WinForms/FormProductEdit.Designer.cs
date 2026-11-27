namespace ShopApp.WinForms
{
    partial class FormProductEdit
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
            lblHeaderTitle = new Label();
            groupMainInfo = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            groupPrice = new GroupBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblDiscountedPrice = new Label();
            txtDiscountedPrice = new TextBox();
            groupDetails = new GroupBox();
            lblWeight = new Label();
            txtWeight = new TextBox();
            lblGuarantee = new Label();
            txtGuarantee = new TextBox();
            groupCategory = new GroupBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            panelButtons = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            panelHeader.SuspendLayout();
            groupMainInfo.SuspendLayout();
            groupPrice.SuspendLayout();
            groupDetails.SuspendLayout();
            groupCategory.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(45, 100, 180);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(550, 60);
            panelHeader.TabIndex = 5;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 15);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(510, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "📦  Редактирование товара";
            // 
            // groupMainInfo
            // 
            groupMainInfo.Controls.Add(lblName);
            groupMainInfo.Controls.Add(txtName);
            groupMainInfo.Controls.Add(lblDescription);
            groupMainInfo.Controls.Add(txtDescription);
            groupMainInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupMainInfo.ForeColor = Color.FromArgb(45, 100, 180);
            groupMainInfo.Location = new Point(20, 75);
            groupMainInfo.Name = "groupMainInfo";
            groupMainInfo.Size = new Size(510, 110);
            groupMainInfo.TabIndex = 3;
            groupMainInfo.TabStop = false;
            groupMainInfo.Text = "Основная информация";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F);
            lblName.ForeColor = Color.FromArgb(80, 80, 80);
            lblName.Location = new Point(15, 28);
            lblName.Name = "lblName";
            lblName.Size = new Size(102, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Название товара:";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(150, 25);
            txtName.Name = "txtName";
            txtName.Size = new Size(340, 25);
            txtName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.ForeColor = Color.FromArgb(80, 80, 80);
            lblDescription.Location = new Point(15, 65);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(65, 15);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Описание:";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(150, 62);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(340, 25);
            txtDescription.TabIndex = 3;
            // 
            // groupPrice
            // 
            groupPrice.Controls.Add(lblPrice);
            groupPrice.Controls.Add(txtPrice);
            groupPrice.Controls.Add(lblDiscountedPrice);
            groupPrice.Controls.Add(txtDiscountedPrice);
            groupPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupPrice.ForeColor = Color.FromArgb(45, 100, 180);
            groupPrice.Location = new Point(20, 195);
            groupPrice.Name = "groupPrice";
            groupPrice.Size = new Size(510, 110);
            groupPrice.TabIndex = 2;
            groupPrice.TabStop = false;
            groupPrice.Text = "💰  Ценообразование";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F);
            lblPrice.ForeColor = Color.FromArgb(80, 80, 80);
            lblPrice.Location = new Point(15, 30);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(110, 15);
            lblPrice.TabIndex = 0;
            lblPrice.Text = "Основная цена ($):";
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Segoe UI", 10F);
            txtPrice.Location = new Point(150, 27);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(150, 25);
            txtPrice.TabIndex = 1;
            // 
            // lblDiscountedPrice
            // 
            lblDiscountedPrice.AutoSize = true;
            lblDiscountedPrice.Font = new Font("Segoe UI", 9F);
            lblDiscountedPrice.ForeColor = Color.FromArgb(80, 80, 80);
            lblDiscountedPrice.Location = new Point(15, 65);
            lblDiscountedPrice.Name = "lblDiscountedPrice";
            lblDiscountedPrice.Size = new Size(119, 15);
            lblDiscountedPrice.TabIndex = 2;
            lblDiscountedPrice.Text = "Цена со скидкой ($):";
            // 
            // txtDiscountedPrice
            // 
            txtDiscountedPrice.Font = new Font("Segoe UI", 10F);
            txtDiscountedPrice.Location = new Point(150, 62);
            txtDiscountedPrice.Name = "txtDiscountedPrice";
            txtDiscountedPrice.Size = new Size(150, 25);
            txtDiscountedPrice.TabIndex = 3;
            // 
            // groupDetails
            // 
            groupDetails.Controls.Add(lblWeight);
            groupDetails.Controls.Add(txtWeight);
            groupDetails.Controls.Add(lblGuarantee);
            groupDetails.Controls.Add(txtGuarantee);
            groupDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupDetails.ForeColor = Color.FromArgb(45, 100, 180);
            groupDetails.Location = new Point(20, 315);
            groupDetails.Name = "groupDetails";
            groupDetails.Size = new Size(510, 110);
            groupDetails.TabIndex = 1;
            groupDetails.TabStop = false;
            groupDetails.Text = "📋  Характеристики";
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Segoe UI", 9F);
            lblWeight.ForeColor = Color.FromArgb(80, 80, 80);
            lblWeight.Location = new Point(15, 30);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(29, 15);
            lblWeight.TabIndex = 0;
            lblWeight.Text = "Вес:";
            // 
            // txtWeight
            // 
            txtWeight.Font = new Font("Segoe UI", 10F);
            txtWeight.Location = new Point(150, 27);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(150, 25);
            txtWeight.TabIndex = 1;
            // 
            // lblGuarantee
            // 
            lblGuarantee.AutoSize = true;
            lblGuarantee.Font = new Font("Segoe UI", 9F);
            lblGuarantee.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuarantee.Location = new Point(15, 65);
            lblGuarantee.Name = "lblGuarantee";
            lblGuarantee.Size = new Size(60, 15);
            lblGuarantee.TabIndex = 2;
            lblGuarantee.Text = "Гарантия:";
            // 
            // txtGuarantee
            // 
            txtGuarantee.Font = new Font("Segoe UI", 10F);
            txtGuarantee.Location = new Point(150, 62);
            txtGuarantee.Name = "txtGuarantee";
            txtGuarantee.Size = new Size(150, 25);
            txtGuarantee.TabIndex = 3;
            // 
            // groupCategory
            // 
            groupCategory.Controls.Add(lblCategory);
            groupCategory.Controls.Add(cmbCategory);
            groupCategory.Controls.Add(lblSupplier);
            groupCategory.Controls.Add(cmbSupplier);
            groupCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupCategory.ForeColor = Color.FromArgb(45, 100, 180);
            groupCategory.Location = new Point(20, 435);
            groupCategory.Name = "groupCategory";
            groupCategory.Size = new Size(510, 110);
            groupCategory.TabIndex = 0;
            groupCategory.TabStop = false;
            groupCategory.Text = "🏷️  Категория и поставщик";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F);
            lblCategory.ForeColor = Color.FromArgb(80, 80, 80);
            lblCategory.Location = new Point(15, 30);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(66, 15);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "Категория:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.Location = new Point(150, 27);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(340, 25);
            cmbCategory.TabIndex = 1;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Font = new Font("Segoe UI", 9F);
            lblSupplier.ForeColor = Color.FromArgb(80, 80, 80);
            lblSupplier.Location = new Point(15, 65);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(73, 15);
            lblSupplier.TabIndex = 2;
            lblSupplier.Text = "Поставщик:";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Font = new Font("Segoe UI", 10F);
            cmbSupplier.Location = new Point(150, 62);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(340, 25);
            cmbSupplier.TabIndex = 3;
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(245, 245, 245);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 580);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(550, 70);
            panelButtons.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(45, 100, 180);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(280, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾  Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.FromArgb(80, 80, 80);
            btnCancel.Location = new Point(410, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌  Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormProductEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(550, 650);
            Controls.Add(groupCategory);
            Controls.Add(groupDetails);
            Controls.Add(groupPrice);
            Controls.Add(groupMainInfo);
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormProductEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Редактирование товара";
            panelHeader.ResumeLayout(false);
            groupMainInfo.ResumeLayout(false);
            groupMainInfo.PerformLayout();
            groupPrice.ResumeLayout(false);
            groupPrice.PerformLayout();
            groupDetails.ResumeLayout(false);
            groupDetails.PerformLayout();
            groupCategory.ResumeLayout(false);
            groupCategory.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private GroupBox groupMainInfo;
        private Label lblName;
        private TextBox txtName;
        private Label lblDescription;
        private TextBox txtDescription;
        private GroupBox groupPrice;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblDiscountedPrice;
        private TextBox txtDiscountedPrice;
        private GroupBox groupDetails;
        private Label lblWeight;
        private TextBox txtWeight;
        private Label lblGuarantee;
        private TextBox txtGuarantee;
        private GroupBox groupCategory;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblSupplier;
        private ComboBox cmbSupplier;
        private Panel panelButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}