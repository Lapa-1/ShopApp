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
    public partial class FormLogin : Form
    {
        private readonly UserService _userService;

        public FormLogin(UserService userService)
        {
            InitializeComponent();
            _userService = userService;

            // Добавляем обработчики для эффектов при наведении
            btnLogin.MouseEnter += BtnLogin_MouseEnter;
            btnLogin.MouseLeave += BtnLogin_MouseLeave;
            btnRegister.MouseEnter += BtnRegister_MouseEnter;
            btnRegister.MouseLeave += BtnRegister_MouseLeave;
        }

        private void BtnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(35, 80, 150);
        }

        private void BtnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(45, 100, 180);
        }

        private void BtnRegister_MouseEnter(object sender, EventArgs e)
        {
            btnRegister.BackColor = Color.FromArgb(240, 245, 255);
        }

        private void BtnRegister_MouseLeave(object sender, EventArgs e)
        {
            btnRegister.BackColor = Color.White;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var user = await _userService.LoginAsync(txtEmail.Text, txtPassword.Text);

                // логирование входа
                await _userService.AddLogAsync(
                    user.UserId,
                    "Вход в систему",
                    $"Пользователь {user.Fio} ({user.Email}) успешно вошёл в систему"
                );

                var mainForm = new FormMain(user, _userService);
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnRegister_Click(object sender, EventArgs e)
        {
            var userService = Program.ServiceProvider!.GetRequiredService<UserService>();
            var registerForm = new FormRegister(userService);

            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                // После успешной регистрации очищаем поля
                txtEmail.Text = "";
                txtPassword.Text = "";
                txtEmail.Focus();
            }
        }
        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnShowPassword.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }
    }
}