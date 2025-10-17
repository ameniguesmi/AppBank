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
    public partial class BalanceForm : Form
    {
        

        public BalanceForm()
        {
            InitializeComponent();
            LoadAccounts();
        }

        private void LoadAccounts()
        {
            DataTable dt = DatabaseHelper.GetData("SELECT AccountID, AccountNumber FROM Accounts");
            cmbAccount.DisplayMember = "AccountNumber";
            cmbAccount.ValueMember = "AccountID";
            cmbAccount.DataSource = dt;
        }

        private void cmbAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            int accountId = (int)cmbAccount.SelectedValue;
            DataTable dt = DatabaseHelper.GetData("SELECT CurrentBalance FROM Accounts WHERE AccountID=@AccountID",
                new SqlParameter[] { new SqlParameter("@AccountID", accountId) });
            lblBalance.Text = dt.Rows[0]["CurrentBalance"].ToString();
        }
        private void BalanceForm_Load(object sender, EventArgs e)
        {

        }

        
    }
}
