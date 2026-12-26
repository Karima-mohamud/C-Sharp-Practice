using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankAccountMnagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //create the connection

        SqlConnection connection = new SqlConnection("data source=DESKTOP-PED99CL\\SQLEXPRESS; Initial Catalog=BANKK; Integrated Security = True");


        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validating the deposit
                if (!decimal.TryParse(txtdeposit.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0");
                    return;
                }
                else
                {
                    String query;

                    if (txtdata.Text == "")
                    {
                        query = "INSERT INTO Accounts(FullName, Deposit) VALUES(@FullName, @Deposit)";
                    }
                    else
                    {
                        query = "INSERT INTO Accounts(FullName, Deposit, DateOfCreateAccount) VALUES(@FullName, @Deposit, @DateOfCreateAccount)";
                    }

                    // Open connection
                    connection.Open();

                    // Command
                    SqlCommand cmd = new SqlCommand(query, connection);

                    // Add parameters
                    cmd.Parameters.AddWithValue("@FullName", txtname.Text);
                    cmd.Parameters.AddWithValue("@Deposit", amount);

                    // Add date only if user entered it
                    if (txtdata.Text != "")
                    {


                        cmd.Parameters.AddWithValue("@DateOfCreateAccount", txtdata.Text);
                    }

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Waa la xareeye xogtaas");

                    connection.Close();

                    // Display records
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Accounts", connection);

                    DataSet ds = new DataSet();
                    adapter.Fill(ds);

                    dataGridView1.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }



        }

        private void btnupdate_Click(object sender, EventArgs e)
        {


            try
            {
                // Check ID
                if (!int.TryParse(txtid.Text, out int id))
                {
                    MessageBox.Show("Please enter a valid Account ID");
                    return;
                }

                // Validate deposit
                if (!decimal.TryParse(txtdeposit.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0");
                    return;
                }

                String query;

                if (txtdata.Text == "")
                {
                    query = "UPDATE Accounts SET FullName=@FullName, Deposit=@Deposit, DateOfCreateAccount=GETDATE() WHERE AccountID=@ID";
                }
                else
                {
                    query = "UPDATE Accounts SET FullName=@FullName, Deposit=@Deposit, DateOfCreateAccount=@Date WHERE AccountID=@ID";
                }

                // Open connection
                connection.Open();

                // Create command
                SqlCommand cmd = new SqlCommand(query, connection);

                // Add parameters
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@FullName", txtname.Text);
                cmd.Parameters.AddWithValue("@Deposit", amount);

                // Add date only if user entered it
                if (txtdata.Text != "")
                {
                    if (!DateTime.TryParse(txtdata.Text, out DateTime date))
                    {
                        MessageBox.Show("Please enter a valid date");
                        connection.Close();
                        return;
                    }

                    cmd.Parameters.AddWithValue("@Date", date);
                }

                // Execute query
                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Updated successfully");
                }
                else
                {
                    MessageBox.Show("Account ID not found");
                }

                connection.Close();

                // Refresh DataGridView
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Accounts", connection);

                DataSet ds = new DataSet();
                adapter.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);


            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Check ID
                if (txtid.Text == "")
                {
                    MessageBox.Show("Please enter Account ID");
                    return;
                }

                else
                {
                    int id = int.Parse(txtid.Text);
                    //opening connection
                    connection.Open();
                    String query;
                    //create sql command
                    SqlCommand cmd = new SqlCommand("delete from Accounts where AccountID =@id", connection);
                    //add parameters
                    cmd.Parameters.AddWithValue("@id",id);
                    //execute query 
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Account deleted successfully");

                    }
                    else
                    {
                        MessageBox.Show("Account ID not found");
                    }
                    //close connection
                    connection.Close();
                    // refresh  DataGridView
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Accounts", connection);

                    DataSet ds = new DataSet();

                    adapter.Fill(ds);

                    dataGridView1.DataSource = ds.Tables[0];


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
             }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            //clearing
            txtid.Clear();
            txtname.Clear();
            txtdata.Clear();
            txtdeposit.Clear();
            dataGridView1.ClearSelection();
            lblcount.Text = "";
        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            try
            {
                //opening connection
                connection.Open();
                String query = "SELECT COUNT(*) FROM Accounts";
                SqlCommand cmd = new SqlCommand(query, connection);
                //create variable to store count
                int count = (int)cmd.ExecuteScalar();
                //displaying
                lblcount.Text = count.ToString();
                //closing the connection 
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}
