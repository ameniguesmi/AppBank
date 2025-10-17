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
    public partial class TransactionForm : Form
    {
        public TransactionForm()
        {
            InitializeComponent();
            LoadAccounts();
            LoadTransactions();
        }
        private void LoadAccounts()
        {
            DataTable dt = DatabaseHelper.GetData("SELECT AccountID, AccountNumber FROM Accounts");
            cmbAccount.DisplayMember = "AccountNumber";
            cmbAccount.ValueMember = "AccountID";
            cmbAccount.DataSource = dt;
        }

        private void LoadTransactions()
        {
            string query = @"SELECT t.TransactionID, t.Date, t.Amount, t.Purpose, t.IBAN, t.TransactionNumber, t.Type, 
                         a.AccountNumber FROM Transactions t INNER JOIN Accounts a ON t.AccountID = a.AccountID";
            dataGridViewTransactions.DataSource = DatabaseHelper.GetData(query);
        }
        private string GenerateTransactionNumber()
        {
            return "TX" + DateTime.Now.Ticks.ToString().Substring(10);
        }
        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            int accountId = (int)cmbAccount.SelectedValue;
            decimal amount = decimal.Parse(txtAmount.Text);
            string purpose = txtPurpose.Text;
            string iban = txtIBAN.Text;
            string type = cmbType.SelectedItem.ToString();
            string transactionNumber = GenerateTransactionNumber();
            DateTime date = dtpDate.Value;

            string query = @"INSERT INTO Transactions (AccountID, Date, Amount, Purpose, IBAN, TransactionNumber, Type)
                         VALUES (@AccountID,@Date,@Amount,@Purpose,@IBAN,@TransactionNumber,@Type)";
            SqlParameter[] parameters = {
            new SqlParameter("@AccountID", accountId),
            new SqlParameter("@Date", date),
            new SqlParameter("@Amount", amount),
            new SqlParameter("@Purpose", purpose),
            new SqlParameter("@IBAN", iban),
            new SqlParameter("@TransactionNumber", transactionNumber),
            new SqlParameter("@Type", type)
        };
            DatabaseHelper.ExecuteQuery(query, parameters);
            UpdateBalance(accountId, amount, type);
            LoadTransactions();
        }
        private void UpdateBalance(int accountId, decimal amount, string type)
        {
            DataTable dt = DatabaseHelper.GetData("SELECT CurrentBalance FROM Accounts WHERE AccountID=@AccountID",
                new SqlParameter[] { new SqlParameter("@AccountID", accountId) });
            decimal balance = (decimal)dt.Rows[0]["CurrentBalance"];

            if (type == "Deposit" || type == "Incoming") balance += amount;
            else if (type == "Withdrawal" || type == "Transfer") balance -= amount;

            DatabaseHelper.ExecuteQuery("UPDATE Accounts SET CurrentBalance=@Balance WHERE AccountID=@AccountID",
                new SqlParameter[] { new SqlParameter("@Balance", balance), new SqlParameter("@AccountID", accountId) });
        }

        private void btnDeleteTransaction_Click(object sender, EventArgs e)
        {
            if (dataGridViewTransactions.SelectedRows.Count == 0) return;

            int transactionId = (int)dataGridViewTransactions.SelectedRows[0].Cells["TransactionID"].Value;

            string query = "DELETE FROM Transactions WHERE TransactionID=@ID";
            SqlParameter[] parameters = { new SqlParameter("@ID", transactionId) };

            DatabaseHelper.ExecuteQuery(query, parameters);

            MessageBox.Show("Transaction deleted without affecting balance.");
            LoadTransactions(); // Refresh grid
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {

        }
    }
}
