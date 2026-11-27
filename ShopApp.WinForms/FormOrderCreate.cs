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
    public partial class FormOrderCreate : Form
    {
        private readonly OrderService _orderService;
        private readonly UserService _userService;
        private readonly int _currentUserId;
        private readonly User _currentUser;
        private List<User> _users = new();
        private List<Product> _products = new();
        private List<OrderItem> _items = new();

        public FormOrderCreate(OrderService orderService, UserService userService, int currentUserId = 0, User currentUser = null)
        {
            InitializeComponent();
            _orderService = orderService;
            _userService = userService;
            _currentUserId = currentUserId;
            _currentUser = currentUser;

            // Заполняем ComboBox способов доставки и оплаты
            cmbShippingMethod.Items.AddRange(new object[] { "Курьер", "Самовывоз", "Почта", "Транспортная компания" });
            cmbShippingMethod.SelectedIndex = 0;

            cmbPaymentMethod.Items.AddRange(new object[] { "Карта", "Наличные", "Банковский перевод", "Электронные деньги" });
            cmbPaymentMethod.SelectedIndex = 0;

            this.Load += FormOrderCreate_Load;
        }

        private async void FormOrderCreate_Load(object sender, EventArgs e)
        {
            bool isClient = _currentUser?.Roles.Contains("client") == true;

            await LoadData();

            if (isClient)
            {
                cmbClient.Visible = false;
                lblClient.Visible = false;
            }
        }

        private async Task LoadData()
        {
            try
            {
                bool isClient = _currentUser?.Roles.Contains("client") == true;

                // Загружаем клиентов (только если не клиент)
                if (!isClient)
                {
                    _users = (await _userService.GetAllUsersAsync()).ToList();
                    cmbClient.Items.Clear();
                    foreach (var user in _users)
                    {
                        cmbClient.Items.Add($"{user.Fio} ({user.Email})");
                    }

                    // Если передан текущий пользователь - выбираем его
                    if (_currentUserId > 0)
                    {
                        var currentUser = _users.FirstOrDefault(u => u.UserId == _currentUserId);
                        if (currentUser != null)
                        {
                            cmbClient.SelectedIndex = _users.IndexOf(currentUser);
                        }
                    }
                    else if (cmbClient.Items.Count > 0)
                    {
                        cmbClient.SelectedIndex = 0;
                    }
                }
                else
                {
                    _users = new List<User> { _currentUser };
                }

                // Загружаем товары
                var productService = Program.ServiceProvider!.GetRequiredService<ProductService>();
                _products = (await productService.GetAllProductsAsync()).ToList();
                cmbProduct.Items.Clear();
                foreach (var product in _products)
                {
                    cmbProduct.Items.Add($"{product.Name} - {product.Price:C}");
                }
                if (cmbProduct.Items.Count > 0)
                {
                    cmbProduct.SelectedIndex = 0;
                }

                UpdateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productIndex = cmbProduct.SelectedIndex;
            var product = _products[productIndex];
            var quantity = (int)numQuantity.Value;

            // Проверяем есть ли уже такой товар
            var existingItem = _items.FirstOrDefault(i => i.ProductId == product.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _items.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    Quantity = quantity,
                    UnitPrice = product.Price,
                    Discount = 0
                });
            }

            RefreshItemsTable();
            UpdateTotal();

            // Сбрасываем количество
            numQuantity.Value = 1;
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Выберите позицию для удаления.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var index = dgvItems.CurrentRow.Index;
            if (index >= 0 && index < _items.Count)
            {
                _items.RemoveAt(index);
                RefreshItemsTable();
                UpdateTotal();
            }
        }

        private void RefreshItemsTable()
        {
            dgvItems.DataSource = null;
            dgvItems.DataSource = _items.Select(i => new
            {
                i.ProductName,
                i.Quantity,
                Цена = i.UnitPrice.ToString("C"),
                Скидка = i.Discount.ToString("C"),
                Итого = (i.UnitPrice * i.Quantity - i.Discount).ToString("C")
            }).ToList();

            // Настраиваем ширину колонок
            if (dgvItems.Columns["ProductName"] != null)
                dgvItems.Columns["ProductName"].HeaderText = "Товар";
            if (dgvItems.Columns["Quantity"] != null)
                dgvItems.Columns["Quantity"].HeaderText = "Кол-во";
        }

        private void UpdateTotal()
        {
            var shippingCost = decimal.TryParse(txtShippingCost.Text, out var sc) ? sc : 0;
            var discount = decimal.TryParse(txtDiscount.Text, out var d) ? d : 0;
            var subtotal = _items.Sum(i => i.UnitPrice * i.Quantity - i.Discount);
            var total = subtotal + shippingCost;

            lblTotalAmount.Text = total.ToString("C");
            lblTotalAmount.ForeColor = total > 0 ? Color.FromArgb(40, 167, 69) : Color.FromArgb(180, 180, 180);
        }

        private void txtShippingCost_TextChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // ОПРЕДЕЛЯЕМ ID ПОЛЬЗОВАТЕЛЯ
                int userId;
                bool isClient = _currentUser?.Roles.Contains("client") == true;

                if (isClient)
                {
                    userId = _currentUser.UserId;
                }
                else
                {
                    if (cmbClient.SelectedItem == null)
                    {
                        MessageBox.Show("Выберите клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    userId = _users[cmbClient.SelectedIndex].UserId;
                }

                if (!_items.Any())
                {
                    MessageBox.Show("Добавьте хотя бы один товар.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var shippingCost = decimal.TryParse(txtShippingCost.Text, out var sc) ? sc : 0;
                var discount = decimal.TryParse(txtDiscount.Text, out var d) ? d : 0;
                var total = _items.Sum(i => i.UnitPrice * i.Quantity - i.Discount) + shippingCost;

                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    TotalAmount = total,
                    Status = "новый",
                    ShippingMethod = cmbShippingMethod.Text,
                    ShippingCost = shippingCost,
                    PaymentMethod = cmbPaymentMethod.Text,
                    DiscountAmount = discount,
                    TaxAmount = 0
                };

                var orderId = await _orderService.CreateOrderAsync(order);

                foreach (var item in _items)
                {
                    item.OrderId = orderId;
                    await _orderService.AddOrderItemAsync(item);
                }

                // Логирование
                var itemsDesc = string.Join(", ", _items.Select(i => $"{i.ProductName} x{i.Quantity}"));
                await _userService.AddLogAsync(
                    _currentUserId > 0 ? _currentUserId : (int?)null,
                    "Создание заказа",
                    $"Создан заказ №{orderId} на сумму {total:C}. Товары: {itemsDesc}"
                );

                MessageBox.Show($"Заказ №{orderId} создан успешно!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}