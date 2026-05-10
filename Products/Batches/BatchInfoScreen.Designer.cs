namespace smallInventory.Products.Batches
{
    partial class BatchInfoScreen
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
            this.btnActivate = new System.Windows.Forms.Button();
            this.btnDispose = new System.Windows.Forms.Button();
            this.btnShowMovements = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnActivate
            // 
            this.btnActivate.Location = new System.Drawing.Point(676, 238);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(75, 56);
            this.btnActivate.TabIndex = 0;
            this.btnActivate.Text = "Activate";
            this.btnActivate.UseVisualStyleBackColor = true;
            // 
            // btnDispose
            // 
            this.btnDispose.Location = new System.Drawing.Point(676, 309);
            this.btnDispose.Name = "btnDispose";
            this.btnDispose.Size = new System.Drawing.Size(75, 50);
            this.btnDispose.TabIndex = 1;
            this.btnDispose.Text = "Dispose Items";
            this.btnDispose.UseVisualStyleBackColor = true;
            this.btnDispose.Click += new System.EventHandler(this.BtnDispose_Click);
            // 
            // btnShowMovements
            // 
            this.btnShowMovements.Location = new System.Drawing.Point(676, 375);
            this.btnShowMovements.Name = "btnShowMovements";
            this.btnShowMovements.Size = new System.Drawing.Size(75, 49);
            this.btnShowMovements.TabIndex = 2;
            this.btnShowMovements.Text = "Show Movements";
            this.btnShowMovements.UseVisualStyleBackColor = true;
            // 
            // BatchInfoScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnShowMovements);
            this.Controls.Add(this.btnDispose);
            this.Controls.Add(this.btnActivate);
            this.Name = "BatchInfoScreen";
            this.Text = "BatchInfoScreen";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Button btnDispose;
        private System.Windows.Forms.Button btnShowMovements;
    }
}