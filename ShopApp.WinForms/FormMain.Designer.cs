namespace ShopApp.WinForms
{
    partial class FormMain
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
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            adminToolStripMenuItem = new ToolStripMenuItem();
            manageUsersToolStripMenuItem = new ToolStripMenuItem();
            manageRolesToolStripMenuItem = new ToolStripMenuItem();
            productsToolStripMenuItem = new ToolStripMenuItem();
            списокToolStripMenuItem = new ToolStripMenuItem();
            добавитьToolStripMenuItem = new ToolStripMenuItem();
            ordersToolStripMenuItem = new ToolStripMenuItem();
            allOrdersToolStripMenuItem = new ToolStripMenuItem();
            myOrdersToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            статистикаToolStripMenuItem = new ToolStripMenuItem();
            logsToolStripMenuItem = new ToolStripMenuItem();
            panelHeader = new Panel();
            lblWelcome = new Label();
            lblUserInfo = new Label();
            panelContent = new Panel();
            cardRevenue = new Panel();
            lblRevenueIcon = new Label();
            lblRevenueAmount = new Label();
            lblRevenueTitle = new Label();
            cardUsers = new Panel();
            label1 = new Label();
            lblUsersCount = new Label();
            lblUsersTitle = new Label();
            lblUsersIcon = new Label();
            cardOrders = new Panel();
            lblOrdersCount = new Label();
            lblOrdersTitle = new Label();
            lblOrdersIcon = new Label();
            cardProducts = new Panel();
            lblProductsIcon = new Label();
            lblProductsCount = new Label();
            lblProductsTitle = new Label();
            lblDashboardTitle = new Label();
            panelFooter = new Panel();
            lblStatus = new Label();
            lblDateTime = new Label();
            menuStrip.SuspendLayout();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardUsers.SuspendLayout();
            cardOrders.SuspendLayout();
            cardProducts.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = Color.FromArgb(45, 100, 180);
            menuStrip.Font = new Font("Segoe UI", 10F);
            menuStrip.ForeColor = Color.White;
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, adminToolStripMenuItem, productsToolStripMenuItem, ordersToolStripMenuItem, reportsToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(10, 5, 10, 5);
            menuStrip.Size = new Size(1000, 33);
            menuStrip.TabIndex = 3;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.ForeColor = Color.Black;
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(80, 23);
            fileToolStripMenuItem.Text = "📁  Файл";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.BackColor = Color.White;
            exitToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(145, 24);
            exitToolStripMenuItem.Text = "🚪  Выход";
            // 
            // adminToolStripMenuItem
            // 
            adminToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageUsersToolStripMenuItem, manageRolesToolStripMenuItem });
            adminToolStripMenuItem.ForeColor = Color.Black;
            adminToolStripMenuItem.Name = "adminToolStripMenuItem";
            adminToolStripMenuItem.Size = new Size(170, 23);
            adminToolStripMenuItem.Text = "️  Администрирование";
            // 
            // manageUsersToolStripMenuItem
            // 
            manageUsersToolStripMenuItem.BackColor = Color.White;
            manageUsersToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            manageUsersToolStripMenuItem.Name = "manageUsersToolStripMenuItem";
            manageUsersToolStripMenuItem.Size = new Size(193, 24);
            manageUsersToolStripMenuItem.Text = "👥  Пользователи";
            // 
            // manageRolesToolStripMenuItem
            // 
            manageRolesToolStripMenuItem.BackColor = Color.White;
            manageRolesToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            manageRolesToolStripMenuItem.Name = "manageRolesToolStripMenuItem";
            manageRolesToolStripMenuItem.Size = new Size(193, 24);
            manageRolesToolStripMenuItem.Text = "🔑  Роли";
            // 
            // productsToolStripMenuItem
            // 
            productsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { списокToolStripMenuItem, добавитьToolStripMenuItem });
            productsToolStripMenuItem.ForeColor = Color.Black;
            productsToolStripMenuItem.Name = "productsToolStripMenuItem";
            productsToolStripMenuItem.Size = new Size(95, 23);
            productsToolStripMenuItem.Text = "📦  Товары";
            // 
            // списокToolStripMenuItem
            // 
            списокToolStripMenuItem.BackColor = Color.White;
            списокToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            списокToolStripMenuItem.Name = "списокToolStripMenuItem";
            списокToolStripMenuItem.Size = new Size(206, 24);
            списокToolStripMenuItem.Text = "📋  Список товаров";
            // 
            // добавитьToolStripMenuItem
            // 
            добавитьToolStripMenuItem.BackColor = Color.White;
            добавитьToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            добавитьToolStripMenuItem.Size = new Size(206, 24);
            добавитьToolStripMenuItem.Text = "  Добавить товар";
            // 
            // ordersToolStripMenuItem
            // 
            ordersToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { allOrdersToolStripMenuItem, myOrdersToolStripMenuItem });
            ordersToolStripMenuItem.ForeColor = Color.Black;
            ordersToolStripMenuItem.Name = "ordersToolStripMenuItem";
            ordersToolStripMenuItem.Size = new Size(93, 23);
            ordersToolStripMenuItem.Text = "\U0001f6d2  Заказы";
            // 
            // allOrdersToolStripMenuItem
            // 
            allOrdersToolStripMenuItem.BackColor = Color.White;
            allOrdersToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            allOrdersToolStripMenuItem.Name = "allOrdersToolStripMenuItem";
            allOrdersToolStripMenuItem.Size = new Size(181, 24);
            allOrdersToolStripMenuItem.Text = "📊  Все заказы";
            // 
            // myOrdersToolStripMenuItem
            // 
            myOrdersToolStripMenuItem.BackColor = Color.White;
            myOrdersToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            myOrdersToolStripMenuItem.Name = "myOrdersToolStripMenuItem";
            myOrdersToolStripMenuItem.Size = new Size(181, 24);
            myOrdersToolStripMenuItem.Text = "👤  Мои заказы";
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { статистикаToolStripMenuItem, logsToolStripMenuItem });
            reportsToolStripMenuItem.ForeColor = Color.Black;
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(96, 23);
            reportsToolStripMenuItem.Text = "📈  Отчёты";
            // 
            // статистикаToolStripMenuItem
            // 
            статистикаToolStripMenuItem.BackColor = Color.White;
            статистикаToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            статистикаToolStripMenuItem.Name = "статистикаToolStripMenuItem";
            статистикаToolStripMenuItem.Size = new Size(197, 24);
            статистикаToolStripMenuItem.Text = "📊  Статистика";
            // 
            // logsToolStripMenuItem
            // 
            logsToolStripMenuItem.BackColor = Color.White;
            logsToolStripMenuItem.ForeColor = Color.FromArgb(50, 50, 50);
            logsToolStripMenuItem.Name = "logsToolStripMenuItem";
            logsToolStripMenuItem.Size = new Size(197, 24);
            logsToolStripMenuItem.Text = "  Журнал действий";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(245, 248, 252);
            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Controls.Add(lblUserInfo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 33);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(20, 10, 20, 10);
            panelHeader.Size = new Size(1000, 80);
            panelHeader.TabIndex = 2;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(45, 100, 180);
            lblWelcome.Location = new Point(80, 10);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(600, 30);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Добро пожаловать в ShopApp!";
            // 
            // lblUserInfo
            // 
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblUserInfo.Location = new Point(80, 40);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(600, 25);
            lblUserInfo.TabIndex = 2;
            lblUserInfo.Text = "Пользователь: — | Роль: —";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.Controls.Add(cardRevenue);
            panelContent.Controls.Add(cardUsers);
            panelContent.Controls.Add(cardOrders);
            panelContent.Controls.Add(cardProducts);
            panelContent.Controls.Add(lblDashboardTitle);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 113);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(20);
            panelContent.Size = new Size(1000, 502);
            panelContent.TabIndex = 0;
            // 
            // cardRevenue
            // 
            cardRevenue.BackColor = Color.FromArgb(220, 53, 69);
            cardRevenue.Controls.Add(lblRevenueIcon);
            cardRevenue.Controls.Add(lblRevenueAmount);
            cardRevenue.Controls.Add(lblRevenueTitle);
            cardRevenue.Cursor = Cursors.Hand;
            cardRevenue.Location = new Point(740, 70);
            cardRevenue.Name = "cardRevenue";
            cardRevenue.Size = new Size(220, 120);
            cardRevenue.TabIndex = 4;
            // 
            // lblRevenueIcon
            // 
            lblRevenueIcon.Font = new Font("Segoe UI", 24F);
            lblRevenueIcon.ForeColor = Color.White;
            lblRevenueIcon.Location = new Point(15, 15);
            lblRevenueIcon.Name = "lblRevenueIcon";
            lblRevenueIcon.Size = new Size(50, 50);
            lblRevenueIcon.TabIndex = 0;
            lblRevenueIcon.Text = "💰";
            // 
            // lblRevenueAmount
            // 
            lblRevenueAmount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRevenueAmount.ForeColor = Color.White;
            lblRevenueAmount.Location = new Point(70, 45);
            lblRevenueAmount.Name = "lblRevenueAmount";
            lblRevenueAmount.Size = new Size(140, 40);
            lblRevenueAmount.TabIndex = 2;
            lblRevenueAmount.Text = "0 ₽";
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRevenueTitle.ForeColor = Color.White;
            lblRevenueTitle.Location = new Point(70, 15);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(140, 25);
            lblRevenueTitle.TabIndex = 1;
            lblRevenueTitle.Text = "Выручка";
            // 
            // cardUsers
            // 
            cardUsers.BackColor = Color.FromArgb(255, 193, 7);
            cardUsers.Controls.Add(label1);
            cardUsers.Controls.Add(lblUsersCount);
            cardUsers.Controls.Add(lblUsersTitle);
            cardUsers.Controls.Add(lblUsersIcon);
            cardUsers.Cursor = Cursors.Hand;
            cardUsers.Location = new Point(500, 70);
            cardUsers.Name = "cardUsers";
            cardUsers.Size = new Size(220, 120);
            cardUsers.TabIndex = 3;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 24F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(14, 15);
            label1.Name = "label1";
            label1.Size = new Size(50, 50);
            label1.TabIndex = 3;
            label1.Text = "👤";
            // 
            // lblUsersCount
            // 
            lblUsersCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblUsersCount.ForeColor = Color.White;
            lblUsersCount.Location = new Point(70, 45);
            lblUsersCount.Name = "lblUsersCount";
            lblUsersCount.Size = new Size(140, 40);
            lblUsersCount.TabIndex = 2;
            lblUsersCount.Text = "0";
            // 
            // lblUsersTitle
            // 
            lblUsersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsersTitle.ForeColor = Color.White;
            lblUsersTitle.Location = new Point(70, 15);
            lblUsersTitle.Name = "lblUsersTitle";
            lblUsersTitle.Size = new Size(140, 25);
            lblUsersTitle.TabIndex = 1;
            lblUsersTitle.Text = "Пользователи";
            // 
            // lblUsersIcon
            // 
            lblUsersIcon.Font = new Font("Segoe UI", 24F);
            lblUsersIcon.ForeColor = Color.White;
            lblUsersIcon.Location = new Point(15, 15);
            lblUsersIcon.Name = "lblUsersIcon";
            lblUsersIcon.Size = new Size(50, 50);
            lblUsersIcon.TabIndex = 0;
            // 
            // cardOrders
            // 
            cardOrders.BackColor = Color.FromArgb(40, 167, 69);
            cardOrders.Controls.Add(lblOrdersCount);
            cardOrders.Controls.Add(lblOrdersTitle);
            cardOrders.Controls.Add(lblOrdersIcon);
            cardOrders.Cursor = Cursors.Hand;
            cardOrders.Location = new Point(20, 70);
            cardOrders.Name = "cardOrders";
            cardOrders.Size = new Size(220, 120);
            cardOrders.TabIndex = 1;
            // 
            // lblOrdersCount
            // 
            lblOrdersCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblOrdersCount.ForeColor = Color.White;
            lblOrdersCount.Location = new Point(70, 45);
            lblOrdersCount.Name = "lblOrdersCount";
            lblOrdersCount.Size = new Size(140, 40);
            lblOrdersCount.TabIndex = 2;
            lblOrdersCount.Text = "0";
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrdersTitle.ForeColor = Color.White;
            lblOrdersTitle.Location = new Point(70, 15);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(140, 25);
            lblOrdersTitle.TabIndex = 1;
            lblOrdersTitle.Text = "Заказы";
            // 
            // lblOrdersIcon
            // 
            lblOrdersIcon.Font = new Font("Segoe UI", 24F);
            lblOrdersIcon.ForeColor = Color.White;
            lblOrdersIcon.Location = new Point(15, 15);
            lblOrdersIcon.Name = "lblOrdersIcon";
            lblOrdersIcon.Size = new Size(50, 50);
            lblOrdersIcon.TabIndex = 0;
            lblOrdersIcon.Text = "\U0001f6d2";
            // 
            // cardProducts
            // 
            cardProducts.BackColor = Color.FromArgb(0, 123, 255);
            cardProducts.Controls.Add(lblProductsIcon);
            cardProducts.Controls.Add(lblProductsCount);
            cardProducts.Controls.Add(lblProductsTitle);
            cardProducts.Cursor = Cursors.Hand;
            cardProducts.Location = new Point(260, 70);
            cardProducts.Name = "cardProducts";
            cardProducts.Size = new Size(220, 120);
            cardProducts.TabIndex = 2;
            // 
            // lblProductsIcon
            // 
            lblProductsIcon.Font = new Font("Segoe UI", 24F);
            lblProductsIcon.ForeColor = Color.White;
            lblProductsIcon.Location = new Point(15, 15);
            lblProductsIcon.Name = "lblProductsIcon";
            lblProductsIcon.Size = new Size(50, 50);
            lblProductsIcon.TabIndex = 0;
            lblProductsIcon.Text = "📦";
            // 
            // lblProductsCount
            // 
            lblProductsCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblProductsCount.ForeColor = Color.White;
            lblProductsCount.Location = new Point(70, 45);
            lblProductsCount.Name = "lblProductsCount";
            lblProductsCount.Size = new Size(140, 40);
            lblProductsCount.TabIndex = 2;
            lblProductsCount.Text = "0";
            // 
            // lblProductsTitle
            // 
            lblProductsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProductsTitle.ForeColor = Color.White;
            lblProductsTitle.Location = new Point(70, 15);
            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Size = new Size(140, 25);
            lblProductsTitle.TabIndex = 1;
            lblProductsTitle.Text = "Товары";
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDashboardTitle.ForeColor = Color.FromArgb(80, 80, 80);
            lblDashboardTitle.Location = new Point(20, 20);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(960, 30);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "  Панель управления";
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(45, 100, 180);
            panelFooter.Controls.Add(lblStatus);
            panelFooter.Controls.Add(lblDateTime);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 615);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1000, 35);
            panelFooter.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(15, 8);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(500, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "✅  Готов к работе";
            // 
            // lblDateTime
            // 
            lblDateTime.Font = new Font("Segoe UI", 9F);
            lblDateTime.ForeColor = Color.FromArgb(220, 230, 255);
            lblDateTime.Location = new Point(700, 8);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(285, 20);
            lblDateTime.TabIndex = 1;
            lblDateTime.Text = "24.06.2026 02:20:31";
            lblDateTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 650);
            Controls.Add(panelContent);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(800, 600);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ShopApp - Главная";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            cardRevenue.ResumeLayout(false);
            cardUsers.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardProducts.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem adminToolStripMenuItem;
        private ToolStripMenuItem manageUsersToolStripMenuItem;
        private ToolStripMenuItem manageRolesToolStripMenuItem;
        private ToolStripMenuItem productsToolStripMenuItem;
        private ToolStripMenuItem списокToolStripMenuItem;
        private ToolStripMenuItem добавитьToolStripMenuItem;
        private ToolStripMenuItem ordersToolStripMenuItem;
        private ToolStripMenuItem allOrdersToolStripMenuItem;
        private ToolStripMenuItem myOrdersToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem статистикаToolStripMenuItem;
        private ToolStripMenuItem logsToolStripMenuItem;

        private Panel panelHeader;
        private Label lblWelcome;
        private Label lblUserInfo;

        private Panel panelContent;
        private Label lblDashboardTitle;

        private Panel cardOrders;
        private Label lblOrdersIcon;
        private Label lblOrdersTitle;
        private Label lblOrdersCount;

        private Panel cardProducts;
        private Label lblProductsIcon;
        private Label lblProductsTitle;
        private Label lblProductsCount;

        private Panel cardUsers;
        private Label lblUsersIcon;
        private Label lblUsersTitle;
        private Label lblUsersCount;

        private Panel cardRevenue;
        private Label lblRevenueIcon;
        private Label lblRevenueTitle;
        private Label lblRevenueAmount;

        private Panel panelFooter;
        private Label lblStatus;
        private Label lblDateTime;
        private Label label1;
    }
}