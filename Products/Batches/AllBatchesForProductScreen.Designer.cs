namespace smallInventory.Products.Batches
{
    partial class AllBatchesForProductScreen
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
            this.BatchId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedByUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LastUpdatedByUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LastUpdatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateSalePriceAndNotesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.activateDeactivateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.disposeStockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cbPageNum = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lll = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblProductId = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilters = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.showAllStockMovementsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.BatchId,
            this.PurchasePrice,
            this.SalePrice,
            this.Quantity,
            this.CreatedByUsername,
            this.LastUpdatedByUsername,
            this.CreatedDate,
            this.LastUpdatedDate,
            this.IsActive});
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.Location = new System.Drawing.Point(30, 171);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.Size = new System.Drawing.Size(1430, 257);
            this.dataGridView1.TabIndex = 0;
            // 
            // BatchId
            // 
            this.BatchId.HeaderText = "Batch Id";
            this.BatchId.MinimumWidth = 6;
            this.BatchId.Name = "BatchId";
            this.BatchId.ReadOnly = true;
            this.BatchId.Width = 125;
            // 
            // PurchasePrice
            // 
            this.PurchasePrice.HeaderText = "Purchase Price";
            this.PurchasePrice.MinimumWidth = 6;
            this.PurchasePrice.Name = "PurchasePrice";
            this.PurchasePrice.ReadOnly = true;
            this.PurchasePrice.Width = 140;
            // 
            // SalePrice
            // 
            this.SalePrice.HeaderText = "Sale Price";
            this.SalePrice.MinimumWidth = 6;
            this.SalePrice.Name = "SalePrice";
            this.SalePrice.ReadOnly = true;
            this.SalePrice.Width = 125;
            // 
            // Quantity
            // 
            this.Quantity.HeaderText = "Quantity";
            this.Quantity.MinimumWidth = 6;
            this.Quantity.Name = "Quantity";
            this.Quantity.ReadOnly = true;
            this.Quantity.Width = 125;
            // 
            // CreatedByUsername
            // 
            this.CreatedByUsername.HeaderText = "Created By Username";
            this.CreatedByUsername.MinimumWidth = 6;
            this.CreatedByUsername.Name = "CreatedByUsername";
            this.CreatedByUsername.ReadOnly = true;
            this.CreatedByUsername.Width = 170;
            // 
            // LastUpdatedByUsername
            // 
            this.LastUpdatedByUsername.HeaderText = "Last Updated By Username";
            this.LastUpdatedByUsername.MinimumWidth = 6;
            this.LastUpdatedByUsername.Name = "LastUpdatedByUsername";
            this.LastUpdatedByUsername.ReadOnly = true;
            this.LastUpdatedByUsername.Width = 210;
            // 
            // CreatedDate
            // 
            this.CreatedDate.HeaderText = "Created Date";
            this.CreatedDate.MinimumWidth = 6;
            this.CreatedDate.Name = "CreatedDate";
            this.CreatedDate.ReadOnly = true;
            this.CreatedDate.Width = 190;
            // 
            // LastUpdatedDate
            // 
            this.LastUpdatedDate.HeaderText = "Last Updated Date";
            this.LastUpdatedDate.MinimumWidth = 6;
            this.LastUpdatedDate.Name = "LastUpdatedDate";
            this.LastUpdatedDate.ReadOnly = true;
            this.LastUpdatedDate.Width = 190;
            // 
            // IsActive
            // 
            this.IsActive.HeaderText = "Is Active";
            this.IsActive.MinimumWidth = 6;
            this.IsActive.Name = "IsActive";
            this.IsActive.ReadOnly = true;
            this.IsActive.Width = 90;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateSalePriceAndNotesToolStripMenuItem,
            this.activateDeactivateToolStripMenuItem,
            this.disposeStockToolStripMenuItem,
            this.showAllStockMovementsToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(268, 100);
            // 
            // updateSalePriceAndNotesToolStripMenuItem
            // 
            this.updateSalePriceAndNotesToolStripMenuItem.Name = "updateSalePriceAndNotesToolStripMenuItem";
            this.updateSalePriceAndNotesToolStripMenuItem.Size = new System.Drawing.Size(267, 24);
            this.updateSalePriceAndNotesToolStripMenuItem.Text = "Update Sale Price and Notes";
            this.updateSalePriceAndNotesToolStripMenuItem.Click += new System.EventHandler(this.UpdateSalePriceAndNotesToolStripMenuItem_Click);
            // 
            // activateDeactivateToolStripMenuItem
            // 
            this.activateDeactivateToolStripMenuItem.Name = "activateDeactivateToolStripMenuItem";
            this.activateDeactivateToolStripMenuItem.Size = new System.Drawing.Size(267, 24);
            this.activateDeactivateToolStripMenuItem.Text = "Activate/Deactivate";
            this.activateDeactivateToolStripMenuItem.Click += new System.EventHandler(this.ActivateDeactivateToolStripMenuItem_Click);
            // 
            // disposeStockToolStripMenuItem
            // 
            this.disposeStockToolStripMenuItem.Name = "disposeStockToolStripMenuItem";
            this.disposeStockToolStripMenuItem.Size = new System.Drawing.Size(267, 24);
            this.disposeStockToolStripMenuItem.Text = "Dispose Stock";
            this.disposeStockToolStripMenuItem.Click += new System.EventHandler(this.DisposeStockToolStripMenuItem_Click);
            // 
            // cbPageNum
            // 
            this.cbPageNum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPageNum.FormattingEnabled = true;
            this.cbPageNum.Location = new System.Drawing.Point(122, 131);
            this.cbPageNum.Name = "cbPageNum";
            this.cbPageNum.Size = new System.Drawing.Size(121, 24);
            this.cbPageNum.TabIndex = 1;
            this.cbPageNum.SelectedIndexChanged += new System.EventHandler(this.CbPageNum_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Page Num:";
            // 
            // lll
            // 
            this.lll.AutoSize = true;
            this.lll.Location = new System.Drawing.Point(314, 9);
            this.lll.Name = "lll";
            this.lll.Size = new System.Drawing.Size(73, 17);
            this.lll.TabIndex = 3;
            this.lll.Text = "Product Id";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(416, 47);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(42, 17);
            this.lblProductName.TabIndex = 4;
            this.lblProductName.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(314, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "Product Name";
            // 
            // lblProductId
            // 
            this.lblProductId.AutoSize = true;
            this.lblProductId.Location = new System.Drawing.Point(390, 9);
            this.lblProductId.Name = "lblProductId";
            this.lblProductId.Size = new System.Drawing.Size(42, 17);
            this.lblProductId.TabIndex = 6;
            this.lblProductId.Text = "label5";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(407, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = "Filter";
            // 
            // cbFilters
            // 
            this.cbFilters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilters.FormattingEnabled = true;
            this.cbFilters.Items.AddRange(new object[] {
            "None",
            "Batch Id"});
            this.cbFilters.Location = new System.Drawing.Point(462, 131);
            this.cbFilters.Name = "cbFilters";
            this.cbFilters.Size = new System.Drawing.Size(121, 24);
            this.cbFilters.TabIndex = 9;
            this.cbFilters.SelectedIndexChanged += new System.EventHandler(this.CbFilters_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(742, 133);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(606, 130);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(113, 24);
            this.textBox1.TabIndex = 11;

            // 
            // showAllStockMovementsToolStripMenuItem
            // 
            this.showAllStockMovementsToolStripMenuItem.Name = "showAllStockMovementsToolStripMenuItem";
            this.showAllStockMovementsToolStripMenuItem.Size = new System.Drawing.Size(267, 24);
            this.showAllStockMovementsToolStripMenuItem.Text = "Show All Stock Movements";
            this.showAllStockMovementsToolStripMenuItem.Click += new System.EventHandler(this.ShowAllStockMovementsToolStripMenuItem_Click);
            // 
            // AllBatchesForProductScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1562, 470);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cbFilters);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblProductId);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.lll);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbPageNum);
            this.Controls.Add(this.dataGridView1);
            this.Name = "AllBatchesForProductScreen";
            this.Text = "AllBatchesForProductScreen";
            this.Load += new System.EventHandler(this.AllBatchesForProductScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cbPageNum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn BatchId;
        private System.Windows.Forms.DataGridViewTextBoxColumn PurchasePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedByUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn LastUpdatedByUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn LastUpdatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsActive;
        private System.Windows.Forms.Label lll;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblProductId;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem updateSalePriceAndNotesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem activateDeactivateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disposeStockToolStripMenuItem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilters;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ToolStripMenuItem showAllStockMovementsToolStripMenuItem;
    }
}