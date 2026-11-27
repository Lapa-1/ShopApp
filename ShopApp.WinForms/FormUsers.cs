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
    public partial class FormUsers : Form
    {
        private readonly UserService _userService;
        private readonly User _currentUser;
        private List<User> _allUsers = new();
        private List<User> _filteredUsers = new();

        public FormUsers(UserService userService, User currentUser = null)
        {
            InitializeComponent();
            _userService = userService;
            _currentUser = currentUser;
            this.Load += FormUsers_Load;
        }
        private async void FormUsers_Load(object sender, EventArgs e)
        {
            if (_currentUser != null && !_currentUser.Roles.Contains("admin"))
            {
                MessageBox.Show("У вас нет прав для управления пользователями!", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            await LoadUsers();
            await LoadRoleFilter();
        }

        private async Task LoadUsers()
        {
            try
            {
                _allUsers = (await _userService.GetAllUsersAsync()).ToList();
                ApplyFilters();
                lblStatus.Text = $"✅  Загружено пользователей: {_allUsers.Count}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌  Ошибка загрузки данных";
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadRoleFilter()
        {
            try
            {
                var roles = (await _userService.GetAllRolesAsync()).ToList();

                cmbRoleFilter.Items.Clear();
                cmbRoleFilter.Items.Add("Все роли");
                foreach (var role in roles)
                {
                    cmbRoleFilter.Items.Add(role.RoleName);
                }
                cmbRoleFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ролей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            var filtered = _allUsers.AsEnumerable();

            // Фильтр по роли
            if (cmbRoleFilter.SelectedIndex > 0)
            {
                var selectedRole = cmbRoleFilter.SelectedItem.ToString();
                filtered = filtered.Where(u => u.Roles != null && u.Roles.Contains(selectedRole));
            }

            // Фильтр по поиску
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var searchText = txtSearch.Text.ToLower();
                filtered = filtered.Where(u =>
                    (u.Fio?.ToLower().Contains(searchText) == true) ||
                    (u.Email?.ToLower().Contains(searchText) == true) ||
                    (u.Phone?.ToLower().Contains(searchText) == true));
            }

            _filteredUsers = filtered.ToList();

            dgvUsers.DataSource = _filteredUsers.Select(u => new
            {
                u.UserId,
                u.Email,
                ФИО = u.Fio,
                Телефон = u.Phone,
                Роли = string.Join(", ", u.Roles ?? new List<string>()),
                Активен = u.IsActive ? "✅ Да" : "❌ Нет",
                Регистрация = u.CreatedAt.ToString("dd.MM.yyyy"),
                Последний_вход = u.LastVisit?.ToString("dd.MM.yyyy") ?? "Никогда",
                Покупки = u.TotalPurchases.ToString("C")
            }).ToList();

            // Скрываем UserId
            if (dgvUsers.Columns["UserId"] != null)
                dgvUsers.Columns["UserId"].Visible = false;

            lblUserCount.Text = $"Всего пользователей: {_filteredUsers.Count}";
        }

        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userId = (int)dgvUsers.CurrentRow.Cells["UserId"].Value;
            var user = _filteredUsers.FirstOrDefault(u => u.UserId == userId);

            if (user == null) return;

            var action = user.IsActive ? "заблокировать" : "разблокировать";
            var result = MessageBox.Show(
                $"Вы действительно хотите {action} пользователя {user.Fio}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    user.IsActive = !user.IsActive;
                    await _userService.UpdateUserAsync(user);

                    // Логирование
                    await _userService.AddLogAsync(
                        null,
                        user.IsActive ? "Разблокировка пользователя" : "Блокировка пользователя",
                        $"Пользователь {user.Fio} ({user.Email}) {(user.IsActive ? "разблокирован" : "заблокирован")}"
                    );

                    await LoadUsers();
                    lblStatus.Text = $"✅  Пользователь {(user.IsActive ? "разблокирован" : "заблокирован")}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnAssignRole_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userId = (int)dgvUsers.CurrentRow.Cells["UserId"].Value;
            var user = _filteredUsers.FirstOrDefault(u => u.UserId == userId);

            if (user == null) return;

            try
            {
                var roles = (await _userService.GetAllRolesAsync()).ToList();

                if (roles == null || roles.Count == 0)
                {
                    MessageBox.Show("В системе нет доступных ролей.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var form = new FormSelectRole(roles, user.Roles ?? new List<string>());
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var selectedRoleId = form.SelectedRoleId;
                    var selectedRole = roles.FirstOrDefault(r => r.RoleId == selectedRoleId);

                    if (selectedRole == null) return;

                    // Удаляем старые роли
                    if (user.Roles != null)
                    {
                        foreach (var roleName in user.Roles)
                        {
                            var role = roles.FirstOrDefault(r => r.RoleName == roleName);
                            if (role != null)
                                await _userService.RemoveRoleFromUserAsync(userId, role.RoleId);
                        }
                    }

                    // Добавляем новую роль
                    await _userService.AddRoleToUserAsync(userId, selectedRoleId);

                    // Логирование
                    await _userService.AddLogAsync(
                        null,
                        "Назначение роли",
                        $"Пользователю {user.Fio} назначена роль '{selectedRole.RoleName}'"
                    );

                    await LoadUsers();
                    lblStatus.Text = $"✅  Роль '{selectedRole.RoleName}' назначена пользователю {user.Fio}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userId = (int)dgvUsers.CurrentRow.Cells["UserId"].Value;
            var user = _filteredUsers.FirstOrDefault(u => u.UserId == userId);

            if (user == null) return;

            // Защита от удаления админа
            if (user.Roles != null && user.Roles.Contains("admin"))
            {
                MessageBox.Show("Нельзя удалить пользователя с ролью 'admin'.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить пользователя {user.Fio}?\nЭто действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _userService.DeleteUserAsync(userId);

                    // Логирование
                    await _userService.AddLogAsync(
                        null,
                        "Удаление пользователя",
                        $"Удалён пользователь {user.Fio} ({user.Email})"
                    );

                    await LoadUsers();
                    lblStatus.Text = $"✅  Пользователь {user.Fio} удалён";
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
            LoadUsers();
            lblStatus.Text = "🔄  Данные обновлены";
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var userId = (int)dgvUsers.CurrentRow.Cells["UserId"].Value;
            var user = _filteredUsers.FirstOrDefault(u => u.UserId == userId);

            if (user == null) return;

            var details = $"═══════════════════════════════════\n";
            details += $"          КАРТОЧКА ПОЛЬЗОВАТЕЛЯ\n";
            details += $"═══════════════════════════════════\n";
            details += $"ID:            {user.UserId}\n";
            details += $"ФИО:           {user.Fio}\n";
            details += $"Email:         {user.Email}\n";
            details += $"Телефон:       {user.Phone}\n";
            details += $"Роли:          {string.Join(", ", user.Roles ?? new List<string>())}\n";
            details += $"Активен:       {(user.IsActive ? "✅ Да" : "❌ Нет")}\n";
            details += $"Регистрация:   {user.CreatedAt:dd.MM.yyyy}\n";
            details += $"Последний вход:{user.LastVisit?.ToString("dd.MM.yyyy") ?? "Никогда"}\n";
            details += $"Покупки:       {user.TotalPurchases:C}\n";
            details += $"═══════════════════════════════════\n";

            MessageBox.Show(details, $"Пользователь: {user.Fio}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }
    }
}