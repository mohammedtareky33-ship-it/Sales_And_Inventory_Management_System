namespace smallInventory.NewFolder1
{
    partial class CashFlowReport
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalCashIn = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTotalCashOut = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTotalProfit = new System.Windows.Forms.Label();
            this.lblSalesCashIn = new System.Windows.Forms.Label();
            this.lblSalesProfit = new System.Windows.Forms.Label();
            this.lblSalesCashOut = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(86, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cash In";
            // 
            // lblTotalCashIn
            // 
            this.lblTotalCashIn.AutoSize = true;
            this.lblTotalCashIn.Location = new System.Drawing.Point(159, 118);
            this.lblTotalCashIn.Name = "lblTotalCashIn";
            this.lblTotalCashIn.Size = new System.Drawing.Size(29, 17);
            this.lblTotalCashIn.TabIndex = 1;
            this.lblTotalCashIn.Text = "???";
            this.lblTotalCashIn.Click += new System.EventHandler(this.Label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(291, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cash Out";
            // 
            // lblTotalCashOut
            // 
            this.lblTotalCashOut.AutoSize = true;
            this.lblTotalCashOut.Location = new System.Drawing.Point(370, 118);
            this.lblTotalCashOut.Name = "lblTotalCashOut";
            this.lblTotalCashOut.Size = new System.Drawing.Size(29, 17);
            this.lblTotalCashOut.TabIndex = 3;
            this.lblTotalCashOut.Text = "???";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(512, 118);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "Profit";
            // 
            // lblTotalProfit
            // 
            this.lblTotalProfit.AutoSize = true;
            this.lblTotalProfit.Location = new System.Drawing.Point(580, 118);
            this.lblTotalProfit.Name = "lblTotalProfit";
            this.lblTotalProfit.Size = new System.Drawing.Size(29, 17);
            this.lblTotalProfit.TabIndex = 5;
            this.lblTotalProfit.Text = "???";
            // 
            // lblSalesCashIn
            // 
            this.lblSalesCashIn.AutoSize = true;
            this.lblSalesCashIn.Location = new System.Drawing.Point(159, 199);
            this.lblSalesCashIn.Name = "lblSalesCashIn";
            this.lblSalesCashIn.Size = new System.Drawing.Size(29, 17);
            this.lblSalesCashIn.TabIndex = 7;
            this.lblSalesCashIn.Text = "???";
            // 
            // lblSalesProfit
            // 
            this.lblSalesProfit.AutoSize = true;
            this.lblSalesProfit.Location = new System.Drawing.Point(580, 199);
            this.lblSalesProfit.Name = "lblSalesProfit";
            this.lblSalesProfit.Size = new System.Drawing.Size(29, 17);
            this.lblSalesProfit.TabIndex = 8;
            this.lblSalesProfit.Text = "???";
            // 
            // lblSalesCashOut
            // 
            this.lblSalesCashOut.AutoSize = true;
            this.lblSalesCashOut.Location = new System.Drawing.Point(370, 199);
            this.lblSalesCashOut.Name = "lblSalesCashOut";
            this.lblSalesCashOut.Size = new System.Drawing.Size(29, 17);
            this.lblSalesCashOut.TabIndex = 10;
            this.lblSalesCashOut.Text = "???";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(86, 80);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(108, 17);
            this.label13.TabIndex = 12;
            this.label13.Text = "Total Cash FLow";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(86, 162);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(103, 17);
            this.label14.TabIndex = 13;
            this.label14.Text = "Sales Cash Flow";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(107, 32);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(246, 24);
            this.dtpFrom.TabIndex = 14;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.DtpFrom_ValueChanged);
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(453, 33);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(254, 24);
            this.dtpTo.TabIndex = 15;
            this.dtpTo.ValueChanged += new System.EventHandler(this.DtpTo_ValueChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(48, 33);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(40, 17);
            this.label15.TabIndex = 16;
            this.label15.Text = "From";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(412, 38);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(24, 17);
            this.label16.TabIndex = 17;
            this.label16.Text = "To";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(724, 34);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(291, 199);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 17);
            this.label7.TabIndex = 22;
            this.label7.Text = "Cash Out";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(86, 199);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 17);
            this.label4.TabIndex = 23;
            this.label4.Text = "Cash In";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(512, 199);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 17);
            this.label2.TabIndex = 24;
            this.label2.Text = "Profit";
            // 
            // CashFlowReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(827, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.lblSalesCashOut);
            this.Controls.Add(this.lblSalesProfit);
            this.Controls.Add(this.lblSalesCashIn);
            this.Controls.Add(this.lblTotalProfit);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblTotalCashOut);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTotalCashIn);
            this.Controls.Add(this.label1);
            this.Name = "CashFlowReport";
            this.Text = "CashFlowReport";
            this.Load += new System.EventHandler(this.CashFlowReport_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalCashIn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalCashOut;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotalProfit;
        private System.Windows.Forms.Label lblSalesCashIn;
        private System.Windows.Forms.Label lblSalesProfit;
        private System.Windows.Forms.Label lblSalesCashOut;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
    }
}