namespace AppBank
{
    partial class MainForm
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
            this.btnManageCustomers = new System.Windows.Forms.Button();
            this.btnManageAccounts = new System.Windows.Forms.Button();
            this.btnManageTransactions = new System.Windows.Forms.Button();
            this.btnManageBalance = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnManageCustomers
            // 
            this.btnManageCustomers.Location = new System.Drawing.Point(32, 57);
            this.btnManageCustomers.Name = "btnManageCustomers";
            this.btnManageCustomers.Size = new System.Drawing.Size(291, 135);
            this.btnManageCustomers.TabIndex = 0;
            this.btnManageCustomers.Text = "btnManageCustomers";
            this.btnManageCustomers.UseVisualStyleBackColor = true;
            this.btnManageCustomers.Click += new System.EventHandler(this.btnManageCustomers_Click);
            // 
            // btnManageAccounts
            // 
            this.btnManageAccounts.Location = new System.Drawing.Point(482, 57);
            this.btnManageAccounts.Name = "btnManageAccounts";
            this.btnManageAccounts.Size = new System.Drawing.Size(283, 135);
            this.btnManageAccounts.TabIndex = 1;
            this.btnManageAccounts.Text = "btnManageAccounts";
            this.btnManageAccounts.UseVisualStyleBackColor = true;
            this.btnManageAccounts.Click += new System.EventHandler(this.btnManageAccounts_Click);
            // 
            // btnManageTransactions
            // 
            this.btnManageTransactions.Location = new System.Drawing.Point(32, 279);
            this.btnManageTransactions.Name = "btnManageTransactions";
            this.btnManageTransactions.Size = new System.Drawing.Size(291, 126);
            this.btnManageTransactions.TabIndex = 2;
            this.btnManageTransactions.Text = "btnManageTransactions";
            this.btnManageTransactions.UseVisualStyleBackColor = true;
            this.btnManageTransactions.Click += new System.EventHandler(this.btnManageTransactions_Click);
            // 
            // btnManageBalance
            // 
            this.btnManageBalance.Location = new System.Drawing.Point(482, 274);
            this.btnManageBalance.Name = "btnManageBalance";
            this.btnManageBalance.Size = new System.Drawing.Size(283, 137);
            this.btnManageBalance.TabIndex = 3;
            this.btnManageBalance.Text = "btnManageBalance";
            this.btnManageBalance.UseVisualStyleBackColor = true;
            this.btnManageBalance.Click += new System.EventHandler(this.btnManageBalance_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnManageBalance);
            this.Controls.Add(this.btnManageTransactions);
            this.Controls.Add(this.btnManageAccounts);
            this.Controls.Add(this.btnManageCustomers);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnManageCustomers;
        private System.Windows.Forms.Button btnManageAccounts;
        private System.Windows.Forms.Button btnManageTransactions;
        private System.Windows.Forms.Button btnManageBalance;
    }
}

