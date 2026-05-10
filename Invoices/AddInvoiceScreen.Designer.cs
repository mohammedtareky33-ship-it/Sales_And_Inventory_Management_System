namespace smallInventory.Invoices
{
    partial class AddInvoiceScreen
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
            this.btnPurchase = new System.Windows.Forms.Button();
            this.btnSale = new System.Windows.Forms.Button();
            this.btnReturnPurchase = new System.Windows.Forms.Button();
            this.btnReturnSale = new System.Windows.Forms.Button();
            this.btnExpenses = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPurchase
            // 
            this.btnPurchase.Location = new System.Drawing.Point(41, 48);
            this.btnPurchase.Name = "btnPurchase";
            this.btnPurchase.Size = new System.Drawing.Size(75, 69);
            this.btnPurchase.TabIndex = 0;
            this.btnPurchase.Text = "Purchase";
            this.btnPurchase.UseVisualStyleBackColor = true;
            this.btnPurchase.Click += new System.EventHandler(this.BtnPurchase_Click);
            // 
            // btnSale
            // 
            this.btnSale.Location = new System.Drawing.Point(184, 48);
            this.btnSale.Name = "btnSale";
            this.btnSale.Size = new System.Drawing.Size(75, 69);
            this.btnSale.TabIndex = 1;
            this.btnSale.Text = "Sale";
            this.btnSale.UseVisualStyleBackColor = true;
            this.btnSale.Click += new System.EventHandler(this.BtnSale_Click);
            // 
            // btnReturnPurchase
            // 
            this.btnReturnPurchase.Location = new System.Drawing.Point(332, 48);
            this.btnReturnPurchase.Name = "btnReturnPurchase";
            this.btnReturnPurchase.Size = new System.Drawing.Size(75, 69);
            this.btnReturnPurchase.TabIndex = 2;
            this.btnReturnPurchase.Text = "Return Purchase";
            this.btnReturnPurchase.UseVisualStyleBackColor = true;
            this.btnReturnPurchase.Click += new System.EventHandler(this.BtnReturnPurchase_Click);
            // 
            // btnReturnSale
            // 
            this.btnReturnSale.Location = new System.Drawing.Point(447, 48);
            this.btnReturnSale.Name = "btnReturnSale";
            this.btnReturnSale.Size = new System.Drawing.Size(75, 69);
            this.btnReturnSale.TabIndex = 3;
            this.btnReturnSale.Text = "Return Sale";
            this.btnReturnSale.UseVisualStyleBackColor = true;
            this.btnReturnSale.Click += new System.EventHandler(this.BtnReturnSale_Click);
            // 
            // btnExpenses
            // 
            this.btnExpenses.Location = new System.Drawing.Point(571, 48);
            this.btnExpenses.Name = "btnExpenses";
            this.btnExpenses.Size = new System.Drawing.Size(75, 69);
            this.btnExpenses.TabIndex = 4;
            this.btnExpenses.Text = "Expenses";
            this.btnExpenses.UseVisualStyleBackColor = true;
            this.btnExpenses.Click += new System.EventHandler(this.BtnExpenses_Click);
            // 
            // AddInvoiceScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExpenses);
            this.Controls.Add(this.btnReturnSale);
            this.Controls.Add(this.btnReturnPurchase);
            this.Controls.Add(this.btnSale);
            this.Controls.Add(this.btnPurchase);
            this.Name = "AddInvoiceScreen";
            this.Text = "AddInvoiceScreen";
            this.Load += new System.EventHandler(this.AddInvoiceScreen_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPurchase;
        private System.Windows.Forms.Button btnSale;
        private System.Windows.Forms.Button btnReturnPurchase;
        private System.Windows.Forms.Button btnReturnSale;
        private System.Windows.Forms.Button btnExpenses;
    }
}