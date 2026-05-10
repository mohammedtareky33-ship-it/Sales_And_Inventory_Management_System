namespace smallInventory.Invoices
{
    partial class ShowAllInvoicesScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.InvoiceId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalPurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalSalePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrevInvoiceId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedByUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showAllInvoiceInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.cbPageNum = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.gbCheckFilters = new System.Windows.Forms.GroupBox();
            this.cbEnabledByInvoiceId = new System.Windows.Forms.CheckBox();
            this.cbEnabledDateTimeFilter = new System.Windows.Forms.CheckBox();
            this.cbEnablePrevFilter = new System.Windows.Forms.CheckBox();
            this.cbEnableUserFilter = new System.Windows.Forms.CheckBox();
            this.cbEnabledTypesFilter = new System.Windows.Forms.CheckBox();
            this.gbFilters = new System.Windows.Forms.GroupBox();
            this.gbInvoiceIdFilter = new System.Windows.Forms.GroupBox();
            this.txtInvoiceId = new System.Windows.Forms.TextBox();
            this.gbDateTimeFilter = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.gbPrevFilter = new System.Windows.Forms.GroupBox();
            this.txtPrevInvoiceId = new System.Windows.Forms.TextBox();
            this.rbPrevId = new System.Windows.Forms.RadioButton();
            this.rbNonePrevInvoice = new System.Windows.Forms.RadioButton();
            this.gbUserIdFilter = new System.Windows.Forms.GroupBox();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.gbInvoiceTypes = new System.Windows.Forms.GroupBox();
            this.cbExpenses = new System.Windows.Forms.CheckBox();
            this.cbReturnSale = new System.Windows.Forms.CheckBox();
            this.cbReturnPurchase = new System.Windows.Forms.CheckBox();
            this.cbSale = new System.Windows.Forms.CheckBox();
            this.cbPurchase = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.gbCheckFilters.SuspendLayout();
            this.gbFilters.SuspendLayout();
            this.gbInvoiceIdFilter.SuspendLayout();
            this.gbDateTimeFilter.SuspendLayout();
            this.gbPrevFilter.SuspendLayout();
            this.gbUserIdFilter.SuspendLayout();
            this.gbInvoiceTypes.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.InvoiceId,
            this.TypeName,
            this.TotalPurchasePrice,
            this.TotalSalePrice,
            this.InvoiceDateTime,
            this.PrevInvoiceId,
            this.CreatedByUsername});
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.Location = new System.Drawing.Point(12, 265);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.Size = new System.Drawing.Size(1135, 306);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView1_CellContentClick);
            // 
            // InvoiceId
            // 
            this.InvoiceId.HeaderText = "Invoice Id";
            this.InvoiceId.MinimumWidth = 6;
            this.InvoiceId.Name = "InvoiceId";
            this.InvoiceId.ReadOnly = true;
            this.InvoiceId.Width = 125;
            // 
            // TypeName
            // 
            this.TypeName.HeaderText = "Type Name";
            this.TypeName.MinimumWidth = 6;
            this.TypeName.Name = "TypeName";
            this.TypeName.ReadOnly = true;
            this.TypeName.Width = 125;
            // 
            // TotalPurchasePrice
            // 
            this.TotalPurchasePrice.HeaderText = "Total Purchase Price";
            this.TotalPurchasePrice.MinimumWidth = 6;
            this.TotalPurchasePrice.Name = "TotalPurchasePrice";
            this.TotalPurchasePrice.ReadOnly = true;
            this.TotalPurchasePrice.Width = 170;
            // 
            // TotalSalePrice
            // 
            this.TotalSalePrice.HeaderText = "Total Sale Price";
            this.TotalSalePrice.MinimumWidth = 6;
            this.TotalSalePrice.Name = "TotalSalePrice";
            this.TotalSalePrice.ReadOnly = true;
            this.TotalSalePrice.Width = 170;
            // 
            // InvoiceDateTime
            // 
            this.InvoiceDateTime.HeaderText = "Invoice Date Time";
            this.InvoiceDateTime.MinimumWidth = 6;
            this.InvoiceDateTime.Name = "InvoiceDateTime";
            this.InvoiceDateTime.ReadOnly = true;
            this.InvoiceDateTime.Width = 170;
            // 
            // PrevInvoiceId
            // 
            this.PrevInvoiceId.HeaderText = "Prev Invoice Id";
            this.PrevInvoiceId.MinimumWidth = 6;
            this.PrevInvoiceId.Name = "PrevInvoiceId";
            this.PrevInvoiceId.ReadOnly = true;
            this.PrevInvoiceId.Width = 140;
            // 
            // CreatedByUsername
            // 
            this.CreatedByUsername.HeaderText = "Created By Username";
            this.CreatedByUsername.MinimumWidth = 6;
            this.CreatedByUsername.Name = "CreatedByUsername";
            this.CreatedByUsername.ReadOnly = true;
            this.CreatedByUsername.Width = 170;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showAllInvoiceInfoToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(218, 28);
            // 
            // showAllInvoiceInfoToolStripMenuItem
            // 
            this.showAllInvoiceInfoToolStripMenuItem.Name = "showAllInvoiceInfoToolStripMenuItem";
            this.showAllInvoiceInfoToolStripMenuItem.Size = new System.Drawing.Size(217, 24);
            this.showAllInvoiceInfoToolStripMenuItem.Text = "Show All Invoice Info";
            this.showAllInvoiceInfoToolStripMenuItem.Click += new System.EventHandler(this.ShowAllInvoiceInfoToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 215);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Page Num:";
            // 
            // cbPageNum
            // 
            this.cbPageNum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPageNum.FormattingEnabled = true;
            this.cbPageNum.Items.AddRange(new object[] {
            "1"});
            this.cbPageNum.Location = new System.Drawing.Point(128, 212);
            this.cbPageNum.Name = "cbPageNum";
            this.cbPageNum.Size = new System.Drawing.Size(121, 24);
            this.cbPageNum.TabIndex = 2;
            this.cbPageNum.SelectedIndexChanged += new System.EventHandler(this.CbPageNum_SelectedIndexChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(683, 190);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // gbCheckFilters
            // 
            this.gbCheckFilters.Controls.Add(this.cbEnabledByInvoiceId);
            this.gbCheckFilters.Controls.Add(this.cbEnabledDateTimeFilter);
            this.gbCheckFilters.Controls.Add(this.cbEnablePrevFilter);
            this.gbCheckFilters.Controls.Add(this.cbEnableUserFilter);
            this.gbCheckFilters.Controls.Add(this.cbEnabledTypesFilter);
            this.gbCheckFilters.Location = new System.Drawing.Point(12, 24);
            this.gbCheckFilters.Name = "gbCheckFilters";
            this.gbCheckFilters.Size = new System.Drawing.Size(193, 182);
            this.gbCheckFilters.TabIndex = 4;
            this.gbCheckFilters.TabStop = false;
            this.gbCheckFilters.Text = "Check Filters";
            // 
            // cbEnabledByInvoiceId
            // 
            this.cbEnabledByInvoiceId.AutoSize = true;
            this.cbEnabledByInvoiceId.Location = new System.Drawing.Point(30, 28);
            this.cbEnabledByInvoiceId.Name = "cbEnabledByInvoiceId";
            this.cbEnabledByInvoiceId.Size = new System.Drawing.Size(110, 21);
            this.cbEnabledByInvoiceId.TabIndex = 4;
            this.cbEnabledByInvoiceId.Text = "By Invoice Id";
            this.cbEnabledByInvoiceId.UseVisualStyleBackColor = true;
            this.cbEnabledByInvoiceId.CheckedChanged += new System.EventHandler(this.CbEnabledByInvoiceId_CheckedChanged);
            // 
            // cbEnabledDateTimeFilter
            // 
            this.cbEnabledDateTimeFilter.AutoSize = true;
            this.cbEnabledDateTimeFilter.Location = new System.Drawing.Point(30, 135);
            this.cbEnabledDateTimeFilter.Name = "cbEnabledDateTimeFilter";
            this.cbEnabledDateTimeFilter.Size = new System.Drawing.Size(112, 21);
            this.cbEnabledDateTimeFilter.TabIndex = 3;
            this.cbEnabledDateTimeFilter.Text = "By Date Time";
            this.cbEnabledDateTimeFilter.UseVisualStyleBackColor = true;
            this.cbEnabledDateTimeFilter.CheckedChanged += new System.EventHandler(this.ByDateTime_CheckedChanged);
            // 
            // cbEnablePrevFilter
            // 
            this.cbEnablePrevFilter.AutoSize = true;
            this.cbEnablePrevFilter.Location = new System.Drawing.Point(30, 108);
            this.cbEnablePrevFilter.Name = "cbEnablePrevFilter";
            this.cbEnablePrevFilter.Size = new System.Drawing.Size(150, 21);
            this.cbEnablePrevFilter.TabIndex = 2;
            this.cbEnablePrevFilter.Text = "By Previous Invoice";
            this.cbEnablePrevFilter.UseVisualStyleBackColor = true;
            this.cbEnablePrevFilter.CheckedChanged += new System.EventHandler(this.CbEnablePrevFilter_CheckedChanged);
            // 
            // cbEnableUserFilter
            // 
            this.cbEnableUserFilter.AutoSize = true;
            this.cbEnableUserFilter.Location = new System.Drawing.Point(30, 82);
            this.cbEnableUserFilter.Name = "cbEnableUserFilter";
            this.cbEnableUserFilter.Size = new System.Drawing.Size(93, 21);
            this.cbEnableUserFilter.TabIndex = 1;
            this.cbEnableUserFilter.Text = "By User Id";
            this.cbEnableUserFilter.UseVisualStyleBackColor = true;
            this.cbEnableUserFilter.CheckedChanged += new System.EventHandler(this.CbEnableUserFilter_CheckedChanged);
            // 
            // cbEnabledTypesFilter
            // 
            this.cbEnabledTypesFilter.AutoSize = true;
            this.cbEnabledTypesFilter.Location = new System.Drawing.Point(30, 55);
            this.cbEnabledTypesFilter.Name = "cbEnabledTypesFilter";
            this.cbEnabledTypesFilter.Size = new System.Drawing.Size(81, 21);
            this.cbEnabledTypesFilter.TabIndex = 0;
            this.cbEnabledTypesFilter.Text = "By Type";
            this.cbEnabledTypesFilter.UseVisualStyleBackColor = true;
            this.cbEnabledTypesFilter.CheckedChanged += new System.EventHandler(this.CbEnabledTypesFilter_CheckedChanged);
            // 
            // gbFilters
            // 
            this.gbFilters.Controls.Add(this.gbInvoiceIdFilter);
            this.gbFilters.Controls.Add(this.gbDateTimeFilter);
            this.gbFilters.Controls.Add(this.gbPrevFilter);
            this.gbFilters.Controls.Add(this.gbUserIdFilter);
            this.gbFilters.Controls.Add(this.gbInvoiceTypes);
            this.gbFilters.Controls.Add(this.btnSearch);
            this.gbFilters.Location = new System.Drawing.Point(336, 24);
            this.gbFilters.Name = "gbFilters";
            this.gbFilters.Size = new System.Drawing.Size(777, 235);
            this.gbFilters.TabIndex = 5;
            this.gbFilters.TabStop = false;
            this.gbFilters.Text = "Filters";
            this.gbFilters.Enter += new System.EventHandler(this.GbFilters_Enter);
            // 
            // gbInvoiceIdFilter
            // 
            this.gbInvoiceIdFilter.Controls.Add(this.txtInvoiceId);
            this.gbInvoiceIdFilter.Enabled = false;
            this.gbInvoiceIdFilter.Location = new System.Drawing.Point(40, 99);
            this.gbInvoiceIdFilter.Name = "gbInvoiceIdFilter";
            this.gbInvoiceIdFilter.Size = new System.Drawing.Size(170, 58);
            this.gbInvoiceIdFilter.TabIndex = 12;
            this.gbInvoiceIdFilter.TabStop = false;
            this.gbInvoiceIdFilter.Text = "By Invoice Id";
            // 
            // txtInvoiceId
            // 
            this.txtInvoiceId.Location = new System.Drawing.Point(18, 24);
            this.txtInvoiceId.Name = "txtInvoiceId";
            this.txtInvoiceId.Size = new System.Drawing.Size(134, 24);
            this.txtInvoiceId.TabIndex = 0;
            // 
            // gbDateTimeFilter
            // 
            this.gbDateTimeFilter.Controls.Add(this.label3);
            this.gbDateTimeFilter.Controls.Add(this.label2);
            this.gbDateTimeFilter.Controls.Add(this.dtpTo);
            this.gbDateTimeFilter.Controls.Add(this.dtpFrom);
            this.gbDateTimeFilter.Enabled = false;
            this.gbDateTimeFilter.Location = new System.Drawing.Point(6, 167);
            this.gbDateTimeFilter.Name = "gbDateTimeFilter";
            this.gbDateTimeFilter.Size = new System.Drawing.Size(637, 58);
            this.gbDateTimeFilter.TabIndex = 12;
            this.gbDateTimeFilter.TabStop = false;
            this.gbDateTimeFilter.Text = "By User Id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "From";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(342, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "To";
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(385, 21);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(238, 24);
            this.dtpTo.TabIndex = 1;
            this.dtpTo.ValueChanged += new System.EventHandler(this.DtpTo_ValueChanged);
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(73, 20);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(238, 24);
            this.dtpFrom.TabIndex = 0;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.DtpFrom_ValueChanged);
            // 
            // gbPrevFilter
            // 
            this.gbPrevFilter.Controls.Add(this.txtPrevInvoiceId);
            this.gbPrevFilter.Controls.Add(this.rbPrevId);
            this.gbPrevFilter.Controls.Add(this.rbNonePrevInvoice);
            this.gbPrevFilter.Enabled = false;
            this.gbPrevFilter.Location = new System.Drawing.Point(409, 91);
            this.gbPrevFilter.Name = "gbPrevFilter";
            this.gbPrevFilter.Size = new System.Drawing.Size(349, 79);
            this.gbPrevFilter.TabIndex = 12;
            this.gbPrevFilter.TabStop = false;
            this.gbPrevFilter.Text = "Previous Invoice";
            // 
            // txtPrevInvoiceId
            // 
            this.txtPrevInvoiceId.Enabled = false;
            this.txtPrevInvoiceId.Location = new System.Drawing.Point(166, 24);
            this.txtPrevInvoiceId.Name = "txtPrevInvoiceId";
            this.txtPrevInvoiceId.Size = new System.Drawing.Size(142, 24);
            this.txtPrevInvoiceId.TabIndex = 2;
            // 
            // rbPrevId
            // 
            this.rbPrevId.AutoSize = true;
            this.rbPrevId.Location = new System.Drawing.Point(15, 23);
            this.rbPrevId.Name = "rbPrevId";
            this.rbPrevId.Size = new System.Drawing.Size(145, 21);
            this.rbPrevId.TabIndex = 1;
            this.rbPrevId.Text = "Previous Invoice Id";
            this.rbPrevId.UseVisualStyleBackColor = true;
            // 
            // rbNonePrevInvoice
            // 
            this.rbNonePrevInvoice.AutoSize = true;
            this.rbNonePrevInvoice.Location = new System.Drawing.Point(15, 56);
            this.rbNonePrevInvoice.Name = "rbNonePrevInvoice";
            this.rbNonePrevInvoice.Size = new System.Drawing.Size(61, 21);
            this.rbNonePrevInvoice.TabIndex = 0;
            this.rbNonePrevInvoice.Text = "None";
            this.rbNonePrevInvoice.UseVisualStyleBackColor = true;
            this.rbNonePrevInvoice.CheckedChanged += new System.EventHandler(this.RbNonePrevInvoice_CheckedChanged);
            // 
            // gbUserIdFilter
            // 
            this.gbUserIdFilter.Controls.Add(this.txtUserId);
            this.gbUserIdFilter.Enabled = false;
            this.gbUserIdFilter.Location = new System.Drawing.Point(233, 99);
            this.gbUserIdFilter.Name = "gbUserIdFilter";
            this.gbUserIdFilter.Size = new System.Drawing.Size(170, 58);
            this.gbUserIdFilter.TabIndex = 11;
            this.gbUserIdFilter.TabStop = false;
            this.gbUserIdFilter.Text = "By User Id";
            // 
            // txtUserId
            // 
            this.txtUserId.Location = new System.Drawing.Point(18, 24);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Size = new System.Drawing.Size(134, 24);
            this.txtUserId.TabIndex = 0;
            // 
            // gbInvoiceTypes
            // 
            this.gbInvoiceTypes.Controls.Add(this.cbExpenses);
            this.gbInvoiceTypes.Controls.Add(this.cbReturnSale);
            this.gbInvoiceTypes.Controls.Add(this.cbReturnPurchase);
            this.gbInvoiceTypes.Controls.Add(this.cbSale);
            this.gbInvoiceTypes.Controls.Add(this.cbPurchase);
            this.gbInvoiceTypes.Enabled = false;
            this.gbInvoiceTypes.Location = new System.Drawing.Point(6, 21);
            this.gbInvoiceTypes.Name = "gbInvoiceTypes";
            this.gbInvoiceTypes.Size = new System.Drawing.Size(752, 58);
            this.gbInvoiceTypes.TabIndex = 10;
            this.gbInvoiceTypes.TabStop = false;
            this.gbInvoiceTypes.Text = "Invoice Types";
            // 
            // cbExpenses
            // 
            this.cbExpenses.AutoSize = true;
            this.cbExpenses.Location = new System.Drawing.Point(578, 26);
            this.cbExpenses.Name = "cbExpenses";
            this.cbExpenses.Size = new System.Drawing.Size(88, 21);
            this.cbExpenses.TabIndex = 4;
            this.cbExpenses.Text = "Expenses";
            this.cbExpenses.UseVisualStyleBackColor = true;
            // 
            // cbReturnSale
            // 
            this.cbReturnSale.AutoSize = true;
            this.cbReturnSale.Location = new System.Drawing.Point(440, 26);
            this.cbReturnSale.Name = "cbReturnSale";
            this.cbReturnSale.Size = new System.Drawing.Size(100, 21);
            this.cbReturnSale.TabIndex = 3;
            this.cbReturnSale.Text = "Return Sale";
            this.cbReturnSale.UseVisualStyleBackColor = true;
            // 
            // cbReturnPurchase
            // 
            this.cbReturnPurchase.AutoSize = true;
            this.cbReturnPurchase.Location = new System.Drawing.Point(277, 26);
            this.cbReturnPurchase.Name = "cbReturnPurchase";
            this.cbReturnPurchase.Size = new System.Drawing.Size(132, 21);
            this.cbReturnPurchase.TabIndex = 2;
            this.cbReturnPurchase.Text = "Return Purchase";
            this.cbReturnPurchase.UseVisualStyleBackColor = true;
            // 
            // cbSale
            // 
            this.cbSale.AutoSize = true;
            this.cbSale.Location = new System.Drawing.Point(164, 26);
            this.cbSale.Name = "cbSale";
            this.cbSale.Size = new System.Drawing.Size(54, 21);
            this.cbSale.TabIndex = 1;
            this.cbSale.Text = "Sale";
            this.cbSale.UseVisualStyleBackColor = true;
            // 
            // cbPurchase
            // 
            this.cbPurchase.AutoSize = true;
            this.cbPurchase.Location = new System.Drawing.Point(34, 26);
            this.cbPurchase.Name = "cbPurchase";
            this.cbPurchase.Size = new System.Drawing.Size(86, 21);
            this.cbPurchase.TabIndex = 0;
            this.cbPurchase.Text = "Purchase";
            this.cbPurchase.UseVisualStyleBackColor = true;
            // 
            // ShowAllInvoicesScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1170, 633);
            this.Controls.Add(this.gbFilters);
            this.Controls.Add(this.gbCheckFilters);
            this.Controls.Add(this.cbPageNum);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "ShowAllInvoicesScreen";
            this.Text = "ShowAllInvoices";
            this.Load += new System.EventHandler(this.ShowAllInvoicesScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.gbCheckFilters.ResumeLayout(false);
            this.gbCheckFilters.PerformLayout();
            this.gbFilters.ResumeLayout(false);
            this.gbInvoiceIdFilter.ResumeLayout(false);
            this.gbInvoiceIdFilter.PerformLayout();
            this.gbDateTimeFilter.ResumeLayout(false);
            this.gbDateTimeFilter.PerformLayout();
            this.gbPrevFilter.ResumeLayout(false);
            this.gbPrevFilter.PerformLayout();
            this.gbUserIdFilter.ResumeLayout(false);
            this.gbUserIdFilter.PerformLayout();
            this.gbInvoiceTypes.ResumeLayout(false);
            this.gbInvoiceTypes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbPageNum;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.GroupBox gbCheckFilters;
        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.GroupBox gbInvoiceTypes;
        private System.Windows.Forms.GroupBox gbPrevFilter;
        private System.Windows.Forms.GroupBox gbUserIdFilter;
        private System.Windows.Forms.GroupBox gbDateTimeFilter;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.TextBox txtPrevInvoiceId;
        private System.Windows.Forms.RadioButton rbPrevId;
        private System.Windows.Forms.RadioButton rbNonePrevInvoice;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox cbExpenses;
        private System.Windows.Forms.CheckBox cbReturnSale;
        private System.Windows.Forms.CheckBox cbReturnPurchase;
        private System.Windows.Forms.CheckBox cbSale;
        private System.Windows.Forms.CheckBox cbPurchase;
        private System.Windows.Forms.CheckBox cbEnabledDateTimeFilter;
        private System.Windows.Forms.CheckBox cbEnablePrevFilter;
        private System.Windows.Forms.CheckBox cbEnableUserFilter;
        private System.Windows.Forms.CheckBox cbEnabledTypesFilter;
        private System.Windows.Forms.CheckBox cbEnabledByInvoiceId;
        private System.Windows.Forms.GroupBox gbInvoiceIdFilter;
        private System.Windows.Forms.TextBox txtInvoiceId;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceId;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalPurchasePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalSalePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrevInvoiceId;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedByUsername;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showAllInvoiceInfoToolStripMenuItem;
    }
}