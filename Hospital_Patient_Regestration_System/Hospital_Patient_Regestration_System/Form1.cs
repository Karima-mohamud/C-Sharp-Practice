using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Patient_Regestration_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            try
            {
                //creating variables
                String name = textname.Text;
                int id;
                int age;
                String Gender = "";
                //validating 
                if (!int.TryParse(textid.Text, out id))
                {
                    MessageBox.Show("Id   must be numeric integer");
                }
                else if (!int.TryParse(textage.Text, out age) || (age < 1))
                {
                    MessageBox.Show("Age can not be less than 1");
                }
                else if (id < 0)
                {
                    MessageBox.Show("Id must be non negative number ");
                }
                else if (radmale.Checked == false && radfemale.Checked == false)
                {
                    MessageBox.Show("Please select agender ");
                }
                else 
                {
                    if (radmale.Checked)
                    {
                        Gender = "Male";
                    }
                    else if (radfemale.Checked)
                    {
                        Gender = "Female";
                    }
                    //regestring into file
                    StreamWriter writer;
                    writer = File.AppendText(@"C:\Users\SMRC\OneDrive\Documents\Patient.txt");
                    writer.WriteLine( id +" - "+ name +" - "+ age +" - "+Gender);
                    //closing
                    writer.Close();
                   


                }

            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnview_Click(object sender, EventArgs e)
        {
            //reading
            StreamReader reader;
            reader = File.OpenText(@"C:\Users\SMRC\OneDrive\Documents\Patient.txt");
            string line;
            while(reader.EndOfStream == false)
            {
                line = reader.ReadLine();
                //adding to the list 
                Result.Items.Add(line);
            }
            //closing
            reader.Close();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            //clearing text box ,list box and label and radio button
            textid.Clear();
            textage.Clear();
            textname.Clear();
            lblcount.Text = string.Empty;
            Result.Items.Clear();
            radmale.Checked = false;
            radfemale.Checked = false;
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            //closing the file 
            this.Close();
        }

        private void btncount_Click(object sender, EventArgs e)
        {
            //counting
            int count = Result.Items.Count;
            lblcount.Text = count.ToString();
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            //removing
            int selected = Result.SelectedIndex;
            if (selected != -1) { 
                Result.Items.RemoveAt(selected);
                MessageBox.Show("Removed Succesfully");
            
            }
            else
            {
                MessageBox.Show("Please select item");
            }
        }
    }
}
