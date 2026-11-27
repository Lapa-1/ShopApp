using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ShopApp.WinForms
{
    public partial class FormStatusSelect : Form
    {
        public string SelectedStatus { get; private set; } = string.Empty;
        private string _currentStatus;
        private Button? _selectedButton;
        private readonly List<Button> _statusButtons = new();

        public FormStatusSelect(string currentStatus = "новый")
        {
            InitializeComponent();
            _currentStatus = currentStatus;

            // Показываем текущий статус
            lblCurrentStatus.Text = currentStatus;

            // Собираем все кнопки статусов
            _statusButtons.AddRange(new Button[] { btnNew, btnPaid, btnShipped, btnCompleted, btnCancelled });

            // Выделяем текущий статус
            HighlightCurrentStatus();

            this.Load += FormStatusSelect_Load;
        }

        private void FormStatusSelect_Load(object sender, EventArgs e)
        {
            // Подсвечиваем кнопки при наведении
            foreach (var btn in _statusButtons)
            {
                btn.MouseEnter += Btn_MouseEnter;
                btn.MouseLeave += Btn_MouseLeave;
            }
        }

        private void HighlightCurrentStatus()
        {
            foreach (var btn in _statusButtons)
            {
                if (btn.Tag?.ToString()?.ToLower() == _currentStatus.ToLower())
                {
                    // Подсветка текущего статуса рамкой
                    btn.FlatAppearance.BorderSize = 3;
                    btn.FlatAppearance.BorderColor = Color.White;
                }
                else
                {
                    btn.FlatAppearance.BorderSize = 0;
                }
            }
        }

        private void Btn_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 3;
                btn.FlatAppearance.BorderColor = Color.White;
            }
        }

        private void Btn_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                // Возвращаем рамку только для текущего статуса
                if (btn.Tag?.ToString()?.ToLower() == _currentStatus.ToLower())
                {
                    btn.FlatAppearance.BorderSize = 3;
                    btn.FlatAppearance.BorderColor = Color.White;
                }
                else
                {
                    btn.FlatAppearance.BorderSize = 0;
                }
            }
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                // Сбрасываем выделение со всех кнопок
                foreach (var b in _statusButtons)
                {
                    b.FlatAppearance.BorderSize = 0;
                }

                // Выделяем выбранную кнопку
                btn.FlatAppearance.BorderSize = 3;
                btn.FlatAppearance.BorderColor = Color.FromArgb(45, 100, 180);
                _selectedButton = btn;

                // Сохраняем выбранный статус
                SelectedStatus = btn.Tag?.ToString() ?? string.Empty;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SelectedStatus))
            {
                // Если ничего не выбрано, берём текущий статус
                SelectedStatus = _currentStatus;
            }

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