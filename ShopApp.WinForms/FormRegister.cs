using ShopApp.Core.DTOs;
using ShopApp.Core.Models;
using ShopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShopApp.WinForms
{
    public partial class FormRegister : Form
    {
        private readonly UserService _userService;

        public FormRegister(UserService userService)
        {
            InitializeComponent();
            _userService = userService;
            this.Text = "Регистрация нового пользователя";
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {
            // Устанавливаем максимальную дату рождения (18 лет)
            dtpBirthDate.MaxDate = DateTime.Now.AddYears(-18);
            dtpBirthDate.MinDate = new DateTime(1940, 1, 1);
            dtpBirthDate.Value = new DateTime(2000, 1, 1);
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    ShowError("Введите email.");
                    return;
                }

                if (!IsValidEmail(txtEmail.Text))
                {
                    ShowError("Некорректный формат email.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFio.Text))
                {
                    ShowError("Введите ФИО.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    ShowError("Введите телефон.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    ShowError("Введите пароль.");
                    return;
                }

                if (txtPassword.Text.Length < 6)
                {
                    ShowError("Пароль должен содержать минимум 6 символов.");
                    return;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    ShowError("Пароли не совпадают.");
                    return;
                }

                // Создаём DTO
                var dto = new RegisterDto
                {
                    Email = txtEmail.Text.Trim(),
                    Fio = txtFio.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Password = txtPassword.Text,
                    BirthDate = dtpBirthDate.Value.Date
                };

                // Регистрируем
                var result = await _userService.RegisterAsync(dto);

                if (result.Contains("успешна", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Регистрация прошла успешно!\nТеперь вы можете войти в систему.",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    ShowError(result);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка регистрации: {ex.Message}");
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnShowPassword.Text = txtPassword.UseSystemPasswordChar ? "Показать" : "Скрыть";
        }

        private void btnShowConfirmPassword_Click(object sender, EventArgs e)
        {
            txtConfirmPassword.UseSystemPasswordChar = !txtConfirmPassword.UseSystemPasswordChar;
            btnShowConfirmPassword.Text = txtConfirmPassword.UseSystemPasswordChar ? "Показать" : "Скрыть";
        }
    }
}