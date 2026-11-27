namespace ShopApp.WinForms
{
    partial class FormOrderCreate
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            lblHeaderTitle = new Label();
            lblSubtitle = new Label();
            groupClient = new GroupBox();
            lblClient = new Label();
            cmbClient = new ComboBox();
            groupAddItem = new GroupBox();
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            btnAddItem = new Button();
            panelItems = new Panel();
            lblItemsTitle = new Label();
            dgvItems = new DataGridView();
            btnRemoveItem = new Button();
            groupDetails = new GroupBox();
            lblShippingMethod = new Label();
            cmbShippingMethod = new ComboBox();
            lblShippingCost = new Label();
            txtShippingCost = new TextBox();
            lblPaymentMethod = new Label();
            cmbPaymentMethod = new ComboBox();
            lblDiscount = new Label();
            txtDiscount = new TextBox();
            panelTotal = new Panel();
            lblTotalLabel = new Label();
            lblTotalAmount = new Label();
            panelButtons = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            panelHeader.SuspendLayout();
            groupClient.SuspendLayout();
            groupAddItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            groupDetails.SuspendLayout();
            panelTotal.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(40, 167, 69);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(850, 70);
            panelHeader.TabIndex = 6;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(810, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "\U0001f6d2  Создание нового заказа";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(220, 245, 220);
            lblSubtitle.Location = new Point(20, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(810, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Заполните данные клиента и добавьте товары в заказ";
            // 
            // groupClient
            // 
            groupClient.Controls.Add(lblClient);
            groupClient.Controls.Add(cmbClient);
            groupClient.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupClient.ForeColor = Color.FromArgb(40, 167, 69);
            groupClient.Location = new Point(15, 85);
            groupClient.Name = "groupClient";
            groupClient.Size = new Size(820, 65);
            groupClient.TabIndex = 4;
            groupClient.TabStop = false;
            groupClient.Text = "👤  Клиент";
            // 
            // lblClient
            // 
            lblClient.AutoSize = true;
            lblClient.Font = new Font("Segoe UI", 9F);
            lblClient.ForeColor = Color.FromArgb(80, 80, 80);
            lblClient.Location = new Point(15, 28);
            lblClient.Name = "lblClient";
            lblClient.Size = new Size(111, 15);
            lblClient.TabIndex = 0;
            lblClient.Text = "Выберите клиента:";
            // 
            // cmbClient
            // 
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClient.FlatStyle = FlatStyle.Flat;
            cmbClient.Font = new Font("Segoe UI", 10F);
            cmbClient.Location = new Point(140, 25);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(660, 25);
            cmbClient.TabIndex = 1;
            // 
            // groupAddItem
            // 
            groupAddItem.Controls.Add(lblProduct);
            groupAddItem.Controls.Add(cmbProduct);
            groupAddItem.Controls.Add(lblQuantity);
            groupAddItem.Controls.Add(numQuantity);
            groupAddItem.Controls.Add(btnAddItem);
            groupAddItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupAddItem.ForeColor = Color.FromArgb(0, 123, 255);
            groupAddItem.Location = new Point(15, 160);
            groupAddItem.Name = "groupAddItem";
            groupAddItem.Size = new Size(820, 65);
            groupAddItem.TabIndex = 3;
            groupAddItem.TabStop = false;
            groupAddItem.Text = "📦  Добавление товара";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 9F);
            lblProduct.ForeColor = Color.FromArgb(80, 80, 80);
            lblProduct.Location = new Point(15, 28);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(42, 15);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "Товар:";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.FlatStyle = FlatStyle.Flat;
            cmbProduct.Font = new Font("Segoe UI", 10F);
            cmbProduct.Location = new Point(70, 25);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(400, 25);
            cmbProduct.TabIndex = 1;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 9F);
            lblQuantity.ForeColor = Color.FromArgb(80, 80, 80);
            lblQuantity.Location = new Point(485, 28);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(49, 15);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Кол-во:";
            // 
            // numQuantity
            // 
            numQuantity.Font = new Font("Segoe UI", 10F);
            numQuantity.Location = new Point(540, 25);
            numQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(70, 25);
            numQuantity.TabIndex = 3;
            numQuantity.TextAlign = HorizontalAlignment.Center;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = Color.FromArgb(0, 123, 255);
            btnAddItem.Cursor = Cursors.Hand;
            btnAddItem.FlatAppearance.BorderSize = 0;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(625, 24);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(180, 28);
            btnAddItem.TabIndex = 4;
            btnAddItem.Text = "➕  Добавить в заказ";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // panelItems
            // 
            panelItems.BackColor = Color.White;
            panelItems.Controls.Add(lblItemsTitle);
            panelItems.Controls.Add(dgvItems);
            panelItems.Controls.Add(btnRemoveItem);
            panelItems.Location = new Point(15, 235);
            panelItems.Name = "panelItems";
            panelItems.Size = new Size(820, 200);
            panelItems.TabIndex = 2;
            // 
            // lblItemsTitle
            // 
            lblItemsTitle.AutoSize = true;
            lblItemsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblItemsTitle.ForeColor = Color.FromArgb(80, 80, 80);
            lblItemsTitle.Location = new Point(5, 5);
            lblItemsTitle.Name = "lblItemsTitle";
            lblItemsTitle.Size = new Size(123, 15);
            lblItemsTitle.TabIndex = 0;
            lblItemsTitle.Text = "📋  Позиции заказа:";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 123, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(3);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvItems.ColumnHeadersHeight = 35;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(3);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 235, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvItems.DefaultCellStyle = dataGridViewCellStyle3;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.Font = new Font("Segoe UI", 9F);
            dgvItems.GridColor = Color.FromArgb(230, 230, 230);
            dgvItems.Location = new Point(5, 28);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowTemplate.Height = 30;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(720, 167);
            dgvItems.TabIndex = 1;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.FromArgb(220, 53, 69);
            btnRemoveItem.Cursor = Cursors.Hand;
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Location = new Point(735, 28);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(80, 167);
            btnRemoveItem.TabIndex = 2;
            btnRemoveItem.Text = "🗑️\r\nУдалить\r\nпозицию";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // groupDetails
            // 
            groupDetails.Controls.Add(lblShippingMethod);
            groupDetails.Controls.Add(cmbShippingMethod);
            groupDetails.Controls.Add(lblShippingCost);
            groupDetails.Controls.Add(txtShippingCost);
            groupDetails.Controls.Add(lblPaymentMethod);
            groupDetails.Controls.Add(cmbPaymentMethod);
            groupDetails.Controls.Add(lblDiscount);
            groupDetails.Controls.Add(txtDiscount);
            groupDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupDetails.ForeColor = Color.FromArgb(108, 90, 200);
            groupDetails.Location = new Point(15, 445);
            groupDetails.Name = "groupDetails";
            groupDetails.Size = new Size(820, 110);
            groupDetails.TabIndex = 0;
            groupDetails.TabStop = false;
            groupDetails.Text = "  Детали заказа";
            // 
            // lblShippingMethod
            // 
            lblShippingMethod.AutoSize = true;
            lblShippingMethod.Font = new Font("Segoe UI", 9F);
            lblShippingMethod.ForeColor = Color.FromArgb(80, 80, 80);
            lblShippingMethod.Location = new Point(15, 28);
            lblShippingMethod.Name = "lblShippingMethod";
            lblShippingMethod.Size = new Size(104, 15);
            lblShippingMethod.TabIndex = 0;
            lblShippingMethod.Text = "Способ доставки:";
            // 
            // cmbShippingMethod
            // 
            cmbShippingMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbShippingMethod.FlatStyle = FlatStyle.Flat;
            cmbShippingMethod.Font = new Font("Segoe UI", 10F);
            cmbShippingMethod.Location = new Point(140, 25);
            cmbShippingMethod.Name = "cmbShippingMethod";
            cmbShippingMethod.Size = new Size(200, 25);
            cmbShippingMethod.TabIndex = 1;
            // 
            // lblShippingCost
            // 
            lblShippingCost.AutoSize = true;
            lblShippingCost.Font = new Font("Segoe UI", 9F);
            lblShippingCost.ForeColor = Color.FromArgb(80, 80, 80);
            lblShippingCost.Location = new Point(360, 28);
            lblShippingCost.Name = "lblShippingCost";
            lblShippingCost.Size = new Size(139, 15);
            lblShippingCost.TabIndex = 2;
            lblShippingCost.Text = "Стоимость доставки ($):";
            // 
            // txtShippingCost
            // 
            txtShippingCost.Font = new Font("Segoe UI", 10F);
            txtShippingCost.Location = new Point(520, 25);
            txtShippingCost.Name = "txtShippingCost";
            txtShippingCost.Size = new Size(100, 25);
            txtShippingCost.TabIndex = 3;
            txtShippingCost.Text = "0";
            txtShippingCost.TextAlign = HorizontalAlignment.Right;
            txtShippingCost.TextChanged += txtShippingCost_TextChanged;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 9F);
            lblPaymentMethod.ForeColor = Color.FromArgb(80, 80, 80);
            lblPaymentMethod.Location = new Point(15, 65);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(96, 15);
            lblPaymentMethod.TabIndex = 4;
            lblPaymentMethod.Text = "Способ оплаты:";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.FlatStyle = FlatStyle.Flat;
            cmbPaymentMethod.Font = new Font("Segoe UI", 10F);
            cmbPaymentMethod.Location = new Point(140, 62);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(200, 25);
            cmbPaymentMethod.TabIndex = 5;
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Font = new Font("Segoe UI", 9F);
            lblDiscount.ForeColor = Color.FromArgb(80, 80, 80);
            lblDiscount.Location = new Point(360, 65);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(66, 15);
            lblDiscount.TabIndex = 6;
            lblDiscount.Text = "Скидка ($):";
            // 
            // txtDiscount
            // 
            txtDiscount.Font = new Font("Segoe UI", 10F);
            txtDiscount.Location = new Point(520, 62);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(100, 25);
            txtDiscount.TabIndex = 7;
            txtDiscount.Text = "0";
            txtDiscount.TextAlign = HorizontalAlignment.Right;
            txtDiscount.TextChanged += txtDiscount_TextChanged;
            // 
            // panelTotal
            // 
            panelTotal.BackColor = Color.FromArgb(245, 248, 252);
            panelTotal.Controls.Add(lblTotalLabel);
            panelTotal.Controls.Add(lblTotalAmount);
            panelTotal.Location = new Point(640, 560);
            panelTotal.Name = "panelTotal";
            panelTotal.Size = new Size(195, 54);
            panelTotal.TabIndex = 1;
            // 
            // lblTotalLabel
            // 
            lblTotalLabel.AutoSize = true;
            lblTotalLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalLabel.ForeColor = Color.FromArgb(80, 80, 80);
            lblTotalLabel.Location = new Point(10, 8);
            lblTotalLabel.Name = "lblTotalLabel";
            lblTotalLabel.Size = new Size(54, 19);
            lblTotalLabel.TabIndex = 0;
            lblTotalLabel.Text = "Итого:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(40, 167, 69);
            lblTotalAmount.Location = new Point(10, 25);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(61, 25);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "$0.00";
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(245, 245, 245);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 620);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(850, 70);
            panelButtons.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(530, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾  Сохранить заказ";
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
            btnCancel.Location = new Point(690, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌  Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormOrderCreate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(850, 690);
            Controls.Add(groupDetails);
            Controls.Add(panelTotal);
            Controls.Add(panelItems);
            Controls.Add(groupAddItem);
            Controls.Add(groupClient);
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormOrderCreate";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Создание нового заказа";
            panelHeader.ResumeLayout(false);
            groupClient.ResumeLayout(false);
            groupClient.PerformLayout();
            groupAddItem.ResumeLayout(false);
            groupAddItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            panelItems.ResumeLayout(false);
            panelItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            groupDetails.ResumeLayout(false);
            groupDetails.PerformLayout();
            panelTotal.ResumeLayout(false);
            panelTotal.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private GroupBox groupClient;
        private Label lblClient;
        private ComboBox cmbClient;
        private GroupBox groupAddItem;
        private Label lblProduct;
        private ComboBox cmbProduct;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btnAddItem;
        private Panel panelItems;
        private Label lblItemsTitle;
        private DataGridView dgvItems;
        private Button btnRemoveItem;
        private GroupBox groupDetails;
        private Label lblShippingMethod;
        private ComboBox cmbShippingMethod;
        private Label lblShippingCost;
        private TextBox txtShippingCost;
        private Label lblPaymentMethod;
        private ComboBox cmbPaymentMethod;
        private Label lblDiscount;
        private TextBox txtDiscount;
        private Panel panelTotal;
        private Label lblTotalLabel;
        private Label lblTotalAmount;
        private Panel panelButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}