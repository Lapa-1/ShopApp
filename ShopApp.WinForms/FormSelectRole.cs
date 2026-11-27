using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ShopApp.Core.Models;

namespace ShopApp.WinForms
{
    public partial class FormSelectRole : Form
    {
        public int SelectedRoleId { get; private set; }
        private readonly List<Role> _roles;
        private readonly List<string> _currentRoles;

        public FormSelectRole(List<Role> roles, List<string> currentRoles)
        {
            InitializeComponent();
            _roles = roles ?? new List<Role>();
            _currentRoles = currentRoles ?? new List<string>();

            // Показываем текущую роль
            if (_currentRoles.Any())
            {
                lblCurrentRole.Text = string.Join(", ", _currentRoles);
            }
            else
            {
                lblCurrentRole.Text = "— (роль не назначена)";
            }

            this.Load += FormSelectRole_Load;
        }

        private void FormSelectRole_Load(object sender, EventArgs e)
        {
            LoadRoles();
        }

        private void LoadRoles()
        {
            cmbRole.Items.Clear();

            if (_roles.Count == 0)
            {
                MessageBox.Show("В системе нет доступных ролей.\nСначала создайте роли в разделе 'Администрирование → Роли'.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnOk.Enabled = false;
                return;
            }

            // Добавляем все роли в ComboBox
            foreach (var role in _roles)
            {
                cmbRole.Items.Add(role);
            }

            // Настраиваем отображение
            cmbRole.DisplayMember = "RoleName";
            cmbRole.ValueMember = "RoleId";

            // Выбираем текущую роль если есть
            if (_currentRoles.Any())
            {
                var currentRole = _roles.FirstOrDefault(r => r.RoleName == _currentRoles.First());
                if (currentRole != null)
                {
                    cmbRole.SelectedItem = currentRole;
                }
                else
                {
                    cmbRole.SelectedIndex = 0;
                }
            }
            else
            {
                cmbRole.SelectedIndex = 0;
            }
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRole.SelectedItem is Role selectedRole)
            {
                SelectedRoleId = selectedRole.RoleId;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите роль.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRole = cmbRole.SelectedItem as Role;
            if (selectedRole == null)
            {
                MessageBox.Show("Ошибка получения выбранной роли.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверяем что выбрана другая роль
            if (_currentRoles.Contains(selectedRole.RoleName))
            {
                var result = MessageBox.Show(
                    $"Пользователь уже имеет роль '{selectedRole.RoleName}'.\nНазначить эту же роль снова?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            SelectedRoleId = selectedRole.RoleId;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}