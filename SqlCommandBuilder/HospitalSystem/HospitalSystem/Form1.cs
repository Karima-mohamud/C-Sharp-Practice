using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalSystem
{
    public partial class Form1 : Form
    {
        SqlConnection connection;
        SqlDataAdapter adapter;
        SqlCommandBuilder builder;
        DataTable table;
        public Form1()
        {
            InitializeComponent();
            // create database connection 
            connection = new SqlConnection(@"Data Source=DESKTOP-PED99CL\SQLEXPRESS;
            Initial Catalog=HOSPITAL;
            Integrated Security=True");

            btnload.Click += btnload_Click;
            btnsave.Click += btnsave_Click;
            btnclear.Click += btnclear_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnload_Click(object sender, EventArgs e)
        {
            try
            {
                // create  data table
                table = new DataTable();

                //create data adapter
                adapter = new SqlDataAdapter(
                    "SELECT * FROM patient", connection);
                adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                //create comman builder
                builder = new SqlCommandBuilder(adapter);

                //filling the data table
                adapter.Fill(table);

                dgvPatients.DataSource = table;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (table == null)
                {
                    MessageBox.Show("Please load records first.");
                    return;
                }

                // Add a new patient 
                if (txtid.Text != "")
                {
                    //create empty row
                    DataRow newRow = table.NewRow();

                    newRow["patientID"] = int.Parse(txtid.Text);

                    newRow["patientName"] = txtname.Text;

                    newRow["age"] = int.Parse(txtage.Text);
                    newRow["phone"] = txtphone.Text;
                    //adding to the table
                    table.Rows.Add(newRow);

                }
                // Save 
                adapter.Update(table);

                MessageBox.Show("Changes saved successfully.");

                // Display updated records
                table.Clear();
                adapter.Fill(table);

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();

        }
        public void ClearFields()
        {
            txtid.Clear();
            txtname.Clear();
            txtage.Clear();
            txtphone.Clear();
        }

    }
}
