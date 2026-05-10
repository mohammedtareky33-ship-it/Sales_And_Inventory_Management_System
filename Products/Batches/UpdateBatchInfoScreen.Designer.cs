namespace smallInventory.Products.Batches
{
    partial class UpdateBatchInfoScreen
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
            this.lblSale = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblDispose = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtDisposal = new System.Windows.Forms.TextBox();
            this.txtSale = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblSale
            // 
            this.lblSale.AutoSize = true;
            this.lblSale.Location = new System.Drawing.Point(74, 37);
            this.lblSale.Name = "lblSale";
            this.lblSale.Size = new System.Drawing.Size(95, 17);
            this.lblSale.TabIndex = 0;
            this.lblSale.Text = "New Sale Price";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(87, 106);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(43, 17);
            this.lblNotes.TabIndex = 1;
            this.lblNotes.Text = "Notes";
            // 
            // lblDispose
            // 
            this.lblDispose.AutoSize = true;
            this.lblDispose.Location = new System.Drawing.Point(196, 82);
            this.lblDispose.Name = "lblDispose";
            this.lblDispose.Size = new System.Drawing.Size(110, 17);
            this.lblDispose.TabIndex = 2;
            this.lblDispose.Text = "Disposal Amount";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(495, 175);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(97, 34);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // txtDisposal
            // 
            this.txtDisposal.Location = new System.Drawing.Point(312, 79);
            this.txtDisposal.Name = "txtDisposal";
            this.txtDisposal.Size = new System.Drawing.Size(121, 24);
            this.txtDisposal.TabIndex = 4;
            // 
            // txtSale
            // 
            this.txtSale.Location = new System.Drawing.Point(175, 34);
            this.txtSale.Name = "txtSale";
            this.txtSale.Size = new System.Drawing.Size(162, 24);
            this.txtSale.TabIndex = 5;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(136, 109);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(335, 103);
            this.txtNotes.TabIndex = 6;
            // 
            // UpdateBatchInfoScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 221);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.txtSale);
            this.Controls.Add(this.txtDisposal);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblDispose);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.lblSale);
            this.Name = "UpdateBatchInfoScreen";
            this.Text = "UpdateProductInfoScreen";
            this.Load += new System.EventHandler(this.UpdateBatchInfoScreen_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSale;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblDispose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtDisposal;
        private System.Windows.Forms.TextBox txtSale;
        private System.Windows.Forms.TextBox txtNotes;
    }
}