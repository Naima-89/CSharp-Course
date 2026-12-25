using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Lab_assignment
{
    public partial class AccountsForm : Form
    {
        public AccountsForm()
        {
            InitializeComponent();

            //show the current date
           
        }

        //prepare sqlconnection string
        SqlConnection cnn = new SqlConnection("data source=.\\SQLEXPRESS;initial catalog=LabPracticeDB;integrated security=true");

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                cnn.Open();
                SqlCommand cmd = new SqlCommand("insert into Accounts (FullName,Deposit,DateOfBirth) values (@FullName,@Deposit,getdate())", cnn);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Deposit", txtDeposit.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Inserted");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            cnn.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                cnn.Open();
                SqlCommand cmd = new SqlCommand("update Accounts set FullName =@FullName,Deposit =@Deposit,DateOfBirth =@DateOfBirth where AccId =@AccId", cnn);
                cmd.Parameters.AddWithValue("@AccId", txtAccId.Text);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Deposit", txtDeposit.Text);
                cmd.Parameters.AddWithValue("@DateOfBirth", txtDate.Text);
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Record Updated");
                else
                    MessageBox.Show("Record Not Found");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            cnn.Close();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from Accounts", cnn);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            try
            {
                cnn.Open();
                SqlCommand cmd = new SqlCommand("select count(*) from Accounts", cnn);
                int count;
                count = (int)cmd.ExecuteScalar();
                MessageBox.Show("Total Count is " + count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            cnn.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                cnn.Open();
                SqlCommand cmd = new SqlCommand("delete from Accounts where AccId =@AccId", cnn);
                cmd.Parameters.AddWithValue("@AccId", txtAccId.Text);
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Deleted", "wala tiray");
                else
                    MessageBox.Show("Error", "kuma jiro");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            cnn.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void txtDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void AccountsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
