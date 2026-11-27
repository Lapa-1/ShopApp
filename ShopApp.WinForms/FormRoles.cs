using Dapper;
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
    public partial class FormRoles : Form
    {
        private readonly UserService _userService;
        private readonly User _currentUser;
        private List<Role> _allRoles = new();
        private List<Role> _filteredRoles = new();

        public FormRoles(UserService userService, User currentUser = null)
        {
            InitializeComponent();
            _userService = userService;
            _currentUser = currentUser;
            this.Load += FormRoles_Load;
        }


        private async void FormRoles_Load(object sender, EventArgs e)
        {
            //  ПРОВЕРЯЕМ ПРАВА
            if (_currentUser != null && !_currentUser.Roles.Contains("admin"))
            {
                MessageBox.Show("У вас нет прав для управления ролями!", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            await LoadRoles();
        }

        private async Task LoadRoles()
        {
            try
            {
                _allRoles = (await _userService.GetAllRolesAsync()).ToList();
                ApplyFilter();
                lblStatus.Text = $"✅  Загружено ролей: {_allRoles.Count}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌  Ошибка загрузки данных";
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            var filtered = _allRoles.AsEnumerable();

            // Фильтр по поиску
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var searchText = txtSearch.Text.ToLower();
                filtered = filtered.Where(r => r.RoleName.ToLower().Contains(searchText));
            }

            _filteredRoles = filtered.ToList();

            dgvRoles.DataSource = _filteredRoles.Select(r => new
            {
                r.RoleId,
                Название = r.RoleName,
                Описание = GetRoleDescription(r.RoleName)
            }).ToList();

            // Скрываем RoleId
            if (dgvRoles.Columns["RoleId"] != null)
                dgvRoles.Columns["RoleId"].Visible = false;

            // Настраиваем ширину колонок
            if (dgvRoles.Columns["Название"] != null)
                dgvRoles.Columns["Название"].Width = 200;
            if (dgvRoles.Columns["Описание"] != null)
                dgvRoles.Columns["Описание"].Width = 400;

            lblRoleCount.Text = $"Всего ролей: {_filteredRoles.Count}";
        }

        private string GetRoleDescription(string roleName)
        {
            return roleName.ToLower() switch
            {
                "admin" => "Полный доступ ко всем функциям системы",
                "manager" => "Управление заказами и товарами",
                "client" => "Просмотр товаров и оформление заказов",
                "moderator" => "Модерация контента и пользователей",
                "user" => "Базовый доступ к системе",
                _ => "Пользовательская роль"
            };
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private async void btnAddRole_Click(object sender, EventArgs e)
        {
            var inputForm = new Form();
            inputForm.Text = "Добавление новой роли";
            inputForm.Size = new Size(400, 200);
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;
            inputForm.BackColor = Color.White;

            var lblName = new Label
            {
                Text = "Название роли:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(20, 20),
                AutoSize = true
            };

            var txtName = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(20, 45),
                Size = new Size(340, 25)
            };

            var btnOk = new Button
            {
                Text = "✅  Создать",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(150, 90),
                Size = new Size(100, 32),
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button
            {
                Text = "✖  Отмена",
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(80, 80, 80),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(260, 90),
                Size = new Size(100, 32),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnCancel.FlatAppearance.BorderSize = 1;

            btnOk.Click += (s, ev) => { inputForm.DialogResult = DialogResult.OK; inputForm.Close(); };
            btnCancel.Click += (s, ev) => { inputForm.DialogResult = DialogResult.Cancel; inputForm.Close(); };

            inputForm.Controls.AddRange(new Control[] { lblName, txtName, btnOk, btnCancel });
            inputForm.AcceptButton = btnOk;
            inputForm.CancelButton = btnCancel;

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                var roleName = txtName.Text.Trim();

                if (string.IsNullOrEmpty(roleName))
                {
                    MessageBox.Show("Введите название роли.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_allRoles.Any(r => r.RoleName.ToLower() == roleName.ToLower()))
                {
                    MessageBox.Show($"Роль '{roleName}' уже существует.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    // Создаём роль через SQL
                    using var conn = new Npgsql.NpgsqlConnection("Host=localhost;Port=5432;Database=shop3;Username=postgres;Password=1;");
                    await conn.OpenAsync();

                    var sql = "INSERT INTO roles (role_name) VALUES (@roleName) RETURNING role_id";
                    var roleId = await conn.ExecuteScalarAsync<int>(sql, new { roleName });

                    // Логирование
                    await _userService.AddLogAsync(
                        null,
                        "Создание роли",
                        $"Создана новая роль: {roleName} (ID: {roleId})"
                    );

                    await LoadRoles();
                    lblStatus.Text = $"✅  Роль '{roleName}' создана";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка создания роли: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnEditRole_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null)
            {
                MessageBox.Show("Выберите роль для изменения.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var roleId = (int)dgvRoles.CurrentRow.Cells["RoleId"].Value;
            var role = _filteredRoles.FirstOrDefault(r => r.RoleId == roleId);

            if (role == null) return;

            // Защита от изменения системных ролей
            if (role.RoleName.ToLower() == "admin")
            {
                MessageBox.Show("Нельзя изменить системную роль 'admin'.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var inputForm = new Form();
            inputForm.Text = "Изменение роли";
            inputForm.Size = new Size(400, 200);
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;
            inputForm.BackColor = Color.White;

            var lblName = new Label
            {
                Text = "Новое название роли:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(20, 20),
                AutoSize = true
            };

            var txtName = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(20, 45),
                Size = new Size(340, 25),
                Text = role.RoleName
            };

            var btnOk = new Button
            {
                Text = "✅  Сохранить",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(150, 90),
                Size = new Size(100, 32),
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button
            {
                Text = "✖  Отмена",
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(80, 80, 80),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(260, 90),
                Size = new Size(100, 32),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnCancel.FlatAppearance.BorderSize = 1;

            btnOk.Click += (s, ev) => { inputForm.DialogResult = DialogResult.OK; inputForm.Close(); };
            btnCancel.Click += (s, ev) => { inputForm.DialogResult = DialogResult.Cancel; inputForm.Close(); };

            inputForm.Controls.AddRange(new Control[] { lblName, txtName, btnOk, btnCancel });
            inputForm.AcceptButton = btnOk;
            inputForm.CancelButton = btnCancel;

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                var newName = txtName.Text.Trim();

                if (string.IsNullOrEmpty(newName))
                {
                    MessageBox.Show("Введите название роли.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_allRoles.Any(r => r.RoleName.ToLower() == newName.ToLower() && r.RoleId != roleId))
                {
                    MessageBox.Show($"Роль '{newName}' уже существует.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using var conn = new Npgsql.NpgsqlConnection("Host=localhost;Port=5432;Database=shop4;Username=postgres;Password=1;");
                    await conn.OpenAsync();

                    var sql = "UPDATE roles SET role_name = @newName WHERE role_id = @roleId";
                    await conn.ExecuteAsync(sql, new { newName, roleId });

                    // Логирование
                    await _userService.AddLogAsync(
                        null,
                        "Изменение роли",
                        $"Роль '{role.RoleName}' переименована в '{newName}'"
                    );

                    await LoadRoles();
                    lblStatus.Text = $"✅  Роль изменена: '{role.RoleName}' → '{newName}'";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка изменения роли: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnDeleteRole_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null)
            {
                MessageBox.Show("Выберите роль для удаления.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var roleId = (int)dgvRoles.CurrentRow.Cells["RoleId"].Value;
            var role = _filteredRoles.FirstOrDefault(r => r.RoleId == roleId);

            if (role == null) return;

            // Защита от удаления системных ролей
            if (role.RoleName.ToLower() == "admin")
            {
                MessageBox.Show("Нельзя удалить системную роль 'admin'.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверяем есть ли пользователи с этой ролью
            try
            {
                using var conn = new Npgsql.NpgsqlConnection("Host=localhost;Port=5432;Database=shop4;Username=postgres;Password=1;");
                await conn.OpenAsync();

                var userCount = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM user_roles WHERE role_id = @roleId",
                    new { roleId });

                if (userCount > 0)
                {
                    var result = MessageBox.Show(
                        $"Роль '{role.RoleName}' используется {userCount} пользователями.\n" +
                        $"При удалении роли пользователи потеряют эту роль.\n\n" +
                        $"Продолжить?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                        return;
                }
                else
                {
                    var result = MessageBox.Show(
                        $"Вы действительно хотите удалить роль '{role.RoleName}'?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                        return;
                }

                var sql = "DELETE FROM roles WHERE role_id = @roleId";
                await conn.ExecuteAsync(sql, new { roleId });

                // Логирование
                await _userService.AddLogAsync(
                    null,
                    "Удаление роли",
                    $"Удалена роль: {role.RoleName} (ID: {roleId})"
                );

                await LoadRoles();
                lblStatus.Text = $"✅  Роль '{role.RoleName}' удалена";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления роли: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRoles();
            lblStatus.Text = "🔄  Данные обновлены";
        }

        private void dgvRoles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var roleId = (int)dgvRoles.CurrentRow.Cells["RoleId"].Value;
            var role = _filteredRoles.FirstOrDefault(r => r.RoleId == roleId);

            if (role == null) return;

            // Подсчитываем пользователей с этой ролью
            int userCount = 0;
            try
            {
                using var conn = new Npgsql.NpgsqlConnection("Host=localhost;Port=5432;Database=shop4;Username=postgres;Password=1;");
                conn.Open();
                userCount = conn.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM user_roles WHERE role_id = @roleId",
                    new { roleId });
            }
            catch { }

            var details = $"═══════════════════════════════════\n";
            details += $"          КАРТОЧКА РОЛИ\n";
            details += $"═══════════════════════════════════\n";
            details += $"ID:            {role.RoleId}\n";
            details += $"Название:      {role.RoleName}\n";
            details += $"Описание:      {GetRoleDescription(role.RoleName)}\n";
            details += $"Пользователей: {userCount}\n";
            details += $"Системная:     {(role.RoleName.ToLower() == "admin" ? "✅ Да" : "❌ Нет")}\n";
            details += $"═══════════════════════════════════\n";

            MessageBox.Show(details, $"Роль: {role.RoleName}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}