namespace ShopApp.WinForms
{
    partial class FormProducts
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

            // Создаём элементы
            panelHeader = new Panel();
            lblHeaderTitle = new Label();
            lblProductCount = new Label();

            panelToolbar = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();

            dgvProducts = new DataGridView();

            panelFooter = new Panel();
            lblInfo = new Label();

            panelHeader.SuspendLayout();
            panelToolbar.SuspendLayout();
            panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // ============================================
            // panelHeader - Заголовок
            // ============================================
            panelHeader.BackColor = Color.FromArgb(45, 100, 180);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Size = new Size(900, 60);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblProductCount);

            lblHeaderTitle.AutoSize = false;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 15);
            lblHeaderTitle.Size = new Size(400, 30);
            lblHeaderTitle.Text = "📦  Управление товарами";

            lblProductCount.AutoSize = false;
            lblProductCount.Font = new Font("Segoe UI", 10F);
            lblProductCount.ForeColor = Color.FromArgb(220, 230, 255);
            lblProductCount.Location = new Point(650, 18);
            lblProductCount.Size = new Size(230, 25);
            lblProductCount.TextAlign = ContentAlignment.MiddleRight;
            lblProductCount.Text = "Всего товаров: 0";

            // ============================================
            // panelToolbar - Панель инструментов
            // ============================================
            panelToolbar.BackColor = Color.FromArgb(245, 248, 252);
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Size = new Size(900, 60);
            panelToolbar.Controls.Add(btnAdd);
            panelToolbar.Controls.Add(btnEdit);
            panelToolbar.Controls.Add(btnDelete);
            panelToolbar.Controls.Add(btnRefresh);
            panelToolbar.Controls.Add(txtSearch);
            panelToolbar.Controls.Add(lblSearch);

            btnAdd.BackColor = Color.FromArgb(40, 167, 69);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 15);
            btnAdd.Size = new Size(110, 32);
            btnAdd.Text = "➕  Добавить";
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Click += btnAdd_Click_1;
            

            btnEdit.BackColor = Color.FromArgb(255, 193, 7);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.Black;
            btnEdit.Location = new Point(135, 15);
            btnEdit.Size = new Size(110, 32);
            btnEdit.Text = "✏️  Изменить";
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Click += btnEdit_Click_1;

            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(255, 15);
            btnDelete.Size = new Size(100, 32);
            btnDelete.Text = "🗑️  Удалить";
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Click += btnDelete_Click_1;

            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(365, 15);
            btnRefresh.Size = new Size(100, 32);
            btnRefresh.Text = "🔄  Обновить";
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click_1;

            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.ForeColor = Color.FromArgb(80, 80, 80);
            lblSearch.Location = new Point(580, 22);
            lblSearch.Text = "🔍  Поиск:";

            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(645, 18);
            txtSearch.Size = new Size(230, 25);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            // ============================================
            // dgvProducts - Таблица товаров
            // ============================================
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.ColumnHeadersHeight = 40;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.GridColor = Color.FromArgb(230, 230, 230);
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowTemplate.Height = 35;
            dgvProducts.Font = new Font("Segoe UI", 10F);
            dgvProducts.CellContentClick += dgvProducts_CellContentClick;

            // Стиль заголовков
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 100, 180);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Стиль строк
            dgvProducts.DefaultCellStyle.BackColor = Color.White;
            dgvProducts.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvProducts.DefaultCellStyle.Padding = new Padding(5);
            dgvProducts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Чередование строк
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // ============================================
            // panelFooter - Нижняя панель
            // ============================================
            panelFooter.BackColor = Color.FromArgb(245, 248, 252);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Size = new Size(900, 35);
            panelFooter.Controls.Add(lblInfo);

            lblInfo.AutoSize = false;
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfo.Location = new Point(15, 8);
            lblInfo.Size = new Size(870, 20);
            lblInfo.Text = "💡  Выберите товар и нажмите кнопку для выполнения действия";

            // ============================================
            // FormProducts
            // ============================================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(dgvProducts);
            Controls.Add(panelFooter);
            Controls.Add(panelToolbar);
            Controls.Add(panelHeader);
            MinimumSize = new Size(800, 500);
            Name = "FormProducts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Товары";
            BackColor = Color.White;

            panelHeader.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblProductCount;
        private Panel panelToolbar;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private TextBox txtSearch;
        private Label lblSearch;
        private DataGridView dgvProducts;
        private Panel panelFooter;
        private Label lblInfo;
    }
}