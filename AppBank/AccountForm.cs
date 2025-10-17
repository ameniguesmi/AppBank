using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppBank
{
    public partial class AccountForm : Form
    {
        public AccountForm()
        {
            InitializeComponent();
            LoadCustomers();
            LoadAccounts();
        }
        private void LoadCustomers()
        {
            DataTable dt = DatabaseHelper.GetData("SELECT CustomerID, FirstName + ' ' + LastName AS FullName FROM Customers");
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "CustomerID";
            cmbCustomer.DataSource = dt;
        }
        private void LoadAccounts()
        {
            string query = @"SELECT a.AccountID, a.AccountNumber, c.FirstName + ' ' + c.LastName AS CustomerName, 
                                a.OpeningBalance, a.CurrentBalance
                         FROM Accounts a
                         INNER JOIN Customers c ON a.CustomerID = c.CustomerID";
            dataGridViewAccounts.DataSource = DatabaseHelper.GetData(query);
        }
        private string GenerateUniqueAccountNumber()
        {
            return "AC" + DateTime.Now.Ticks.ToString().Substring(10); 
        }
        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            int customerId = (int)cmbCustomer.SelectedValue;
            decimal openingBalance = decimal.Parse(txtOpeningBalance.Text);
            string accountNumber = GenerateUniqueAccountNumber();

            string query = @"INSERT INTO Accounts (AccountNumber, CustomerID, OpeningBalance, CurrentBalance)
                         VALUES (@AccountNumber, @CustomerID, @OpeningBalance, @CurrentBalance)";

            SqlParameter[] parameters = {
            new SqlParameter("@AccountNumber", accountNumber),
            new SqlParameter("@CustomerID", customerId),
            new SqlParameter("@OpeningBalance", openingBalance),
            new SqlParameter("@CurrentBalance", openingBalance)
        };

            DatabaseHelper.ExecuteQuery(query, parameters);
            LoadAccounts();
            txtOpeningBalance.Clear();
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            if (dataGridViewAccounts.SelectedRows.Count == 0) return;

            int accountId = Convert.ToInt32(dataGridViewAccounts.SelectedRows[0].Cells["AccountID"].Value);
            string query = "DELETE FROM Accounts WHERE AccountID=@AccountID";
            DatabaseHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@AccountID", accountId) });
            LoadAccounts();
        }
       

        private int GetCustomerIDFromRow()
        {
            return Convert.ToInt32(dataGridViewAccounts.SelectedRows[0].Cells["CustomerID"].Value);
        }

        private void dataGridViewAccounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewAccounts.SelectedRows.Count == 0) return;

            txtOpeningBalance.Text = dataGridViewAccounts.SelectedRows[0].Cells["OpeningBalance"].Value.ToString();
            cmbCustomer.SelectedValue = GetCustomerIDFromRow();
        }

        
    }
}
