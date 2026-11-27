namespace ShopApp.WinForms
{
    partial class FormRoles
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
            lblRoleCount = new Label();

            panelToolbar = new Panel();
            btnAddRole = new Button();
            btnEditRole = new Button();
            btnDeleteRole = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();

            dgvRoles = new DataGridView();

            panelFooter = new Panel();
            lblStatus = new Label();
            lblInfo = new Label();

            panelHeader.SuspendLayout();
            panelToolbar.SuspendLayout();
            panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            SuspendLayout();

            // ============================================
            // panelHeader - Заголовок
            // ============================================
            panelHeader.BackColor = Color.FromArgb(108, 90, 200);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Size = new Size(800, 60);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblRoleCount);

            lblHeaderTitle.AutoSize = false;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 15);
            lblHeaderTitle.Size = new Size(400, 30);
            lblHeaderTitle.Text = "🔑  Управление ролями";

            lblRoleCount.AutoSize = false;
            lblRoleCount.Font = new Font("Segoe UI", 10F);
            lblRoleCount.ForeColor = Color.FromArgb(220, 210, 255);
            lblRoleCount.Location = new Point(550, 18);
            lblRoleCount.Size = new Size(230, 25);
            lblRoleCount.TextAlign = ContentAlignment.MiddleRight;
            lblRoleCount.Text = "Всего ролей: 0";

            // ============================================
            // panelToolbar - Панель инструментов
            // ============================================
            panelToolbar.BackColor = Color.FromArgb(248, 245, 252);
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Size = new Size(800, 60);
            panelToolbar.Controls.Add(btnAddRole);
            panelToolbar.Controls.Add(btnEditRole);
            panelToolbar.Controls.Add(btnDeleteRole);
            panelToolbar.Controls.Add(btnRefresh);
            panelToolbar.Controls.Add(txtSearch);
            panelToolbar.Controls.Add(lblSearch);

            // btnAddRole
            btnAddRole.BackColor = Color.FromArgb(40, 167, 69);
            btnAddRole.FlatAppearance.BorderSize = 0;
            btnAddRole.FlatStyle = FlatStyle.Flat;
            btnAddRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddRole.ForeColor = Color.White;
            btnAddRole.Location = new Point(15, 15);
            btnAddRole.Size = new Size(140, 32);
            btnAddRole.Text = "➕  Добавить роль";
            btnAddRole.Cursor = Cursors.Hand;
            btnAddRole.Click += btnAddRole_Click;

            // btnEditRole
            btnEditRole.BackColor = Color.FromArgb(255, 193, 7);
            btnEditRole.FlatAppearance.BorderSize = 0;
            btnEditRole.FlatStyle = FlatStyle.Flat;
            btnEditRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditRole.ForeColor = Color.Black;
            btnEditRole.Location = new Point(165, 15);
            btnEditRole.Size = new Size(130, 32);
            btnEditRole.Text = "✏️  Изменить";
            btnEditRole.Cursor = Cursors.Hand;
            btnEditRole.Click += btnEditRole_Click;

            // btnDeleteRole
            btnDeleteRole.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteRole.FlatAppearance.BorderSize = 0;
            btnDeleteRole.FlatStyle = FlatStyle.Flat;
            btnDeleteRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteRole.ForeColor = Color.White;
            btnDeleteRole.Location = new Point(305, 15);
            btnDeleteRole.Size = new Size(110, 32);
            btnDeleteRole.Text = "🗑️  Удалить";
            btnDeleteRole.Cursor = Cursors.Hand;
            btnDeleteRole.Click += btnDeleteRole_Click;

            // btnRefresh
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(425, 15);
            btnRefresh.Size = new Size(100, 32);
            btnRefresh.Text = "🔄  Обновить";
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click;

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.ForeColor = Color.FromArgb(80, 80, 80);
            lblSearch.Location = new Point(580, 22);
            lblSearch.Text = "  Поиск:";

            // txtSearch
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(635, 18);
            txtSearch.Size = new Size(150, 25);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // ============================================
            // dgvRoles - Таблица ролей
            // ============================================
            dgvRoles.BackgroundColor = Color.White;
            dgvRoles.BorderStyle = BorderStyle.None;
            dgvRoles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRoles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRoles.ColumnHeadersHeight = 40;
            dgvRoles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRoles.Dock = DockStyle.Fill;
            dgvRoles.EnableHeadersVisualStyles = false;
            dgvRoles.GridColor = Color.FromArgb(230, 230, 230);
            dgvRoles.RowHeadersVisible = false;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.MultiSelect = false;
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.ReadOnly = true;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.RowTemplate.Height = 35;
            dgvRoles.Font = new Font("Segoe UI", 10F);
            dgvRoles.CellDoubleClick += dgvRoles_CellDoubleClick;

            // Стиль заголовков
            dgvRoles.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(108, 90, 200);
            dgvRoles.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRoles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvRoles.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRoles.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Стиль строк
            dgvRoles.DefaultCellStyle.BackColor = Color.White;
            dgvRoles.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvRoles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 235, 255);
            dgvRoles.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvRoles.DefaultCellStyle.Padding = new Padding(5);
            dgvRoles.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Чередование строк
            dgvRoles.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 252);

            // ============================================
            // panelFooter - Нижняя панель
            // ============================================
            panelFooter.BackColor = Color.FromArgb(248, 245, 252);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Size = new Size(800, 35);
            panelFooter.Controls.Add(lblStatus);
            panelFooter.Controls.Add(lblInfo);

            lblStatus.AutoSize = false;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            lblStatus.Location = new Point(15, 8);
            lblStatus.Size = new Size(500, 20);
            lblStatus.Text = "💡  Выберите роль и нажмите кнопку для выполнения действия";

            lblInfo.AutoSize = false;
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfo.Location = new Point(515, 8);
            lblInfo.Size = new Size(270, 20);
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            lblInfo.Text = "Двойной клик для просмотра деталей";

            // ============================================
            // FormRoles
            // ============================================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(dgvRoles);
            Controls.Add(panelFooter);
            Controls.Add(panelToolbar);
            Controls.Add(panelHeader);
            MinimumSize = new Size(700, 450);
            Name = "FormRoles";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление ролями";
            BackColor = Color.White;

            panelHeader.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblRoleCount;
        private Panel panelToolbar;
        private Button btnAddRole;
        private Button btnEditRole;
        private Button btnDeleteRole;
        private Button btnRefresh;
        private TextBox txtSearch;
        private Label lblSearch;
        private DataGridView dgvRoles;
        private Panel panelFooter;
        private Label lblStatus;
        private Label lblInfo;
    }
}