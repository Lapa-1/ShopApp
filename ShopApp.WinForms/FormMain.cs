using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShopApp.Core.Models;
using ShopApp.Services;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Dapper;

namespace ShopApp.WinForms
{
    public partial class FormMain : Form
    {
        private readonly User _currentUser;
        private readonly UserService _userService;
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=shop3;Username=postgres;Password=1;";
        private System.Windows.Forms.Timer _timer;

        public FormMain(User currentUser, UserService userService)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _userService = userService;

            lblUserInfo.Text = $"Пользователь: {currentUser.Fio} | Роль: {string.Join(", ", currentUser.Roles)}";
            // Делаем все Label внутри карточек "прозрачными" для кликов
            SetLabelsTransparentForClick(cardOrders);
            SetLabelsTransparentForClick(cardProducts);
            SetLabelsTransparentForClick(cardUsers);
            SetLabelsTransparentForClick(cardRevenue);
            cardOrders.MouseEnter += CardOrders_MouseEnter;
            cardOrders.MouseLeave += CardOrders_MouseLeave;
            cardProducts.MouseEnter += CardProducts_MouseEnter;
            cardProducts.MouseLeave += CardProducts_MouseLeave;
            cardUsers.MouseEnter += CardUsers_MouseEnter;
            cardUsers.MouseLeave += CardUsers_MouseLeave;
            cardRevenue.MouseEnter += CardRevenue_MouseEnter;
            cardRevenue.MouseLeave += CardRevenue_MouseLeave;

            // Обработчики кликов по карточкам
            cardOrders.Click += cardOrders_Click;
            cardProducts.Click += cardProducts_Click;
            cardUsers.Click += cardUsers_Click;
            cardRevenue.Click += cardRevenue_Click;

            // Обработчики меню
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            manageUsersToolStripMenuItem.Click += manageUsersToolStripMenuItem_Click;
            manageRolesToolStripMenuItem.Click += manageRolesToolStripMenuItem_Click;
            списокToolStripMenuItem.Click += списокToolStripMenuItem_Click;
            добавитьToolStripMenuItem.Click += добавитьToolStripMenuItem_Click;
            allOrdersToolStripMenuItem.Click += allOrdersToolStripMenuItem_Click;
            myOrdersToolStripMenuItem.Click += myOrdersToolStripMenuItem_Click;
            статистикаToolStripMenuItem.Click += статистикаToolStripMenuItem_Click;
            logsToolStripMenuItem.Click += logsToolStripMenuItem_Click;

            // Таймер
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000;
            _timer.Tick += Timer_Tick;
            _timer.Start();
            SetupMenuByRole();
            this.Load += FormMain_Load;

        }
        private void SetupMenuByRole()
        {
            bool isAdmin = _currentUser.Roles.Contains("admin");
            bool isManager = _currentUser.Roles.Contains("manager");
            bool isClient = _currentUser.Roles.Contains("client");

            // Администрирование - только админ
            adminToolStripMenuItem.Visible = isAdmin;

            // Товары - админ и менеджер
            productsToolStripMenuItem.Visible = isAdmin || isManager;

            // Заказы - все, но свои для клиентов
            ordersToolStripMenuItem.Visible = true;
            myOrdersToolStripMenuItem.Visible = true;
            allOrdersToolStripMenuItem.Visible = isAdmin || isManager;

            // Отчёты - админ и менеджер
            reportsToolStripMenuItem.Visible = isAdmin || isManager;

            // Журнал действий - только админ
            logsToolStripMenuItem.Visible = isAdmin;
        }

        private async void FormMain_Load(object sender, EventArgs e)
        {
            await LoadDashboardData();
        }
        // Метод для отключения кликов на дочерних Label
        private void SetLabelsTransparentForClick(Panel card)
        {
            foreach (Control ctrl in card.Controls)
            {
                if (ctrl is Label label)
                {
                    label.Enabled = false;
                }
            }
        }
        private void CardOrders_MouseEnter(object sender, EventArgs e)
        {
            cardOrders.BackColor = Color.FromArgb(30, 140, 55);
        }

        private void CardOrders_MouseLeave(object sender, EventArgs e)
        {
            cardOrders.BackColor = Color.FromArgb(40, 167, 69);
        }

        private void CardProducts_MouseEnter(object sender, EventArgs e)
        {
            cardProducts.BackColor = Color.FromArgb(0, 105, 220);
        }

        private void CardProducts_MouseLeave(object sender, EventArgs e)
        {
            cardProducts.BackColor = Color.FromArgb(0, 123, 255);
        }

        private void CardUsers_MouseEnter(object sender, EventArgs e)
        {
            cardUsers.BackColor = Color.FromArgb(230, 170, 0);
        }

        private void CardUsers_MouseLeave(object sender, EventArgs e)
        {
            cardUsers.BackColor = Color.FromArgb(255, 193, 7);
        }

        private void CardRevenue_MouseEnter(object sender, EventArgs e)
        {
            cardRevenue.BackColor = Color.FromArgb(200, 35, 51);
        }

        private void CardRevenue_MouseLeave(object sender, EventArgs e)
        {
            cardRevenue.BackColor = Color.FromArgb(220, 53, 69);
        }


        private async Task LoadDashboardData()
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                // Загружаем количество заказов
                var ordersCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM orders");
                lblOrdersCount.Text = ordersCount.ToString();

                // Загружаем количество товаров
                var productsCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM products");
                lblProductsCount.Text = productsCount.ToString();

                // Загружаем количество пользователей
                var usersCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM users");
                lblUsersCount.Text = usersCount.ToString();

                // Загружаем общую выручку
                var revenue = await conn.ExecuteScalarAsync<decimal?>(
                    "SELECT SUM(total_amount) FROM orders WHERE status IN ('оплачен', 'завершён')");
                lblRevenueAmount.Text = (revenue ?? 0).ToString("C");

                lblStatus.Text = "✅  Данные загружены";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌  Ошибка загрузки данных";
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        // Обработчики кликов по карточкам

        private void cardOrders_Click(object sender, EventArgs e)
        {
            allOrdersToolStripMenuItem_Click(sender, e);
        }

        private void cardProducts_Click(object sender, EventArgs e)
        {
            списокToolStripMenuItem_Click(sender, e);
        }

        private void cardUsers_Click(object sender, EventArgs e)
        {
            manageUsersToolStripMenuItem_Click(sender, e);
        }

        private void cardRevenue_Click(object sender, EventArgs e)
        {
            статистикаToolStripMenuItem_Click(sender, e);
        }

        // Обработчики меню

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение выхода",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void manageUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
            var form = new FormUsers(userService, _currentUser); 
            form.ShowDialog();
            LoadDashboardData();
        }

        private void manageRolesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
            var form = new FormRoles(userService, _currentUser); 
            form.ShowDialog();
        }

        private void списокToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var productService = Program.ServiceProvider!.GetRequiredService<ProductService>();
            var form = new FormProducts(productService, _currentUser); 
            form.ShowDialog();
            LoadDashboardData();
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var productService = Program.ServiceProvider!.GetRequiredService<ProductService>();
            var form = new FormProductEdit(productService);
            form.ShowDialog();
            LoadDashboardData();
        }
        private void btnCreateOrder_Click_1(object sender, EventArgs e)
        {
            var orderService = Program.ServiceProvider!.GetRequiredService<OrderService>();
            var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
            var form = new FormOrderCreate(orderService, userService, _currentUser.UserId, _currentUser);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadDashboardData();
            }
        }
        private void allOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var orderService = Program.ServiceProvider!.GetRequiredService<OrderService>();
            var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
            var form = new FormOrders(orderService, userService, _currentUser); 
            form.ShowDialog();
            LoadDashboardData();
        }

        private void myOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var orderService = Program.ServiceProvider!.GetRequiredService<OrderService>();
            var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
            var form = new FormOrders(orderService, userService, _currentUser);
            form.ShowDialog();
            LoadDashboardData();
        }

        private void статистикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var orderService = Program.ServiceProvider!.GetRequiredService<OrderService>();
            var form = new FormReports(orderService, _currentUser); 
            form.ShowDialog();
        }

        private void logsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormLogs(_currentUser); 
            form.ShowDialog();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _timer?.Stop();
            _timer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}