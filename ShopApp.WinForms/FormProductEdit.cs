using Microsoft.Extensions.DependencyInjection;
using ShopApp.Core.Models;
using ShopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShopApp.WinForms
{
    public partial class FormProductEdit : Form
    {
        private readonly ProductService _productService;
        private readonly Product? _editingProduct;
        private List<ProductCategory> _categories = new();
        private List<Supplier> _suppliers = new();

        public FormProductEdit(ProductService productService, Product? product = null)
        {
            InitializeComponent();
            _productService = productService;
            _editingProduct = product;
            this.Text = product == null ? "Добавление товара" : "Редактирование товара";
            this.Load += FormProductEdit_Load;

            // Добавляем обработчики для эффектов при наведении
            btnSave.MouseEnter += btnSave_MouseEnter;
            btnSave.MouseLeave += btnSave_MouseLeave;
            btnCancel.MouseEnter += btnCancel_MouseEnter;
            btnCancel.MouseLeave += btnCancel_MouseLeave;
        }

        private async void FormProductEdit_Load(object? sender, EventArgs e)
        {
            await LoadComboBoxes();

            if (_editingProduct != null)
                LoadProductData(_editingProduct);
        }

        private async Task LoadComboBoxes()
        {
            try
            {
                // Загружаем категории
                _categories = (await _productService.GetAllCategoriesAsync()).ToList();


                if (_categories.Count == 0)
                {
                    MessageBox.Show("В базе нет категорий! Добавьте категории в таблицу product_categories.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Настраиваем ComboBox категорий
                cmbCategory.DataSource = _categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
                cmbCategory.SelectedIndex = 0;  

                // Загружаем поставщиков
                _suppliers = (await _productService.GetAllSuppliersAsync()).ToList();
                cmbSupplier.DataSource = _suppliers;
                cmbSupplier.DisplayMember = "Name";
                cmbSupplier.ValueMember = "SupplierId";
                cmbSupplier.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списков: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductData(Product product)
        {
            txtName.Text = product.Name;
            txtDescription.Text = product.Description ?? "";
            txtPrice.Text = product.Price.ToString("0.00");
            txtDiscountedPrice.Text = product.DiscountedPrice?.ToString("0.00") ?? "";
            txtWeight.Text = product.Weight ?? "";
            txtGuarantee.Text = product.Guarantee ?? "";

            // Выбор категории
            if (_categories.Any())
            {
                var category = _categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                if (category != null)
                    cmbCategory.SelectedItem = category;
            }

            // Выбор поставщика
            if (product.SupplierId.HasValue && _suppliers.Any())
            {
                var supplier = _suppliers.FirstOrDefault(s => s.SupplierId == product.SupplierId.Value);
                if (supplier != null)
                    cmbSupplier.SelectedItem = supplier;
            }
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out var price))
                {
                    MessageBox.Show("Некорректная цена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCategory.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedCategory = cmbCategory.SelectedItem as ProductCategory;
                if (selectedCategory == null)
                {
                    MessageBox.Show("Ошибка получения категории.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var product = _editingProduct ?? new Product();
                product.Name = txtName.Text.Trim();
                product.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
                product.Price = price;
                product.DiscountedPrice = decimal.TryParse(txtDiscountedPrice.Text, out var discount) ? discount : (decimal?)null;
                product.Weight = string.IsNullOrWhiteSpace(txtWeight.Text) ? null : txtWeight.Text.Trim();
                product.Guarantee = string.IsNullOrWhiteSpace(txtGuarantee.Text) ? null : txtGuarantee.Text.Trim();
                product.CategoryId = selectedCategory.CategoryId;

                int? supplierId = null;
                if (cmbSupplier.SelectedItem != null)
                {
                    var selectedSupplier = cmbSupplier.SelectedItem as Supplier;
                    if (selectedSupplier != null && selectedSupplier.SupplierId > 0)
                    {
                        supplierId = selectedSupplier.SupplierId;
                    }
                }
                product.SupplierId = supplierId;

                if (_editingProduct == null)
                {
                    await _productService.CreateProductAsync(product);

                    //  ЛОГИРОВАНИЕ
                    var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
                    await userService.AddLogAsync(null, "Создание товара", $"Создан товар: {product.Name}, Цена: {product.Price:C}");
                }
                else
                {
                    product.ProductId = _editingProduct.ProductId;
                    await _productService.UpdateProductAsync(product);

                    //  ЛОГИРОВАНИЕ
                    var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
                    await userService.AddLogAsync(null, "Редактирование товара", $"Изменён товар ID={product.ProductId}: {product.Name}");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\n{ex.InnerException?.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void btnSave_MouseEnter(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(35, 80, 150);
        }

        private void btnSave_MouseLeave(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(45, 100, 180);
        }

        private void btnCancel_MouseEnter(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.White;
        }
    }
}
