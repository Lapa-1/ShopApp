namespace ShopApp.WinForms
{
    partial class FormOrders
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
            components = new System.ComponentModel.Container();

            panelHeader = new Panel();
            lblHeaderTitle = new Label();
            lblOrderCount = new Label();

            panelToolbar = new Panel();
            btnCreateOrder = new Button();
            btnChangeStatus = new Button();
            btnDeleteOrder = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            cmbStatusFilter = new ComboBox();
            lblStatusFilter = new Label();
            cmbUserFilter = new ComboBox();
            lblUserFilter = new Label();

            dgvOrders = new DataGridView();

            panelFooter = new Panel();
            lblStatus = new Label();
            lblTotalAmount = new Label();

            panelHeader.SuspendLayout();
            panelToolbar.SuspendLayout();
            panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // ============================================
            // panelHeader - Заголовок
            // ============================================
            panelHeader.BackColor = Color.FromArgb(45, 100, 180);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Size = new Size(1200, 60);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblOrderCount);

            lblHeaderTitle.AutoSize = false;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 15);
            lblHeaderTitle.Size = new Size(400, 30);
            lblHeaderTitle.Text = "🛒  Управление заказами";

            lblOrderCount.AutoSize = false;
            lblOrderCount.Font = new Font("Segoe UI", 10F);
            lblOrderCount.ForeColor = Color.FromArgb(220, 230, 255);
            lblOrderCount.Location = new Point(950, 18);
            lblOrderCount.Size = new Size(230, 25);
            lblOrderCount.TextAlign = ContentAlignment.MiddleRight;
            lblOrderCount.Text = "Всего заказов: 0";

            // ============================================
            // panelToolbar - Панель инструментов
            // ============================================
            panelToolbar.BackColor = Color.FromArgb(245, 248, 252);
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Size = new Size(1200, 60);
            panelToolbar.Controls.Add(btnCreateOrder);
            panelToolbar.Controls.Add(btnChangeStatus);
            panelToolbar.Controls.Add(btnDeleteOrder);
            panelToolbar.Controls.Add(btnRefresh);
            panelToolbar.Controls.Add(txtSearch);
            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(cmbStatusFilter);
            panelToolbar.Controls.Add(lblStatusFilter);
            panelToolbar.Controls.Add(cmbUserFilter);
            panelToolbar.Controls.Add(lblUserFilter);

            // btnCreateOrder
            btnCreateOrder.BackColor = Color.FromArgb(40, 167, 69);
            btnCreateOrder.FlatAppearance.BorderSize = 0;
            btnCreateOrder.FlatStyle = FlatStyle.Flat;
            btnCreateOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCreateOrder.ForeColor = Color.White;
            btnCreateOrder.Location = new Point(15, 15);
            btnCreateOrder.Size = new Size(160, 32);
            btnCreateOrder.Text = "➕  Создать заказ";
            btnCreateOrder.Cursor = Cursors.Hand;
            btnCreateOrder.Click += btnCreateOrder_Click;

            // btnChangeStatus
            btnChangeStatus.BackColor = Color.FromArgb(0, 123, 255);
            btnChangeStatus.FlatAppearance.BorderSize = 0;
            btnChangeStatus.FlatStyle = FlatStyle.Flat;
            btnChangeStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChangeStatus.ForeColor = Color.White;
            btnChangeStatus.Location = new Point(185, 15);
            btnChangeStatus.Size = new Size(150, 32);
            btnChangeStatus.Text = "🔄  Изменить статус";
            btnChangeStatus.Cursor = Cursors.Hand;
            btnChangeStatus.Click += btnChangeStatus_Click;

            // btnDeleteOrder
            btnDeleteOrder.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteOrder.FlatAppearance.BorderSize = 0;
            btnDeleteOrder.FlatStyle = FlatStyle.Flat;
            btnDeleteOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteOrder.ForeColor = Color.White;
            btnDeleteOrder.Location = new Point(345, 15);
            btnDeleteOrder.Size = new Size(110, 32);
            btnDeleteOrder.Text = "️  Удалить";
            btnDeleteOrder.Cursor = Cursors.Hand;
            btnDeleteOrder.Click += btnDeleteOrder_Click;

            // btnRefresh
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(465, 15);
            btnRefresh.Size = new Size(100, 32);
            btnRefresh.Text = "🔄  Обновить";
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click;

            // lblUserFilter
            lblUserFilter.AutoSize = true;
            lblUserFilter.Font = new Font("Segoe UI", 9F);
            lblUserFilter.ForeColor = Color.FromArgb(80, 80, 80);
            lblUserFilter.Location = new Point(620, 22);
            lblUserFilter.Text = "👤  Клиент:";

            // cmbUserFilter
            cmbUserFilter.Font = new Font("Segoe UI", 9F);
            cmbUserFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserFilter.Location = new Point(685, 18);
            cmbUserFilter.Size = new Size(150, 25);
            cmbUserFilter.SelectedIndexChanged += cmbUserFilter_SelectedIndexChanged;

            // lblStatusFilter
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI", 9F);
            lblStatusFilter.ForeColor = Color.FromArgb(80, 80, 80);
            lblStatusFilter.Location = new Point(850, 22);
            lblStatusFilter.Text = "📊  Статус:";

            // cmbStatusFilter
            cmbStatusFilter.Font = new Font("Segoe UI", 9F);
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Location = new Point(910, 18);
            cmbStatusFilter.Size = new Size(130, 25);
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.ForeColor = Color.FromArgb(80, 80, 80);
            lblSearch.Location = new Point(1050, 22);
            lblSearch.Text = "🔍  Поиск:";

            // txtSearch
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(1105, 18);
            txtSearch.Size = new Size(80, 25);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // ============================================
            // dgvOrders - Таблица заказов
            // ============================================
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvOrders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvOrders.ColumnHeadersHeight = 40;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.EnableHeadersVisualStyles = false;
            dgvOrders.GridColor = Color.FromArgb(230, 230, 230);
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.RowTemplate.Height = 35;
            dgvOrders.Font = new Font("Segoe UI", 10F);
            dgvOrders.CellDoubleClick += dgvOrders_CellDoubleClick;

            // Стиль заголовков
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 100, 180);
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvOrders.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvOrders.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Стиль строк
            dgvOrders.DefaultCellStyle.BackColor = Color.White;
            dgvOrders.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvOrders.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgvOrders.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvOrders.DefaultCellStyle.Padding = new Padding(5);
            dgvOrders.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Чередование строк
            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // ============================================
            // panelFooter - Нижняя панель
            // ============================================
            panelFooter.BackColor = Color.FromArgb(245, 248, 252);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Size = new Size(1200, 35);
            panelFooter.Controls.Add(lblStatus);
            panelFooter.Controls.Add(lblTotalAmount);

            lblStatus.AutoSize = false;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            lblStatus.Location = new Point(15, 8);
            lblStatus.Size = new Size(700, 20);
            lblStatus.Text = "💡  Выберите заказ и нажмите кнопку для выполнения действия";

            lblTotalAmount.AutoSize = false;
            lblTotalAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(45, 100, 180);
            lblTotalAmount.Location = new Point(730, 8);
            lblTotalAmount.Size = new Size(455, 20);
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            lblTotalAmount.Text = "Общая сумма: 0 ₽";

            // ============================================
            // FormOrders
            // ============================================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(dgvOrders);
            Controls.Add(panelFooter);
            Controls.Add(panelToolbar);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1000, 600);
            Name = "FormOrders";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление заказами";
            BackColor = Color.White;

            panelHeader.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblOrderCount;
        private Panel panelToolbar;
        private Button btnCreateOrder;
        private Button btnChangeStatus;
        private Button btnDeleteOrder;
        private Button btnRefresh;
        private TextBox txtSearch;
        private Label lblSearch;
        private ComboBox cmbStatusFilter;
        private Label lblStatusFilter;
        private ComboBox cmbUserFilter;
        private Label lblUserFilter;
        private DataGridView dgvOrders;
        private Panel panelFooter;
        private Label lblStatus;
        private Label lblTotalAmount;
    }
}