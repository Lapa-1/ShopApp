using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShopApp.Core.Models;
using ShopApp.Services;
using Npgsql;
using Dapper;

namespace ShopApp.WinForms
{
    public partial class FormReports : Form
    {
        private readonly OrderService _orderService;
        private readonly User _currentUser;
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=shop3;Username=postgres;Password=1;";
        private string _currentTab = "status";


        public FormReports(OrderService orderService, User currentUser = null)
        {
            InitializeComponent();
            _orderService = orderService;
            _currentUser = currentUser;
            this.Load += FormReports_Load;
        }

        private async void FormReports_Load(object sender, EventArgs e)
        {
            if (_currentUser != null && !_currentUser.Roles.Contains("admin") && !_currentUser.Roles.Contains("manager"))
            {
                MessageBox.Show("У вас нет прав для просмотра отчётов!", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            await LoadAllData();
        }

        private async Task LoadAllData()
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                // Загружаем общую статистику
                var totalOrders = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM orders");
                var totalUsers = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM users");
                var totalProducts = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM products");

                var totalRevenueResult = await conn.ExecuteScalarAsync<decimal?>(
                    "SELECT SUM(total_amount) FROM orders WHERE status IN ('оплачен', 'завершён')");
                var totalRevenue = totalRevenueResult ?? 0;

                lblOrdersCount.Text = totalOrders.ToString();
                lblUsersCount.Text = totalUsers.ToString();
                lblProductsCount.Text = totalProducts.ToString();
                lblRevenueAmount.Text = totalRevenue.ToString("C");

                // Загружаем данные для всех вкладок
                await LoadOrderStatus(conn);
                await LoadTopProducts(conn);
                await LoadTopClients(conn);
                await LoadSalesByMonth(conn);

                lblLastUpdate.Text = $"Обновлено: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
                lblStatus.Text = "✅  Данные загружены успешно";

                SwitchTab("status");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌  Ошибка загрузки данных";
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrderStatus(NpgsqlConnection conn)
        {
            var orderStatuses = await conn.QueryAsync(@"
                SELECT status AS Статус, COUNT(*) AS Количество
                FROM orders
                GROUP BY status
                ORDER BY Количество DESC");

            dgvOrderStatus.DataSource = orderStatuses.ToList();
            dgvOrderStatus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task LoadTopProducts(NpgsqlConnection conn)
        {
            var topProducts = await conn.QueryAsync(@"
                SELECT p.name AS Товар, 
                       SUM(oi.quantity) AS Продано_штук,
                       SUM(oi.quantity * oi.unit_price - oi.discount) AS Выручка
                FROM order_items oi
                JOIN products p ON oi.product_id = p.product_id
                GROUP BY p.name
                ORDER BY Продано_штук DESC
                LIMIT 10");

            dgvTopProducts.DataSource = topProducts.ToList();
            dgvTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task LoadTopClients(NpgsqlConnection conn)
        {
            var topClients = await conn.QueryAsync(@"
                SELECT u.fio AS Клиент,
                       COUNT(o.order_id) AS Заказов,
                       SUM(o.total_amount) AS Общая_сумма
                FROM users u
                JOIN orders o ON u.user_id = o.user_id
                GROUP BY u.fio
                ORDER BY Общая_сумма DESC
                LIMIT 5");

            dgvTopClients.DataSource = topClients.ToList();
            dgvTopClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task LoadSalesByMonth(NpgsqlConnection conn)
        {
            var salesByMonth = await conn.QueryAsync(@"
                SELECT 
                    TO_CHAR(order_date, 'YYYY-MM') AS Месяц,
                    COUNT(*) AS Заказов,
                    SUM(total_amount) AS Выручка
                FROM orders
                GROUP BY TO_CHAR(order_date, 'YYYY-MM')
                ORDER BY Месяц DESC
                LIMIT 12");

            dgvSalesByMonth.DataSource = salesByMonth.ToList();
            dgvSalesByMonth.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.Dock = DockStyle.None;
            dgv.Location = new Point(15, 15);
            dgv.Size = new Size(1150, 400);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 35;
            dgv.Font = new Font("Segoe UI", 10F);

            // Стиль заголовков
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 100, 180);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Стиль строк
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Padding = new Padding(5);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Чередование строк
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void SwitchTab(string tabName)
        {
            _currentTab = tabName;

            // Скрываем все таблицы
            dgvOrderStatus.Visible = false;
            dgvTopProducts.Visible = false;
            dgvTopClients.Visible = false;
            dgvSalesByMonth.Visible = false;

            // Сбрасываем стиль всех кнопок
            ResetTabButtons();

            // Показываем нужную таблицу
            switch (tabName)
            {
                case "status":
                    dgvOrderStatus.Visible = true;
                    dgvOrderStatus.BringToFront();
                    btnTabStatus.BackColor = Color.FromArgb(45, 100, 180);
                    btnTabStatus.ForeColor = Color.White;
                    lblStatus.Text = "📊  Статусы заказов";
                    break;
                case "topProducts":
                    dgvTopProducts.Visible = true;
                    dgvTopProducts.BringToFront();
                    btnTabTopProducts.BackColor = Color.FromArgb(45, 100, 180);
                    btnTabTopProducts.ForeColor = Color.White;
                    lblStatus.Text = "🏆  Топ-10 товаров по продажам";
                    break;
                case "topClients":
                    dgvTopClients.Visible = true;
                    dgvTopClients.BringToFront();
                    btnTabTopClients.BackColor = Color.FromArgb(45, 100, 180);
                    btnTabTopClients.ForeColor = Color.White;
                    lblStatus.Text = "👑  Топ-5 клиентов по сумме покупок";
                    break;
                case "salesByMonth":
                    dgvSalesByMonth.Visible = true;
                    dgvSalesByMonth.BringToFront();
                    btnTabSalesByMonth.BackColor = Color.FromArgb(45, 100, 180);
                    btnTabSalesByMonth.ForeColor = Color.White;
                    lblStatus.Text = "📅  Продажи по месяцам (последние 12 месяцев)";
                    break;
            }
        }

        private void ResetTabButtons()
        {
            btnTabStatus.BackColor = Color.White;
            btnTabStatus.ForeColor = Color.FromArgb(80, 80, 80);
            btnTabTopProducts.BackColor = Color.White;
            btnTabTopProducts.ForeColor = Color.FromArgb(80, 80, 80);
            btnTabTopClients.BackColor = Color.White;
            btnTabTopClients.ForeColor = Color.FromArgb(80, 80, 80);
            btnTabSalesByMonth.BackColor = Color.White;
            btnTabSalesByMonth.ForeColor = Color.FromArgb(80, 80, 80);
        }

        private void btnTabStatus_Click(object sender, EventArgs e) => SwitchTab("status");
        private void btnTabTopProducts_Click(object sender, EventArgs e) => SwitchTab("topProducts");
        private void btnTabTopClients_Click(object sender, EventArgs e) => SwitchTab("topClients");
        private void btnTabSalesByMonth_Click(object sender, EventArgs e) => SwitchTab("salesByMonth");

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "🔄  Обновление данных...";
            await LoadAllData();
        }

        private async void btnExportOrders_Click(object sender, EventArgs e)
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                var orders = await conn.QueryAsync(@"
                    SELECT o.order_id AS ID, u.fio AS Клиент, o.order_date AS Дата, 
                           o.total_amount AS Сумма, o.status AS Статус, o.shipping_method AS Доставка
                    FROM orders o
                    JOIN users u ON o.user_id = u.user_id
                    ORDER BY o.order_date DESC");

                var csv = "ID;Клиент;Дата;Сумма;Статус;Доставка\n";
                foreach (var order in orders)
                {
                    csv += $"{order.id};{order.клиент};{order.дата:yyyy-MM-dd};{order.сумма};{order.статус};{order.доставка}\n";
                }

                var saveDialog = new SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv",
                    FileName = $"orders_report_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, csv, System.Text.Encoding.UTF8);
                    MessageBox.Show($"Отчёт экспортирован в {saveDialog.FileName}", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = $"✅  Отчёт заказов экспортирован";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnExportProducts_Click(object sender, EventArgs e)
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                var products = await conn.QueryAsync(@"
                    SELECT p.name AS Товар, p.price AS Цена, pc.category_name AS Категория, 
                           s.name AS Поставщик, st.quantity AS Остаток
                    FROM products p
                    JOIN product_categories pc ON p.category_id = pc.category_id
                    LEFT JOIN suppliers s ON p.supplier_id = s.supplier_id
                    LEFT JOIN stock st ON p.product_id = st.product_id
                    ORDER BY p.name");

                var csv = "Товар;Цена;Категория;Поставщик;Остаток\n";
                foreach (var product in products)
                {
                    csv += $"{product.товар};{product.цена};{product.категория};{product.поставщик ?? "—"};{product.остаток}\n";
                }

                var saveDialog = new SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv",
                    FileName = $"products_report_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, csv, System.Text.Encoding.UTF8);
                    MessageBox.Show($"Отчёт экспортирован в {saveDialog.FileName}", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = $"✅  Отчёт товаров экспортирован";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}