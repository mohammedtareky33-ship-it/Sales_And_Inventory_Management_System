namespace smallInventory.Login
{
    partial class CurrentUserScreen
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
            this.btnShowUpdate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.txtnewPassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ctrlUserInfo1 = new smallInventory.Users.Controllers.CtrlUserInfo();
            this.SuspendLayout();
            // 
            // btnShowUpdate
            // 
            this.btnShowUpdate.Location = new System.Drawing.Point(12, 407);
            this.btnShowUpdate.Name = "btnShowUpdate";
            this.btnShowUpdate.Size = new System.Drawing.Size(147, 23);
            this.btnShowUpdate.TabIndex = 1;
            this.btnShowUpdate.Text = "Update Password";
            this.btnShowUpdate.UseVisualStyleBackColor = true;
            this.btnShowUpdate.Click += new System.EventHandler(this.BtnShowUpdate_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(283, 513);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.Location = new System.Drawing.Point(332, 404);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(189, 24);
            this.txtCurrentPassword.TabIndex = 3;
            // 
            // txtnewPassword
            // 
            this.txtnewPassword.Location = new System.Drawing.Point(332, 454);
            this.txtnewPassword.Name = "txtnewPassword";
            this.txtnewPassword.Size = new System.Drawing.Size(189, 24);
            this.txtnewPassword.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(189, 410);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "Current Password:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(189, 461);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "new Password:";
            // 
            // ctrlUserInfo1
            // 
            this.ctrlUserInfo1.Location = new System.Drawing.Point(123, 30);
            this.ctrlUserInfo1.Name = "ctrlUserInfo1";
            this.ctrlUserInfo1.Size = new System.Drawing.Size(525, 347);
            this.ctrlUserInfo1.TabIndex = 0;
            this.ctrlUserInfo1.User = null;
            this.ctrlUserInfo1.Load += new System.EventHandler(this.CtrlUserInfo1_Load);
            // 
            // CurrentUserScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 548);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtnewPassword);
            this.Controls.Add(this.txtCurrentPassword);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnShowUpdate);
            this.Controls.Add(this.ctrlUserInfo1);
            this.Name = "CurrentUserScreen";
            this.Text = "CurrentUserScreen";
            this.Load += new System.EventHandler(this.CurrentUserScreen_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Users.Controllers.CtrlUserInfo ctrlUserInfo1;
        private System.Windows.Forms.Button btnShowUpdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.TextBox txtnewPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}