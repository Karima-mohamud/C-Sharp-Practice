using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace CRUD
{
    public partial class Form1 : Form

    {
        
        
        SqlCommandBuilder builder;
        DataTable table;


        public Form1()
        {
            InitializeComponent();
            //connection = new SqlConnection(@"Data Source=DESKTOP-PED99CL\SQLEXPRESS;
            //Initial Catalog=Universityy;
            //Integrated Security=True");
        }
        //String constring = "data source=DESKTOP-PED99CL\\SQLEXPRESS;Initial Catalog=Universityy; Integrated Security=True";
        SqlConnection connection = new SqlConnection("data source=DESKTOP-PED99CL\\SQLEXPRESS;Initial Catalog=Universityy; Integrated Security=True");





        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {
                //sqlconnection
                //string query
                String query = "SELECT*FROM STUDENTS";
                //load data into sql adapter
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                //dataset or data table to store
                DataSet ds = new DataSet();

                //fill dataset data using fill method
                adapter.Fill(ds);

                //displaying data(datagridView)
                dataGridView1.DataSource = ds.Tables[0];

                

               
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnindert_Click(object sender, EventArgs e)
        {
            try
            {
                //create queery inser
                String query = "INSERT INTO STUDENTS VALUES(@stdid,@fuulName,@age,@mobile)";

                // connection open
                connection.Open();
                //sqlcommand
                SqlCommand cmd = new SqlCommand(query, connection);
                //reading data to store cmd
                cmd.Parameters.AddWithValue("@stdid", txtid.Text);
                cmd.Parameters.AddWithValue("@fuulName", txtname.Text);
                cmd.Parameters.AddWithValue("@age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Waa la xareeye xogtaas");
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnubdate_Click(object sender, EventArgs e)
        {
            try
            {
                //opening connection
                connection.Open();
                String query = "update STUDENTS set fuulName=@fuulName ,age=@age, mobile=@mobile where stdid=@stdid ";
                SqlCommand cmd = new SqlCommand(query, connection);
                //add parameters
                cmd.Parameters.AddWithValue("@stdid", txtid.Text);
                cmd.Parameters.AddWithValue("@fuulName", txtname.Text);
                cmd.Parameters.AddWithValue("@age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
                //execute query 
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student information updated successfully");
                //close connection
                connection.Close();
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
                //opening connection
                connection.Open();
                //creating query
                String query = "delete from STUDENTS where stdid=@stdid ";
                //create sql command
                SqlCommand cmd = new SqlCommand(query, connection);
                //add parameters
                cmd.Parameters.AddWithValue("@stdid", txtid.Text);
                //execute query 
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student deleted successfully");
                //close connection
                connection.Close();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
