namespace smallInventory.Invoices
{
    partial class InvoiceInfoScreen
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
            this.invoiceInfoCtrl1 = new smallInventory.Invoices.Controls.InvoiceInfoCtrl();
            this.SuspendLayout();
            // 
            // invoiceInfoCtrl1
            // 
            this.invoiceInfoCtrl1.Location = new System.Drawing.Point(12, 12);
            this.invoiceInfoCtrl1.Name = "invoiceInfoCtrl1";
            this.invoiceInfoCtrl1.Size = new System.Drawing.Size(1156, 526);
            this.invoiceInfoCtrl1.TabIndex = 0;
            this.invoiceInfoCtrl1.Load += new System.EventHandler(this.InvoiceInfoCtrl1_Load);
            // 
            // InvoiceInfoScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 602);
            this.Controls.Add(this.invoiceInfoCtrl1);
            this.Name = "InvoiceInfoScreen";
            this.Text = "InvoiceInfoScreen";
            this.Load += new System.EventHandler(this.InvoiceInfoScreen_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.InvoiceInfoCtrl invoiceInfoCtrl1;
    }
}