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
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {

        }
        private void LoadCustomers()
        {
            dataGridViewCustomers.DataSource = DatabaseHelper.GetData("SELECT * FROM Customers");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Customers (FirstName, LastName, Street, HouseNumber, ZipCode, City, PhoneNumber, Email) " +
                           "VALUES (@FirstName,@LastName,@Street,@HouseNumber,@ZipCode,@City,@PhoneNumber,@Email)";
            SqlParameter[] parameters = {
            new SqlParameter("@FirstName", txtFirstName.Text),
            new SqlParameter("@LastName", txtLastName.Text),
            new SqlParameter("@Street", txtStreet.Text),
            new SqlParameter("@HouseNumber", txtHouseNumber.Text),
            new SqlParameter("@ZipCode", txtZipCode.Text),
            new SqlParameter("@City", txtCity.Text),
            new SqlParameter("@PhoneNumber", txtPhone.Text),
            new SqlParameter("@Email", txtEmail.Text)
        };
            DatabaseHelper.ExecuteQuery(query, parameters);
            LoadCustomers();
            ClearFields();
        }
        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewCustomers.SelectedRows.Count == 0) return;
            DataGridViewRow row = dataGridViewCustomers.SelectedRows[0];

            int id = (int)row.Cells["CustomerID"].Value;
            byte[] version = (byte[])row.Cells["RowVersion"].Value;

            string query = @"UPDATE Customers SET 
            FirstName=@FirstName, LastName=@LastName, Street=@Street, HouseNumber=@HouseNumber,
            ZipCode=@ZipCode, City=@City, PhoneNumber=@Phone, Email=@Email
            WHERE CustomerID=@ID AND RowVersion=@Version";

            SqlParameter[] p = {
            new SqlParameter("@FirstName", txtFirstName.Text),
            new SqlParameter("@LastName", txtLastName.Text),
            new SqlParameter("@Street", txtStreet.Text),
            new SqlParameter("@HouseNumber", txtHouseNumber.Text),
            new SqlParameter("@ZipCode", txtZipCode.Text),
            new SqlParameter("@City", txtCity.Text),
            new SqlParameter("@Phone", txtPhone.Text),
            new SqlParameter("@Email", txtEmail.Text),
            new SqlParameter("@ID", id),
            new SqlParameter("@Version", version)
        };

            DatabaseHelper.ExecuteQuery(query, p);
            

            LoadCustomers();
        }
        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewCustomers.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridViewCustomers.SelectedRows[0].Cells["CustomerID"].Value);
            string query = "DELETE FROM Customers WHERE CustomerID=@CustomerID";
            DatabaseHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@CustomerID", id) });
            LoadCustomers();
            ClearFields();
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtStreet.Clear();
            txtHouseNumber.Clear();
            txtZipCode.Clear();
            txtCity.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }
        

        private void dataGridViewCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewCustomers.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridViewCustomers.SelectedRows[0];
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            txtStreet.Text = row.Cells["Street"].Value.ToString();
            txtHouseNumber.Text = row.Cells["HouseNumber"].Value.ToString();
            txtZipCode.Text = row.Cells["ZipCode"].Value.ToString();
            txtCity.Text = row.Cells["City"].Value.ToString();
            txtPhone.Text = row.Cells["PhoneNumber"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
        }

        
    }
}
