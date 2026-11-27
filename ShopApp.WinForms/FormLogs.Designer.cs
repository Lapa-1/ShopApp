namespace ShopApp.WinForms
{
    partial class FormLogs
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            lblHeaderTitle = new Label();
            lblLogCount = new Label();
            panelFilters = new Panel();
            groupDate = new GroupBox();
            lblDateFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblDateTo = new Label();
            dtpTo = new DateTimePicker();
            groupUser = new GroupBox();
            lblUserFilter = new Label();
            cmbUserFilter = new ComboBox();
            groupAction = new GroupBox();
            lblActionFilter = new Label();
            txtActionFilter = new TextBox();
            panelFilterButtons = new Panel();
            btnApplyFilter = new Button();
            btnClearFilter = new Button();
            dgvLogs = new DataGridView();
            panelFooter = new Panel();
            lblCount = new Label();
            lblInfo = new Label();
            btnRefresh = new Button();
            btnViewDetails = new Button();
            btnExport = new Button();
            btnClose = new Button();
            panelHeader.SuspendLayout();
            panelFilters.SuspendLayout();
            groupDate.SuspendLayout();
            groupUser.SuspendLayout();
            groupAction.SuspendLayout();
            panelFilterButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(45, 100, 180);
            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblLogCount);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1118, 60);
            panelHeader.TabIndex = 3;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 15);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(400, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "📝  Журнал действий";
            // 
            // lblLogCount
            // 
            lblLogCount.Font = new Font("Segoe UI", 10F);
            lblLogCount.ForeColor = Color.FromArgb(220, 230, 255);
            lblLogCount.Location = new Point(850, 18);
            lblLogCount.Name = "lblLogCount";
            lblLogCount.Size = new Size(230, 25);
            lblLogCount.TabIndex = 1;
            lblLogCount.Text = "Всего записей: 0";
            lblLogCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.FromArgb(245, 248, 252);
            panelFilters.Controls.Add(groupDate);
            panelFilters.Controls.Add(groupUser);
            panelFilters.Controls.Add(groupAction);
            panelFilters.Controls.Add(panelFilterButtons);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 60);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1118, 120);
            panelFilters.TabIndex = 2;
            // 
            // groupDate
            // 
            groupDate.Controls.Add(lblDateFrom);
            groupDate.Controls.Add(dtpFrom);
            groupDate.Controls.Add(lblDateTo);
            groupDate.Controls.Add(dtpTo);
            groupDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupDate.ForeColor = Color.FromArgb(45, 100, 180);
            groupDate.Location = new Point(15, 10);
            groupDate.Name = "groupDate";
            groupDate.Size = new Size(420, 100);
            groupDate.TabIndex = 0;
            groupDate.TabStop = false;
            groupDate.Text = "📅  Период";
            // 
            // lblDateFrom
            // 
            lblDateFrom.AutoSize = true;
            lblDateFrom.Font = new Font("Segoe UI", 9F);
            lblDateFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblDateFrom.Location = new Point(15, 30);
            lblDateFrom.Name = "lblDateFrom";
            lblDateFrom.Size = new Size(47, 15);
            lblDateFrom.TabIndex = 0;
            lblDateFrom.Text = "С даты:";
            // 
            // dtpFrom
            // 
            dtpFrom.Font = new Font("Segoe UI", 10F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(80, 27);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(140, 25);
            dtpFrom.TabIndex = 1;
            // 
            // lblDateTo
            // 
            lblDateTo.AutoSize = true;
            lblDateTo.Font = new Font("Segoe UI", 9F);
            lblDateTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblDateTo.Location = new Point(235, 30);
            lblDateTo.Name = "lblDateTo";
            lblDateTo.Size = new Size(52, 15);
            lblDateTo.TabIndex = 2;
            lblDateTo.Text = "По дату:";
            // 
            // dtpTo
            // 
            dtpTo.Font = new Font("Segoe UI", 10F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(295, 27);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(110, 25);
            dtpTo.TabIndex = 3;
            // 
            // groupUser
            // 
            groupUser.Controls.Add(lblUserFilter);
            groupUser.Controls.Add(cmbUserFilter);
            groupUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupUser.ForeColor = Color.FromArgb(45, 100, 180);
            groupUser.Location = new Point(450, 10);
            groupUser.Name = "groupUser";
            groupUser.Size = new Size(320, 100);
            groupUser.TabIndex = 1;
            groupUser.TabStop = false;
            groupUser.Text = "👤  Пользователь";
            // 
            // lblUserFilter
            // 
            lblUserFilter.AutoSize = true;
            lblUserFilter.Font = new Font("Segoe UI", 9F);
            lblUserFilter.ForeColor = Color.FromArgb(80, 80, 80);
            lblUserFilter.Location = new Point(15, 30);
            lblUserFilter.Name = "lblUserFilter";
            lblUserFilter.Size = new Size(64, 15);
            lblUserFilter.TabIndex = 0;
            lblUserFilter.Text = "Выберите:";
            // 
            // cmbUserFilter
            // 
            cmbUserFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserFilter.FlatStyle = FlatStyle.Flat;
            cmbUserFilter.Font = new Font("Segoe UI", 10F);
            cmbUserFilter.Location = new Point(15, 55);
            cmbUserFilter.Name = "cmbUserFilter";
            cmbUserFilter.Size = new Size(290, 25);
            cmbUserFilter.TabIndex = 1;
            // 
            // groupAction
            // 
            groupAction.Controls.Add(lblActionFilter);
            groupAction.Controls.Add(txtActionFilter);
            groupAction.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupAction.ForeColor = Color.FromArgb(45, 100, 180);
            groupAction.Location = new Point(785, 10);
            groupAction.Name = "groupAction";
            groupAction.Size = new Size(300, 100);
            groupAction.TabIndex = 2;
            groupAction.TabStop = false;
            groupAction.Text = "🔍  Действие";
            // 
            // lblActionFilter
            // 
            lblActionFilter.AutoSize = true;
            lblActionFilter.Font = new Font("Segoe UI", 9F);
            lblActionFilter.ForeColor = Color.FromArgb(80, 80, 80);
            lblActionFilter.Location = new Point(15, 30);
            lblActionFilter.Name = "lblActionFilter";
            lblActionFilter.Size = new Size(119, 15);
            lblActionFilter.TabIndex = 0;
            lblActionFilter.Text = "Поиск по названию:";
            // 
            // txtActionFilter
            // 
            txtActionFilter.BorderStyle = BorderStyle.FixedSingle;
            txtActionFilter.Font = new Font("Segoe UI", 10F);
            txtActionFilter.Location = new Point(15, 55);
            txtActionFilter.Name = "txtActionFilter";
            txtActionFilter.Size = new Size(270, 25);
            txtActionFilter.TabIndex = 1;
            // 
            // panelFilterButtons
            // 
            panelFilterButtons.BackColor = Color.Transparent;
            panelFilterButtons.Controls.Add(btnApplyFilter);
            panelFilterButtons.Controls.Add(btnClearFilter);
            panelFilterButtons.Location = new Point(15, 115);
            panelFilterButtons.Name = "panelFilterButtons";
            panelFilterButtons.Size = new Size(1070, 0);
            panelFilterButtons.TabIndex = 3;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.BackColor = Color.FromArgb(40, 167, 69);
            btnApplyFilter.Cursor = Cursors.Hand;
            btnApplyFilter.FlatAppearance.BorderSize = 0;
            btnApplyFilter.FlatStyle = FlatStyle.Flat;
            btnApplyFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnApplyFilter.ForeColor = Color.White;
            btnApplyFilter.Location = new Point(0, 0);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(120, 30);
            btnApplyFilter.TabIndex = 0;
            btnApplyFilter.Text = "✅  Применить";
            btnApplyFilter.UseVisualStyleBackColor = false;
            btnApplyFilter.Visible = false;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.BackColor = Color.FromArgb(108, 117, 125);
            btnClearFilter.Cursor = Cursors.Hand;
            btnClearFilter.FlatAppearance.BorderSize = 0;
            btnClearFilter.FlatStyle = FlatStyle.Flat;
            btnClearFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearFilter.ForeColor = Color.White;
            btnClearFilter.Location = new Point(130, 0);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(120, 30);
            btnClearFilter.TabIndex = 1;
            btnClearFilter.Text = "🔄  Сбросить";
            btnClearFilter.UseVisualStyleBackColor = false;
            btnClearFilter.Visible = false;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // dgvLogs
            // 
            dgvLogs.AllowUserToAddRows = false;
            dgvLogs.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvLogs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLogs.BackgroundColor = Color.White;
            dgvLogs.BorderStyle = BorderStyle.None;
            dgvLogs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLogs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(45, 100, 180);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(5);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLogs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLogs.ColumnHeadersHeight = 40;
            dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(5);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLogs.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLogs.Dock = DockStyle.Fill;
            dgvLogs.EnableHeadersVisualStyles = false;
            dgvLogs.Font = new Font("Segoe UI", 10F);
            dgvLogs.GridColor = Color.FromArgb(230, 230, 230);
            dgvLogs.Location = new Point(0, 180);
            dgvLogs.MultiSelect = false;
            dgvLogs.Name = "dgvLogs";
            dgvLogs.ReadOnly = true;
            dgvLogs.RowHeadersVisible = false;
            dgvLogs.RowTemplate.Height = 35;
            dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLogs.Size = new Size(1118, 410);
            dgvLogs.TabIndex = 0;
            dgvLogs.CellDoubleClick += dgvLogs_CellDoubleClick;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(245, 248, 252);
            panelFooter.Controls.Add(lblCount);
            panelFooter.Controls.Add(lblInfo);
            panelFooter.Controls.Add(btnRefresh);
            panelFooter.Controls.Add(btnViewDetails);
            panelFooter.Controls.Add(btnExport);
            panelFooter.Controls.Add(btnClose);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 590);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1118, 60);
            panelFooter.TabIndex = 1;
            // 
            // lblCount
            // 
            lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(45, 100, 180);
            lblCount.Location = new Point(15, 8);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(300, 20);
            lblCount.TabIndex = 0;
            lblCount.Text = "Записей: 0";
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfo.Location = new Point(15, 30);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(500, 20);
            lblInfo.TabIndex = 1;
            lblInfo.Text = "💡  Двойной клик по записи для просмотра деталей";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(620, 15);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 32);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "🔄  Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.FromArgb(0, 123, 255);
            btnViewDetails.Cursor = Cursors.Hand;
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(740, 15);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(140, 32);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "👁  Просмотр деталей";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(40, 167, 69);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(890, 15);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(110, 32);
            btnExport.TabIndex = 4;
            btnExport.Text = "📥  Экспорт CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.ForeColor = Color.FromArgb(80, 80, 80);
            btnClose.Location = new Point(1010, 15);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(87, 32);
            btnClose.TabIndex = 5;
            btnClose.Text = "✖  Закрыть";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // FormLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1118, 650);
            Controls.Add(dgvLogs);
            Controls.Add(panelFooter);
            Controls.Add(panelFilters);
            Controls.Add(panelHeader);
            MinimumSize = new Size(900, 550);
            Name = "FormLogs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Журнал действий";
            panelHeader.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            groupDate.ResumeLayout(false);
            groupDate.PerformLayout();
            groupUser.ResumeLayout(false);
            groupUser.PerformLayout();
            groupAction.ResumeLayout(false);
            groupAction.PerformLayout();
            panelFilterButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblLogCount;
        private Panel panelFilters;
        private GroupBox groupDate;
        private Label lblDateFrom;
        private DateTimePicker dtpFrom;
        private Label lblDateTo;
        private DateTimePicker dtpTo;
        private GroupBox groupUser;
        private Label lblUserFilter;
        private ComboBox cmbUserFilter;
        private GroupBox groupAction;
        private Label lblActionFilter;
        private TextBox txtActionFilter;
        private Panel panelFilterButtons;
        private Button btnApplyFilter;
        private Button btnClearFilter;
        private DataGridView dgvLogs;
        private Panel panelFooter;
        private Label lblCount;
        private Label lblInfo;
        private Button btnRefresh;
        private Button btnViewDetails;
        private Button btnExport;
        private Button btnClose;
    }
}