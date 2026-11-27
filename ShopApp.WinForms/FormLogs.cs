using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShopApp.Core.Models;
using Npgsql;

namespace ShopApp.WinForms
{
    public partial class FormLogs : Form
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=shop3;Username=postgres;Password=1;";
        private readonly User _currentUser;
        private List<Log> _allLogs = new List<Log>();
        private List<User> _users = new List<User>();

        public FormLogs(User currentUser = null)
        {
            InitializeComponent();
            _currentUser = currentUser;
            this.Load += FormLogs_Load;
        }

        private async void FormLogs_Load(object sender, EventArgs e)
        {
            // ПРОВЕРЯЕМ ПРАВА
            if (_currentUser != null && !_currentUser.Roles.Contains("admin"))
            {
                MessageBox.Show("У вас нет прав для просмотра журнала действий!", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            dtpFrom.Value = DateTime.Now.AddDays(-30);
            dtpTo.Value = DateTime.Now;

            await LoadUsers();
            await LoadLogs();
        }

        private async Task LoadUsers()
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                var sql = "SELECT user_id, fio FROM users ORDER BY fio";
                var cmd = new NpgsqlCommand(sql, conn);
                var reader = await cmd.ExecuteReaderAsync();

                _users = new List<User>();
                while (await reader.ReadAsync())
                {
                    _users.Add(new User
                    {
                        UserId = reader.GetInt32(0),
                        Fio = reader.GetString(1)
                    });
                }
                await reader.CloseAsync();

                cmbUserFilter.Items.Clear();
                cmbUserFilter.Items.Add("Все пользователи");
                foreach (var user in _users)
                {
                    cmbUserFilter.Items.Add($"{user.Fio} (ID: {user.UserId})");
                }
                cmbUserFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadLogs()
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                var sql = @"
                    SELECT 
                        l.log_id,
                        l.user_id,
                        u.fio,
                        l.action,
                        l.details,
                        l.timestamp
                    FROM logs l
                    LEFT JOIN users u ON l.user_id = u.user_id
                    ORDER BY l.timestamp DESC";

                var cmd = new NpgsqlCommand(sql, conn);
                var reader = await cmd.ExecuteReaderAsync();

                _allLogs = new List<Log>();

                while (await reader.ReadAsync())
                {
                    var log = new Log
                    {
                        LogId = reader.GetInt32(0),
                        UserId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                        UserName = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Action = reader.IsDBNull(3) ? "Неизвестно" : reader.GetString(3),
                        Details = reader.IsDBNull(4) ? null : reader.GetString(4),
                        Timestamp = reader.IsDBNull(5) ? DateTime.Now : reader.GetDateTime(5)
                    };

                    _allLogs.Add(log);
                }

                await reader.CloseAsync();

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки логов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            var filtered = _allLogs.AsEnumerable();

            // Фильтр по дате
            var fromDate = dtpFrom.Value.Date;
            var toDate = dtpTo.Value.Date.AddDays(1);

            filtered = filtered.Where(l => l.Timestamp.Date >= fromDate && l.Timestamp.Date <= toDate);

            // Фильтр по пользователю
            if (cmbUserFilter.SelectedIndex > 0 && _users != null && cmbUserFilter.SelectedIndex - 1 < _users.Count)
            {
                var selectedUser = _users[cmbUserFilter.SelectedIndex - 1];
                filtered = filtered.Where(l => l.UserId == selectedUser.UserId);
            }

            // Фильтр по действию
            if (!string.IsNullOrWhiteSpace(txtActionFilter.Text))
            {
                var actionFilter = txtActionFilter.Text.ToLower();
                filtered = filtered.Where(l => l.Action.ToLower().Contains(actionFilter));
            }

            var filteredList = filtered.ToList();

            dgvLogs.DataSource = filteredList.Select(l => new
            {
                l.LogId,
                Пользователь = l.UserName ?? "🤖  Система",
                Действие = GetActionWithIcon(l.Action),
                Детали = l.Details ?? "—",
                Время = l.Timestamp.ToString("dd.MM.yyyy HH:mm:ss")
            }).ToList();

            // Скрываем ID
            if (dgvLogs.Columns["LogId"] != null)
                dgvLogs.Columns["LogId"].Visible = false;

            // Настраиваем ширину колонок
            if (dgvLogs.Columns["Пользователь"] != null)
                dgvLogs.Columns["Пользователь"].Width = 180;
            if (dgvLogs.Columns["Действие"] != null)
                dgvLogs.Columns["Действие"].Width = 200;
            if (dgvLogs.Columns["Время"] != null)
                dgvLogs.Columns["Время"].Width = 160;

            lblCount.Text = $"Записей: {filteredList.Count} (всего в БД: {_allLogs.Count})";
            lblLogCount.Text = $"Всего записей: {_allLogs.Count}";
        }

        private string GetActionWithIcon(string action)
        {
            return action.ToLower() switch
            {
                "вход в систему" => "🚪  Вход в систему",
                "выход из системы" => "🚪  Выход из системы",
                "регистрация" => "👤  Регистрация",
                "создание товара" => "📦  Создание товара",
                "редактирование товара" => "✏️  Редактирование товара",
                "удаление товара" => "️  Удаление товара",
                "создание заказа" => "🛒  Создание заказа",
                "изменение статуса заказа" => "🔄  Изменение статуса",
                "удаление заказа" => "🗑️  Удаление заказа",
                "блокировка пользователя" => "🔒  Блокировка",
                "разблокировка пользователя" => "  Разблокировка",
                "назначение роли" => "🔑  Назначение роли",
                "создание роли" => "  Создание роли",
                "изменение роли" => "🔑  Изменение роли",
                "удаление роли" => "🔑  Удаление роли",
                _ => $"📋  {action}"
            };
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Now.AddDays(-30);
            dtpTo.Value = DateTime.Now;
            cmbUserFilter.SelectedIndex = 0;
            txtActionFilter.Text = "";
            ApplyFilter();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadLogs();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvLogs.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для просмотра деталей.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var logId = (int)dgvLogs.CurrentRow.Cells["LogId"].Value;
            var log = _allLogs.FirstOrDefault(l => l.LogId == logId);

            if (log != null)
            {
                var details = $"═══════════════════════════════════════\n";
                details += $"          ДЕТАЛИ ДЕЙСТВИЯ\n";
                details += $"═══════════════════════════════════════\n";
                details += $"ID записи:     {log.LogId}\n";
                details += $"Пользователь:  {log.UserName ?? "  Система"}\n";
                details += $"ID пользователя: {log.UserId?.ToString() ?? "—"}\n";
                details += $"Действие:      {log.Action}\n";
                details += $"Время:         {log.Timestamp:dd.MM.yyyy HH:mm:ss}\n";
                details += $"═══════════════════════════════════════\n";
                details += $"Детали:\n";
                details += $"───────────────────────────────────────\n";
                details += $"{log.Details ?? "Нет деталей"}\n";
                details += $"═══════════════════════════════════════\n";

                MessageBox.Show(details, $"Запись #{log.LogId}",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var filteredLogs = dgvLogs.Rows.Cast<DataGridViewRow>()
                    .Where(r => r.Cells["LogId"].Value != null)
                    .Select(r => new
                    {
                        LogId = r.Cells["LogId"].Value,
                        Пользователь = r.Cells["Пользователь"].Value,
                        Действие = r.Cells["Действие"].Value,
                        Детали = r.Cells["Детали"].Value,
                        Время = r.Cells["Время"].Value
                    }).ToList();

                if (filteredLogs.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта.", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var csv = "ID;Пользователь;Действие;Детали;Время\n";
                foreach (var log in filteredLogs)
                {
                    csv += $"{log.LogId};{log.Пользователь};{log.Действие};{log.Детали};{log.Время}\n";
                }

                var saveDialog = new SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv",
                    FileName = $"logs_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, csv, System.Text.Encoding.UTF8);
                    MessageBox.Show($"Журнал экспортирован в {saveDialog.FileName}\nЗаписей: {filteredLogs.Count}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvLogs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnViewDetails_Click(sender, e);
        }
    }
}