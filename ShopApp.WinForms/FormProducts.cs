using Microsoft.Extensions.DependencyInjection;
using ShopApp.Core.Models;
using ShopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShopApp.WinForms
{
    public partial class FormProducts : Form
    {
        private readonly ProductService _productService;
        private readonly User _currentUser;
        private List<Product> _products = new();

        public FormProducts(ProductService productService, User currentUser = null)
        {
            InitializeComponent();
            _productService = productService;
            _currentUser = currentUser;
            this.Load += FormProducts_Load;
        }

        private async void FormProducts_Load(object sender, EventArgs e)
        {
            // Проверяем права
            if (_currentUser != null && _currentUser.Roles.Contains("client"))
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }

            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _products = (await _productService.GetAllProductsAsync()).ToList();

                dgvProducts.DataSource = _products.Select(p => new
                {
                    p.ProductId,
                    Название = p.Name,
                    Цена = p.Price.ToString("C"),
                    Категория = p.CategoryName ?? "—",
                    Поставщик = p.SupplierName ?? "—"
                }).ToList();

                lblProductCount.Text = $"Всего товаров: {_products.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            var productService = Program.ServiceProvider!.GetRequiredService<ProductService>();
            var form = new FormProductEdit(productService);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProductsAsync();
            }
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для изменения.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productId = (int)dgvProducts.CurrentRow.Cells["ProductId"].Value;
            var product = _products.FirstOrDefault(p => p.ProductId == productId);

            if (product == null) return;

            var productService = Program.ServiceProvider!.GetRequiredService<ProductService>();
            var form = new FormProductEdit(productService, product);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProductsAsync();
            }
        }

        private async void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для удаления.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productId = (int)dgvProducts.CurrentRow.Cells["ProductId"].Value;
            var product = _products.FirstOrDefault(p => p.ProductId == productId);

            if (product == null) return;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить товар '{product.Name}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _productService.DeleteProductAsync(productId);
                    await LoadProductsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadProductsAsync();
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Обработчик клика по ячейке
        }
    }
}