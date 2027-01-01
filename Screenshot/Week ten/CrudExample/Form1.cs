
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

namespace CrudExample
{
    public partial class Form1 : Form
    {
        string connection = "Data Source=Desktop;Initial Catalog=YourDatabaseName;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connection);
            conn.Open();

            // create query
            string query = "INSERT INTO Students values (@id,@fullname,@Mobile)";

            // using sql commands
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", textBox1.Text);
            cmd.Parameters.AddWithValue("@fullname", textBox2.Text);
            cmd.Parameters.AddWithValue("@Mobile", textBox3.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Waala xareeyay xogtaan");

            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // sql connection
            SqlConnection conn = new SqlConnection(connection);

            // create sql query
            string query = "SELECT * FROM Students";

            // load sql query
            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            // create DataTable
            DataTable dt = new DataTable();

            da.Fill(dt);

            // display
            dataGridView1.DataSource = dt;

            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connection);
            conn.Open();

            // create query
            string query = "Update Students set fullname=@fullname, Mobile=@Mobile where id=@id";

            // using sql commands
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", textBox1.Text);
            cmd.Parameters.AddWithValue("@fullname", textBox2.Text);
            cmd.Parameters.AddWithValue("@Mobile", textBox3.Text);

           int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("Xogta waa la cusbooneysiiyay");
            }
            else
            {
                MessageBox.Show("Ma jiro xog la cusbooneysiiyay");
            }

            conn.Close();
        }
    }
}
