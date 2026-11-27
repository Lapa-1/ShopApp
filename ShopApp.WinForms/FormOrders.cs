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
using Microsoft.Extensions.DependencyInjection;

namespace ShopApp.WinForms
{
    public partial class FormOrders : Form
    {
        private readonly OrderService _orderService;
        private readonly UserService _userService;
        private readonly User _currentUser;
        private List<Order> _allOrders = new();
        private List<Order> _filteredOrders = new();

        public FormOrders(OrderService orderService, UserService userService, User currentUser)
        {
            InitializeComponent();
            _orderService = orderService;
            _userService = userService;
            _currentUser = currentUser;
            this.Load += FormOrders_Load;
        }

        private async void FormOrders_Load(object sender, EventArgs e)
        {
            bool isAdmin = _currentUser.Roles.Contains("admin");
            bool isManager = _currentUser.Roles.Contains("manager");
            bool isClient = _currentUser.Roles.Contains("client");

            if (isClient)
            {
                btnCreateOrder.Visible = false; 
                btnChangeStatus.Visible = false;
                btnDeleteOrder.Visible = false;
            }

            await LoadOrders();
            await LoadFilters();
        }

        private async Task LoadOrders()
        {
            try
            {
                bool isAdmin = _currentUser.Roles.Contains("admin");
                bool isManager = _currentUser.Roles.Contains("manager");
                bool isClient = _currentUser.Roles.Contains("client");

                // ✅ КЛИЕНТЫ ВИДЯТ ТОЛЬКО СВОИ ЗАКАЗЫ
                if (isClient)
                {
                    _allOrders = (await _orderService.GetOrdersByUserAsync(_currentUser.UserId)).ToList();
                }
                else
                {
                    _allOrders = (await _orderService.GetAllOrdersAsync()).ToList();
                }

                ApplyFilters();
                lblStatus.Text = $"✅  Загружено заказов: {_allOrders.Count}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌  Ошибка загрузки данных";
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadFilters()
        {
            try
            {
                // Загружаем фильтры
                var statuses = new List<string> { "Все статусы", "новый", "оплачен", "отгружен", "завершён", "отменён" };
                cmbStatusFilter.Items.Clear();
                cmbStatusFilter.Items.AddRange(statuses.ToArray());
                cmbStatusFilter.SelectedIndex = 0;

                var users = (await _userService.GetAllUsersAsync()).ToList();
                cmbUserFilter.Items.Clear();
                cmbUserFilter.Items.Add("Все клиенты");
                foreach (var user in users)
                {
                    cmbUserFilter.Items.Add(user.Fio);
                }
                cmbUserFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            var filtered = _allOrders.AsEnumerable();

            // Фильтр по статусу
            if (cmbStatusFilter.SelectedIndex > 0)
            {
                var selectedStatus = cmbStatusFilter.SelectedItem.ToString();
                filtered = filtered.Where(o => o.Status == selectedStatus);
            }

            // Фильтр по клиенту
            if (cmbUserFilter.SelectedIndex > 0)
            {
                var selectedUser = cmbUserFilter.SelectedItem.ToString();
                filtered = filtered.Where(o => o.UserName == selectedUser);
            }

            // Фильтр по поиску
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var searchText = txtSearch.Text.ToLower();
                filtered = filtered.Where(o =>
                    o.OrderId.ToString().Contains(searchText) ||
                    (o.UserName?.ToLower().Contains(searchText) == true));
            }

            _filteredOrders = filtered.ToList();

            dgvOrders.DataSource = _filteredOrders.Select(o => new
            {
                o.OrderId,
                Клиент = o.UserName ?? "—",
                Дата = o.OrderDate.ToString("dd.MM.yyyy"),
                Сумма = o.TotalAmount.ToString("C"),
                Статус = GetStatusWithIcon(o.Status),
                Доставка = o.ShippingMethod ?? "—",
                Оплата = o.PaymentMethod ?? "—"
            }).ToList();

            // Скрываем OrderId
            if (dgvOrders.Columns["OrderId"] != null)
                dgvOrders.Columns["OrderId"].Visible = false;

            // Настраиваем ширину колонок
            if (dgvOrders.Columns["Клиент"] != null)
                dgvOrders.Columns["Клиент"].Width = 200;
            if (dgvOrders.Columns["Статус"] != null)
                dgvOrders.Columns["Статус"].Width = 150;

            lblOrderCount.Text = $"Всего заказов: {_filteredOrders.Count}";

            // Считаем общую сумму
            var totalAmount = _filteredOrders.Sum(o => o.TotalAmount);
            lblTotalAmount.Text = $"Общая сумма: {totalAmount:C}";
        }

        private string GetStatusWithIcon(string status)
        {
            return status.ToLower() switch
            {
                "новый" => "📋  Новый",
                "оплачен" => "💳  Оплачен",
                "отгружен" => "  Отгружен",
                "завершён" => "✅  Завершён",
                "отменён" => "❌  Отменён",
                _ => status
            };
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbUserFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            var orderService = Program.ServiceProvider!.GetRequiredService<OrderService>();
            var userService = Program.ServiceProvider!.GetRequiredService<UserService>();

            var form = new FormOrderCreate(orderService, userService, _currentUser.UserId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
            }
        }

        private async void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (_currentUser.Roles.Contains("client"))
            {
                MessageBox.Show("У вас нет прав для изменения статуса заказа!", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для изменения статуса.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var orderId = (int)dgvOrders.CurrentRow.Cells["OrderId"].Value;
            var order = await _orderService.GetOrderByIdAsync(orderId);

            if (order == null)
            {
                MessageBox.Show("Заказ не найден.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var form = new FormStatusSelect(order.Status);
            if (form.ShowDialog() == DialogResult.OK)
            {
                var oldStatus = order.Status;
                order.Status = form.SelectedStatus;
                await _orderService.UpdateOrderAsync(order);

                // Логирование
                await _userService.AddLogAsync(
                    _currentUser.UserId,
                    "Изменение статуса заказа",
                    $"Заказ №{order.OrderId}: статус изменён с '{oldStatus}' на '{order.Status}'. Клиент: {order.UserName}"
                );

                await LoadOrders();
                lblStatus.Text = $"✅  Статус заказа №{orderId} изменён: '{oldStatus}' → '{order.Status}'";
            }
        }

        private async void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (_currentUser.Roles.Contains("client"))
            {
                MessageBox.Show("У вас нет прав для удаления заказов!", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var orderId = (int)dgvOrders.CurrentRow.Cells["OrderId"].Value;
            var order = await _orderService.GetOrderByIdAsync(orderId);

            if (order == null) return;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить заказ №{orderId}?\n" +
                $"Клиент: {order.UserName}\nСумма: {order.TotalAmount:C}\n\n" +
                $"Это действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _orderService.DeleteOrderAsync(orderId);

                    // Логирование
                    await _userService.AddLogAsync(
                        _currentUser.UserId,
                        "Удаление заказа",
                        $"Удалён заказ №{orderId}. Клиент: {order.UserName}, Сумма: {order.TotalAmount:C}"
                    );

                    await LoadOrders();
                    lblStatus.Text = $"✅  Заказ №{orderId} удалён";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
            lblStatus.Text = "🔄  Данные обновлены";
        }

        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var orderId = (int)dgvOrders.CurrentRow.Cells["OrderId"].Value;
            var order = _filteredOrders.FirstOrDefault(o => o.OrderId == orderId);

            if (order == null) return;

            var details = $"═══════════════════════════════════\n";
            details += $"          КАРТОЧКА ЗАКАЗА\n";
            details += $"═══════════════════════════════════\n";
            details += $"№ заказа:      {order.OrderId}\n";
            details += $"Клиент:        {order.UserName ?? "—"}\n";
            details += $"Дата:          {order.OrderDate:dd.MM.yyyy HH:mm}\n";
            details += $"Сумма:         {order.TotalAmount:C}\n";
            details += $"Статус:        {order.Status}\n";
            details += $"Доставка:      {order.ShippingMethod ?? "—"}\n";
            details += $"Стоимость дост.: {order.ShippingCost:C}\n";
            details += $"Оплата:        {order.PaymentMethod ?? "—"}\n";
            details += $"Скидка:        {order.DiscountAmount:C}\n";
            details += $"Налог:         {order.TaxAmount:C}\n";
            details += $"═══════════════════════════════════\n";

            MessageBox.Show(details, $"Заказ №{order.OrderId}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}