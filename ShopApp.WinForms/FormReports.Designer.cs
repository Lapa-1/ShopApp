namespace ShopApp.WinForms
{
    partial class FormReports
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
            lblLastUpdate = new Label();

            panelStats = new Panel();
            cardOrders = new Panel();
            lblOrdersIcon = new Label();
            lblOrdersTitle = new Label();
            lblOrdersCount = new Label();

            cardUsers = new Panel();
            lblUsersIcon = new Label();
            lblUsersTitle = new Label();
            lblUsersCount = new Label();

            cardProducts = new Panel();
            lblProductsIcon = new Label();
            lblProductsTitle = new Label();
            lblProductsCount = new Label();

            cardRevenue = new Panel();
            lblRevenueIcon = new Label();
            lblRevenueTitle = new Label();
            lblRevenueAmount = new Label();

            panelToolbar = new Panel();
            btnRefresh = new Button();
            btnExportOrders = new Button();
            btnExportProducts = new Button();
            lblPeriod = new Label();

            panelTabs = new Panel();
            btnTabStatus = new Button();
            btnTabTopProducts = new Button();
            btnTabTopClients = new Button();
            btnTabSalesByMonth = new Button();

            panelContent = new Panel();

            dgvOrderStatus = new DataGridView();
            dgvTopProducts = new DataGridView();
            dgvTopClients = new DataGridView();
            dgvSalesByMonth = new DataGridView();

            panelFooter = new Panel();
            lblStatus = new Label();
            lblInfo = new Label();

            panelHeader.SuspendLayout();
            panelStats.SuspendLayout();
            cardOrders.SuspendLayout();
            cardUsers.SuspendLayout();
            cardProducts.SuspendLayout();
            cardRevenue.SuspendLayout();
            panelToolbar.SuspendLayout();
            panelTabs.SuspendLayout();
            panelContent.SuspendLayout();
            panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderStatus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopClients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSalesByMonth).BeginInit();
            SuspendLayout();

            // ============================================
            // panelHeader - Заголовок
            // ============================================
            panelHeader.BackColor = Color.FromArgb(45, 100, 180);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Size = new Size(1200, 60);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblLastUpdate);

            lblHeaderTitle.AutoSize = false;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 15);
            lblHeaderTitle.Size = new Size(400, 30);
            lblHeaderTitle.Text = "📊  Отчёты и статистика";

            lblLastUpdate.AutoSize = false;
            lblLastUpdate.Font = new Font("Segoe UI", 9F);
            lblLastUpdate.ForeColor = Color.FromArgb(220, 230, 255);
            lblLastUpdate.Location = new Point(900, 20);
            lblLastUpdate.Size = new Size(280, 20);
            lblLastUpdate.TextAlign = ContentAlignment.MiddleRight;
            lblLastUpdate.Text = "Обновлено: —";

            // ============================================
            // panelStats - Карточки статистики
            // ============================================
            panelStats.BackColor = Color.FromArgb(245, 248, 252);
            panelStats.Dock = DockStyle.Top;
            panelStats.Size = new Size(1200, 100);
            panelStats.Controls.Add(cardOrders);
            panelStats.Controls.Add(cardUsers);
            panelStats.Controls.Add(cardProducts);
            panelStats.Controls.Add(cardRevenue);

            // cardOrders
            cardOrders.BackColor = Color.FromArgb(0, 123, 255);
            cardOrders.Location = new Point(20, 10);
            cardOrders.Size = new Size(270, 80);
            cardOrders.Controls.Add(lblOrdersIcon);
            cardOrders.Controls.Add(lblOrdersTitle);
            cardOrders.Controls.Add(lblOrdersCount);

            lblOrdersIcon.AutoSize = false;
            lblOrdersIcon.Font = new Font("Segoe UI", 20F);
            lblOrdersIcon.ForeColor = Color.White;
            lblOrdersIcon.Location = new Point(10, 15);
            lblOrdersIcon.Size = new Size(40, 40);
            lblOrdersIcon.Text = "🛒";

            lblOrdersTitle.AutoSize = false;
            lblOrdersTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrdersTitle.ForeColor = Color.FromArgb(220, 235, 255);
            lblOrdersTitle.Location = new Point(55, 12);
            lblOrdersTitle.Size = new Size(200, 20);
            lblOrdersTitle.Text = "Всего заказов";

            lblOrdersCount.AutoSize = false;
            lblOrdersCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblOrdersCount.ForeColor = Color.White;
            lblOrdersCount.Location = new Point(55, 35);
            lblOrdersCount.Size = new Size(200, 35);
            lblOrdersCount.Text = "0";

            // cardUsers
            cardUsers.BackColor = Color.FromArgb(40, 167, 69);
            cardUsers.Location = new Point(310, 10);
            cardUsers.Size = new Size(270, 80);
            cardUsers.Controls.Add(lblUsersIcon);
            cardUsers.Controls.Add(lblUsersTitle);
            cardUsers.Controls.Add(lblUsersCount);

            lblUsersIcon.AutoSize = false;
            lblUsersIcon.Font = new Font("Segoe UI", 20F);
            lblUsersIcon.ForeColor = Color.White;
            lblUsersIcon.Location = new Point(10, 15);
            lblUsersIcon.Size = new Size(40, 40);
            lblUsersIcon.Text = "👥";

            lblUsersTitle.AutoSize = false;
            lblUsersTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsersTitle.ForeColor = Color.FromArgb(220, 240, 220);
            lblUsersTitle.Location = new Point(55, 12);
            lblUsersTitle.Size = new Size(200, 20);
            lblUsersTitle.Text = "Всего пользователей";

            lblUsersCount.AutoSize = false;
            lblUsersCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblUsersCount.ForeColor = Color.White;
            lblUsersCount.Location = new Point(55, 35);
            lblUsersCount.Size = new Size(200, 35);
            lblUsersCount.Text = "0";

            // cardProducts
            cardProducts.BackColor = Color.FromArgb(255, 193, 7);
            cardProducts.Location = new Point(600, 10);
            cardProducts.Size = new Size(270, 80);
            cardProducts.Controls.Add(lblProductsIcon);
            cardProducts.Controls.Add(lblProductsTitle);
            cardProducts.Controls.Add(lblProductsCount);

            lblProductsIcon.AutoSize = false;
            lblProductsIcon.Font = new Font("Segoe UI", 20F);
            lblProductsIcon.ForeColor = Color.White;
            lblProductsIcon.Location = new Point(10, 15);
            lblProductsIcon.Size = new Size(40, 40);
            lblProductsIcon.Text = "📦";

            lblProductsTitle.AutoSize = false;
            lblProductsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductsTitle.ForeColor = Color.FromArgb(255, 245, 220);
            lblProductsTitle.Location = new Point(55, 12);
            lblProductsTitle.Size = new Size(200, 20);
            lblProductsTitle.Text = "Всего товаров";

            lblProductsCount.AutoSize = false;
            lblProductsCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblProductsCount.ForeColor = Color.White;
            lblProductsCount.Location = new Point(55, 35);
            lblProductsCount.Size = new Size(200, 35);
            lblProductsCount.Text = "0";

            // cardRevenue
            cardRevenue.BackColor = Color.FromArgb(220, 53, 69);
            cardRevenue.Location = new Point(890, 10);
            cardRevenue.Size = new Size(270, 80);
            cardRevenue.Controls.Add(lblRevenueIcon);
            cardRevenue.Controls.Add(lblRevenueTitle);
            cardRevenue.Controls.Add(lblRevenueAmount);

            lblRevenueIcon.AutoSize = false;
            lblRevenueIcon.Font = new Font("Segoe UI", 20F);
            lblRevenueIcon.ForeColor = Color.White;
            lblRevenueIcon.Location = new Point(10, 15);
            lblRevenueIcon.Size = new Size(40, 40);
            lblRevenueIcon.Text = "💰";

            lblRevenueTitle.AutoSize = false;
            lblRevenueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRevenueTitle.ForeColor = Color.FromArgb(255, 220, 225);
            lblRevenueTitle.Location = new Point(55, 12);
            lblRevenueTitle.Size = new Size(200, 20);
            lblRevenueTitle.Text = "Общая выручка";

            lblRevenueAmount.AutoSize = false;
            lblRevenueAmount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRevenueAmount.ForeColor = Color.White;
            lblRevenueAmount.Location = new Point(55, 35);
            lblRevenueAmount.Size = new Size(200, 35);
            lblRevenueAmount.Text = "0 ₽";

            // ============================================
            // panelToolbar - Панель инструментов
            // ============================================
            panelToolbar.BackColor = Color.White;
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Size = new Size(1200, 50);
            panelToolbar.Controls.Add(btnRefresh);
            panelToolbar.Controls.Add(btnExportOrders);
            panelToolbar.Controls.Add(btnExportProducts);
            panelToolbar.Controls.Add(lblPeriod);

            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(15, 10);
            btnRefresh.Size = new Size(120, 30);
            btnRefresh.Text = "🔄  Обновить";
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click;

            btnExportOrders.BackColor = Color.FromArgb(0, 123, 255);
            btnExportOrders.FlatAppearance.BorderSize = 0;
            btnExportOrders.FlatStyle = FlatStyle.Flat;
            btnExportOrders.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportOrders.ForeColor = Color.White;
            btnExportOrders.Location = new Point(145, 10);
            btnExportOrders.Size = new Size(160, 30);
            btnExportOrders.Text = "📥  Экспорт заказов";
            btnExportOrders.Cursor = Cursors.Hand;
            btnExportOrders.Click += btnExportOrders_Click;

            btnExportProducts.BackColor = Color.FromArgb(40, 167, 69);
            btnExportProducts.FlatAppearance.BorderSize = 0;
            btnExportProducts.FlatStyle = FlatStyle.Flat;
            btnExportProducts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportProducts.ForeColor = Color.White;
            btnExportProducts.Location = new Point(315, 10);
            btnExportProducts.Size = new Size(170, 30);
            btnExportProducts.Text = "📥  Экспорт товаров";
            btnExportProducts.Cursor = Cursors.Hand;
            btnExportProducts.Click += btnExportProducts_Click;

            lblPeriod.AutoSize = true;
            lblPeriod.Font = new Font("Segoe UI", 9F);
            lblPeriod.ForeColor = Color.FromArgb(100, 100, 100);
            lblPeriod.Location = new Point(900, 18);
            lblPeriod.Text = "📅  Период: все время";

            // ============================================
            // panelTabs - Вкладки отчётов
            // ============================================
            panelTabs.BackColor = Color.FromArgb(245, 248, 252);
            panelTabs.Dock = DockStyle.Top;
            panelTabs.Size = new Size(1200, 45);
            panelTabs.Controls.Add(btnTabStatus);
            panelTabs.Controls.Add(btnTabTopProducts);
            panelTabs.Controls.Add(btnTabTopClients);
            panelTabs.Controls.Add(btnTabSalesByMonth);

            btnTabStatus.BackColor = Color.FromArgb(45, 100, 180);
            btnTabStatus.FlatAppearance.BorderSize = 0;
            btnTabStatus.FlatStyle = FlatStyle.Flat;
            btnTabStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTabStatus.ForeColor = Color.White;
            btnTabStatus.Location = new Point(15, 8);
            btnTabStatus.Size = new Size(180, 30);
            btnTabStatus.Text = "📊  Статусы заказов";
            btnTabStatus.Cursor = Cursors.Hand;
            btnTabStatus.Click += btnTabStatus_Click;
            btnTabStatus.Tag = "status";

            btnTabTopProducts.BackColor = Color.White;
            btnTabTopProducts.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnTabTopProducts.FlatAppearance.BorderSize = 1;
            btnTabTopProducts.FlatStyle = FlatStyle.Flat;
            btnTabTopProducts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTabTopProducts.ForeColor = Color.FromArgb(80, 80, 80);
            btnTabTopProducts.Location = new Point(205, 8);
            btnTabTopProducts.Size = new Size(180, 30);
            btnTabTopProducts.Text = "🏆  Топ товаров";
            btnTabTopProducts.Cursor = Cursors.Hand;
            btnTabTopProducts.Click += btnTabTopProducts_Click;
            btnTabTopProducts.Tag = "topProducts";

            btnTabTopClients.BackColor = Color.White;
            btnTabTopClients.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnTabTopClients.FlatAppearance.BorderSize = 1;
            btnTabTopClients.FlatStyle = FlatStyle.Flat;
            btnTabTopClients.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTabTopClients.ForeColor = Color.FromArgb(80, 80, 80);
            btnTabTopClients.Location = new Point(395, 8);
            btnTabTopClients.Size = new Size(180, 30);
            btnTabTopClients.Text = "👑  Топ клиентов";
            btnTabTopClients.Cursor = Cursors.Hand;
            btnTabTopClients.Click += btnTabTopClients_Click;
            btnTabTopClients.Tag = "topClients";

            btnTabSalesByMonth.BackColor = Color.White;
            btnTabSalesByMonth.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnTabSalesByMonth.FlatAppearance.BorderSize = 1;
            btnTabSalesByMonth.FlatStyle = FlatStyle.Flat;
            btnTabSalesByMonth.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTabSalesByMonth.ForeColor = Color.FromArgb(80, 80, 80);
            btnTabSalesByMonth.Location = new Point(585, 8);
            btnTabSalesByMonth.Size = new Size(180, 30);
            btnTabSalesByMonth.Text = "📅  Продажи по месяцам";
            btnTabSalesByMonth.Cursor = Cursors.Hand;
            btnTabSalesByMonth.Click += btnTabSalesByMonth_Click;
            btnTabSalesByMonth.Tag = "salesByMonth";

            // ============================================
            // panelContent - Область с таблицами
            // ============================================
            panelContent.BackColor = Color.White;
            panelContent.Dock = DockStyle.Fill;

            // ✅ НАСТРАИВАЕМ ТАБЛИЦЫ БЕЗ Dock.Fill
            SetupDataGridView(dgvOrderStatus);
            SetupDataGridView(dgvTopProducts);
            SetupDataGridView(dgvTopClients);
            SetupDataGridView(dgvSalesByMonth);

            // ✅ ДОБАВЛЯЕМ В КОНТРОЛЫ
            panelContent.Controls.Add(dgvOrderStatus);
            panelContent.Controls.Add(dgvTopProducts);
            panelContent.Controls.Add(dgvTopClients);
            panelContent.Controls.Add(dgvSalesByMonth);

            // ✅ ПОКАЗЫВАЕМ ТОЛЬКО ПЕРВУЮ ТАБЛИЦУ ПО УМОЛЧАНИЮ
            dgvOrderStatus.Visible = true;
            dgvOrderStatus.BringToFront();
            dgvTopProducts.Visible = false;
            dgvTopClients.Visible = false;
            dgvSalesByMonth.Visible = false;

            // ============================================
            // panelFooter - Нижняя панель
            // ============================================
            panelFooter.BackColor = Color.FromArgb(245, 248, 252);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Size = new Size(1200, 35);
            panelFooter.Controls.Add(lblStatus);
            panelFooter.Controls.Add(lblInfo);

            lblStatus.AutoSize = false;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            lblStatus.Location = new Point(15, 8);
            lblStatus.Size = new Size(800, 20);
            lblStatus.Text = "💡  Выберите вкладку для просмотра отчёта";

            lblInfo.AutoSize = false;
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfo.Location = new Point(815, 8);
            lblInfo.Size = new Size(370, 20);
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            lblInfo.Text = "Используйте кнопки экспорта для сохранения данных";

            // ============================================
            // FormReports
            // ============================================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(panelContent);
            Controls.Add(panelFooter);
            Controls.Add(panelTabs);
            Controls.Add(panelToolbar);
            Controls.Add(panelStats);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1000, 600);
            Name = "FormReports";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отчёты и статистика";
            BackColor = Color.White;

            panelHeader.ResumeLayout(false);
            panelStats.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardUsers.ResumeLayout(false);
            cardProducts.ResumeLayout(false);
            cardRevenue.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            panelTabs.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderStatus).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopClients).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSalesByMonth).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblLastUpdate;
        private Panel panelStats;
        private Panel cardOrders;
        private Label lblOrdersIcon;
        private Label lblOrdersTitle;
        private Label lblOrdersCount;
        private Panel cardUsers;
        private Label lblUsersIcon;
        private Label lblUsersTitle;
        private Label lblUsersCount;
        private Panel cardProducts;
        private Label lblProductsIcon;
        private Label lblProductsTitle;
        private Label lblProductsCount;
        private Panel cardRevenue;
        private Label lblRevenueIcon;
        private Label lblRevenueTitle;
        private Label lblRevenueAmount;
        private Panel panelToolbar;
        private Button btnRefresh;
        private Button btnExportOrders;
        private Button btnExportProducts;
        private Label lblPeriod;
        private Panel panelTabs;
        private Button btnTabStatus;
        private Button btnTabTopProducts;
        private Button btnTabTopClients;
        private Button btnTabSalesByMonth;
        private Panel panelContent;
        private DataGridView dgvOrderStatus;
        private DataGridView dgvTopProducts;
        private DataGridView dgvTopClients;
        private DataGridView dgvSalesByMonth;
        private Panel panelFooter;
        private Label lblStatus;
        private Label lblInfo;
    }
}