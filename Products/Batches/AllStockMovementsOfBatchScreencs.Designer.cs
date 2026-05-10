namespace smallInventory.Products.Batches
{
    partial class AllStockMovementsOfBatchScreencs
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
            this.gbFilters = new System.Windows.Forms.GroupBox();
            this.gbDateTimeFilter = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.gbUserIdFilter = new System.Windows.Forms.GroupBox();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.gbMovementTypes = new System.Windows.Forms.GroupBox();
            this.cbDisposal = new System.Windows.Forms.CheckBox();
            this.cbReturnSale = new System.Windows.Forms.CheckBox();
            this.cbReturnPurchase = new System.Windows.Forms.CheckBox();
            this.cbSale = new System.Windows.Forms.CheckBox();
            this.cbPurchase = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.gbCheckFilters = new System.Windows.Forms.GroupBox();
            this.cbEnabledDateTimeFilter = new System.Windows.Forms.CheckBox();
            this.cbEnableUserFilter = new System.Windows.Forms.CheckBox();
            this.cbEnabledTypesFilter = new System.Windows.Forms.CheckBox();
            this.cbPageNum = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Reason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalPurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedByUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbFilters.SuspendLayout();
            this.gbDateTimeFilter.SuspendLayout();
            this.gbUserIdFilter.SuspendLayout();
            this.gbMovementTypes.SuspendLayout();
            this.gbCheckFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbFilters
            // 
            this.gbFilters.Controls.Add(this.gbDateTimeFilter);
            this.gbFilters.Controls.Add(this.gbUserIdFilter);
            this.gbFilters.Controls.Add(this.gbMovementTypes);
            this.gbFilters.Controls.Add(this.btnSearch);
            this.gbFilters.Location = new System.Drawing.Point(367, 28);
            this.gbFilters.Name = "gbFilters";
            this.gbFilters.Size = new System.Drawing.Size(777, 235);
            this.gbFilters.TabIndex = 9;
            this.gbFilters.TabStop = false;
            this.gbFilters.Text = "Filters";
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
            // gbUserIdFilter
            // 
            this.gbUserIdFilter.Controls.Add(this.txtUserId);
            this.gbUserIdFilter.Enabled = false;
            this.gbUserIdFilter.Location = new System.Drawing.Point(26, 91);
            this.gbUserIdFilter.Name = "gbUserIdFilter";
            this.gbUserIdFilter.Size = new System.Drawing.Size(213, 58);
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
            // gbMovementTypes
            // 
            this.gbMovementTypes.Controls.Add(this.cbDisposal);
            this.gbMovementTypes.Controls.Add(this.cbReturnSale);
            this.gbMovementTypes.Controls.Add(this.cbReturnPurchase);
            this.gbMovementTypes.Controls.Add(this.cbSale);
            this.gbMovementTypes.Controls.Add(this.cbPurchase);
            this.gbMovementTypes.Enabled = false;
            this.gbMovementTypes.Location = new System.Drawing.Point(6, 21);
            this.gbMovementTypes.Name = "gbMovementTypes";
            this.gbMovementTypes.Size = new System.Drawing.Size(752, 58);
            this.gbMovementTypes.TabIndex = 10;
            this.gbMovementTypes.TabStop = false;
            this.gbMovementTypes.Text = "Movement Types";
            // 
            // cbDisposal
            // 
            this.cbDisposal.AutoSize = true;
            this.cbDisposal.Location = new System.Drawing.Point(578, 26);
            this.cbDisposal.Name = "cbDisposal";
            this.cbDisposal.Size = new System.Drawing.Size(79, 21);
            this.cbDisposal.TabIndex = 4;
            this.cbDisposal.Text = "Disposal";
            this.cbDisposal.UseVisualStyleBackColor = true;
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
            this.gbCheckFilters.Controls.Add(this.cbEnabledDateTimeFilter);
            this.gbCheckFilters.Controls.Add(this.cbEnableUserFilter);
            this.gbCheckFilters.Controls.Add(this.cbEnabledTypesFilter);
            this.gbCheckFilters.Location = new System.Drawing.Point(43, 49);
            this.gbCheckFilters.Name = "gbCheckFilters";
            this.gbCheckFilters.Size = new System.Drawing.Size(193, 151);
            this.gbCheckFilters.TabIndex = 8;
            this.gbCheckFilters.TabStop = false;
            this.gbCheckFilters.Text = "Check Filters";
            // 
            // cbEnabledDateTimeFilter
            // 
            this.cbEnabledDateTimeFilter.AutoSize = true;
            this.cbEnabledDateTimeFilter.Location = new System.Drawing.Point(30, 97);
            this.cbEnabledDateTimeFilter.Name = "cbEnabledDateTimeFilter";
            this.cbEnabledDateTimeFilter.Size = new System.Drawing.Size(112, 21);
            this.cbEnabledDateTimeFilter.TabIndex = 3;
            this.cbEnabledDateTimeFilter.Text = "By Date Time";
            this.cbEnabledDateTimeFilter.UseVisualStyleBackColor = true;
            this.cbEnabledDateTimeFilter.CheckedChanged += new System.EventHandler(this.CbEnabledDateTimeFilter_CheckedChanged);
            // 
            // cbEnableUserFilter
            // 
            this.cbEnableUserFilter.AutoSize = true;
            this.cbEnableUserFilter.Location = new System.Drawing.Point(30, 69);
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
            this.cbEnabledTypesFilter.Location = new System.Drawing.Point(30, 42);
            this.cbEnabledTypesFilter.Name = "cbEnabledTypesFilter";
            this.cbEnabledTypesFilter.Size = new System.Drawing.Size(81, 21);
            this.cbEnabledTypesFilter.TabIndex = 0;
            this.cbEnabledTypesFilter.Text = "By Type";
            this.cbEnabledTypesFilter.UseVisualStyleBackColor = true;
            this.cbEnabledTypesFilter.CheckedChanged += new System.EventHandler(this.CbEnabledTypesFilter_CheckedChanged);
            // 
            // cbPageNum
            // 
            this.cbPageNum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPageNum.FormattingEnabled = true;
            this.cbPageNum.Items.AddRange(new object[] {
            "1"});
            this.cbPageNum.Location = new System.Drawing.Point(159, 221);
            this.cbPageNum.Name = "cbPageNum";
            this.cbPageNum.Size = new System.Drawing.Size(121, 24);
            this.cbPageNum.TabIndex = 7;
            this.cbPageNum.SelectedIndexChanged += new System.EventHandler(this.CbPageNum_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(64, 224);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 17);
            this.label1.TabIndex = 6;
            this.label1.Text = "Page Num:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Reason,
            this.PurchasePrice,
            this.Quantity,
            this.TotalPurchasePrice,
            this.CreatedDateTime,
            this.CreatedByUsername,
            this.IsIn});
            this.dataGridView1.Location = new System.Drawing.Point(43, 269);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.Size = new System.Drawing.Size(1016, 306);
            this.dataGridView1.TabIndex = 10;
            // 
            // Reason
            // 
            this.Reason.HeaderText = "Reason";
            this.Reason.MinimumWidth = 6;
            this.Reason.Name = "Reason";
            this.Reason.ReadOnly = true;
            this.Reason.Width = 125;
            // 
            // PurchasePrice
            // 
            this.PurchasePrice.HeaderText = "Purchase Price";
            this.PurchasePrice.MinimumWidth = 6;
            this.PurchasePrice.Name = "PurchasePrice";
            this.PurchasePrice.ReadOnly = true;
            this.PurchasePrice.Width = 140;
            // 
            // Quantity
            // 
            this.Quantity.HeaderText = "Quantity";
            this.Quantity.MinimumWidth = 6;
            this.Quantity.Name = "Quantity";
            this.Quantity.ReadOnly = true;
            this.Quantity.Width = 125;
            // 
            // TotalPurchasePrice
            // 
            this.TotalPurchasePrice.HeaderText = "Total Purchase Price";
            this.TotalPurchasePrice.MinimumWidth = 6;
            this.TotalPurchasePrice.Name = "TotalPurchasePrice";
            this.TotalPurchasePrice.ReadOnly = true;
            this.TotalPurchasePrice.Width = 170;
            // 
            // CreatedDateTime
            // 
            this.CreatedDateTime.HeaderText = "Created Date Time";
            this.CreatedDateTime.MinimumWidth = 6;
            this.CreatedDateTime.Name = "CreatedDateTime";
            this.CreatedDateTime.ReadOnly = true;
            this.CreatedDateTime.Width = 155;
            // 
            // CreatedByUsername
            // 
            this.CreatedByUsername.HeaderText = "Created By Username";
            this.CreatedByUsername.MinimumWidth = 6;
            this.CreatedByUsername.Name = "CreatedByUsername";
            this.CreatedByUsername.ReadOnly = true;
            this.CreatedByUsername.Width = 175;
            // 
            // IsIn
            // 
            this.IsIn.HeaderText = "Is In";
            this.IsIn.MinimumWidth = 6;
            this.IsIn.Name = "IsIn";
            this.IsIn.ReadOnly = true;
            this.IsIn.Width = 70;
            // 
            // AllStockMovementsOfBatchScreencs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 599);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.gbFilters);
            this.Controls.Add(this.gbCheckFilters);
            this.Controls.Add(this.cbPageNum);
            this.Controls.Add(this.label1);
            this.Name = "AllStockMovementsOfBatchScreencs";
            this.Text = "getAllStockMovementsOfBatchScreencs";
            this.Load += new System.EventHandler(this.AllStockMovementsOfBatchScreencs_Load);
            this.gbFilters.ResumeLayout(false);
            this.gbDateTimeFilter.ResumeLayout(false);
            this.gbDateTimeFilter.PerformLayout();
            this.gbUserIdFilter.ResumeLayout(false);
            this.gbUserIdFilter.PerformLayout();
            this.gbMovementTypes.ResumeLayout(false);
            this.gbMovementTypes.PerformLayout();
            this.gbCheckFilters.ResumeLayout(false);
            this.gbCheckFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.GroupBox gbDateTimeFilter;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.GroupBox gbUserIdFilter;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.GroupBox gbMovementTypes;
        private System.Windows.Forms.CheckBox cbDisposal;
        private System.Windows.Forms.CheckBox cbReturnSale;
        private System.Windows.Forms.CheckBox cbReturnPurchase;
        private System.Windows.Forms.CheckBox cbSale;
        private System.Windows.Forms.CheckBox cbPurchase;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.GroupBox gbCheckFilters;
        private System.Windows.Forms.CheckBox cbEnabledDateTimeFilter;
        private System.Windows.Forms.CheckBox cbEnableUserFilter;
        private System.Windows.Forms.CheckBox cbEnabledTypesFilter;
        private System.Windows.Forms.ComboBox cbPageNum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Reason;
        private System.Windows.Forms.DataGridViewTextBoxColumn PurchasePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalPurchasePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedByUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsIn;
    }
}