namespace ShopApp.WinForms
{
    partial class FormUsers
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            panelHeader = new Panel();
            lblHeaderTitle = new Label();
            lblUserCount = new Label();

            panelToolbar = new Panel();
            btnToggleActive = new Button();
            btnAssignRole = new Button();
            btnDeleteUser = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            cmbRoleFilter = new ComboBox();
            lblRoleFilter = new Label();

            dgvUsers = new DataGridView();

            panelFooter = new Panel();
            lblStatus = new Label();
            lblInfo = new Label();

            panelHeader.SuspendLayout();
            panelToolbar.SuspendLayout();
            panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // ============================================
            // panelHeader - Заголовок
            // ============================================
            panelHeader.BackColor = Color.FromArgb(45, 100, 180);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Size = new Size(1100, 60);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblUserCount);

            lblHeaderTitle.AutoSize = false;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 15);
            lblHeaderTitle.Size = new Size(400, 30);
            lblHeaderTitle.Text = "👥  Управление пользователями";

            lblUserCount.AutoSize = false;
            lblUserCount.Font = new Font("Segoe UI", 10F);
            lblUserCount.ForeColor = Color.FromArgb(220, 230, 255);
            lblUserCount.Location = new Point(850, 18);
            lblUserCount.Size = new Size(230, 25);
            lblUserCount.TextAlign = ContentAlignment.MiddleRight;
            lblUserCount.Text = "Всего пользователей: 0";

            // ============================================
            // panelToolbar - Панель инструментов
            // ============================================
            panelToolbar.BackColor = Color.FromArgb(245, 248, 252);
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Size = new Size(1100, 60);
            panelToolbar.Controls.Add(btnToggleActive);
            panelToolbar.Controls.Add(btnAssignRole);
            panelToolbar.Controls.Add(btnDeleteUser);
            panelToolbar.Controls.Add(btnRefresh);
            panelToolbar.Controls.Add(txtSearch);
            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(cmbRoleFilter);
            panelToolbar.Controls.Add(lblRoleFilter);

            // btnToggleActive
            btnToggleActive.BackColor = Color.FromArgb(0, 123, 255);
            btnToggleActive.FlatAppearance.BorderSize = 0;
            btnToggleActive.FlatStyle = FlatStyle.Flat;
            btnToggleActive.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnToggleActive.ForeColor = Color.White;
            btnToggleActive.Location = new Point(15, 15);
            btnToggleActive.Size = new Size(160, 32);
            btnToggleActive.Text = "🔒  Заблокировать/Разблокировать";
            btnToggleActive.Cursor = Cursors.Hand;
            btnToggleActive.Click += btnToggleActive_Click;


            // btnAssignRole
            btnAssignRole.BackColor = Color.FromArgb(108, 90, 200);
            btnAssignRole.FlatAppearance.BorderSize = 0;
            btnAssignRole.FlatStyle = FlatStyle.Flat;
            btnAssignRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAssignRole.ForeColor = Color.White;
            btnAssignRole.Location = new Point(185, 15);
            btnAssignRole.Size = new Size(130, 32);
            btnAssignRole.Text = "🔑  Назначить роль";
            btnAssignRole.Cursor = Cursors.Hand;
            btnAssignRole.Click += btnAssignRole_Click;


            // btnDeleteUser
            btnDeleteUser.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteUser.FlatAppearance.BorderSize = 0;
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Location = new Point(325, 15);
            btnDeleteUser.Size = new Size(120, 32);
            btnDeleteUser.Text = "🗑️  Удалить";
            btnDeleteUser.Cursor = Cursors.Hand;
            btnDeleteUser.Click += btnDeleteUser_Click;


            // btnRefresh
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(455, 15);
            btnRefresh.Size = new Size(100, 32);
            btnRefresh.Text = "🔄  Обновить";
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click;


            // lblRoleFilter
            lblRoleFilter.AutoSize = true;
            lblRoleFilter.Font = new Font("Segoe UI", 9F);
            lblRoleFilter.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoleFilter.Location = new Point(620, 22);
            lblRoleFilter.Text = "  Роль:";

            // cmbRoleFilter
            cmbRoleFilter.Font = new Font("Segoe UI", 9F);
            cmbRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoleFilter.Location = new Point(665, 18);
            cmbRoleFilter.Size = new Size(150, 25);
            cmbRoleFilter.SelectedIndexChanged += cmbRoleFilter_SelectedIndexChanged;

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.ForeColor = Color.FromArgb(80, 80, 80);
            lblSearch.Location = new Point(830, 22);
            lblSearch.Text = "🔍  Поиск:";

            // txtSearch
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(885, 18);
            txtSearch.Size = new Size(200, 25);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // ============================================
            // dgvUsers - Таблица пользователей
            // ============================================
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;  // ✅ Правильно!
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(230, 230, 230);
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.RowTemplate.Height = 35;
            dgvUsers.Font = new Font("Segoe UI", 10F);
            dgvUsers.CellDoubleClick += dgvUsers_CellDoubleClick;

            // Стиль заголовков
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 100, 180);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUsers.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Стиль строк
            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvUsers.DefaultCellStyle.Padding = new Padding(5);
            dgvUsers.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Чередование строк
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // ============================================
            // panelFooter - Нижняя панель
            // ============================================
            panelFooter.BackColor = Color.FromArgb(245, 248, 252);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Size = new Size(1100, 35);
            panelFooter.Controls.Add(lblStatus);
            panelFooter.Controls.Add(lblInfo);

            lblStatus.AutoSize = false;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            lblStatus.Location = new Point(15, 8);
            lblStatus.Size = new Size(700, 20);
            lblStatus.Text = "💡  Выберите пользователя и нажмите кнопку для выполнения действия";

            lblInfo.AutoSize = false;
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfo.Location = new Point(720, 8);
            lblInfo.Size = new Size(365, 20);
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            lblInfo.Text = "Двойной клик для просмотра деталей";

            // ============================================
            // FormUsers
            // ============================================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            Controls.Add(dgvUsers);
            Controls.Add(panelFooter);
            Controls.Add(panelToolbar);
            Controls.Add(panelHeader);
            MinimumSize = new Size(900, 550);
            Name = "FormUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление пользователями";
            BackColor = Color.White;

            panelHeader.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblUserCount;
        private Panel panelToolbar;
        private Button btnToggleActive;
        private Button btnAssignRole;
        private Button btnDeleteUser;
        private Button btnRefresh;
        private TextBox txtSearch;
        private Label lblSearch;
        private ComboBox cmbRoleFilter;
        private Label lblRoleFilter;
        private DataGridView dgvUsers;
        private Panel panelFooter;
        private Label lblStatus;
        private Label lblInfo;
    }
}