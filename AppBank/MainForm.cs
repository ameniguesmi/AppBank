using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppBank
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnManageTransactions_Click(object sender, EventArgs e)
        {
            TransactionForm tf = new TransactionForm();
            tf.ShowDialog();
        }

        private void btnManageAccounts_Click(object sender, EventArgs e)
        {
            AccountForm af = new AccountForm();
            af.ShowDialog();
        }

        private void btnManageCustomers_Click(object sender, EventArgs e)
        {
            CustomerForm cf = new CustomerForm();
            cf.ShowDialog();
        }

        private void btnManageBalance_Click(object sender, EventArgs e)
        {
            BalanceForm bf = new BalanceForm();
            bf.ShowDialog();
        }
    }
}
