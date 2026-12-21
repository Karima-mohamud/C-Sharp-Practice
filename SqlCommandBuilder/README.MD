# SqlCommandBuilder in ADO.NET

## 1. Introduction

`SqlCommandBuilder` is a class in ADO.NET that automatically generates SQL commands for inserting, updating, and deleting records in a database.

Its main purpose is to reduce the amount of SQL code programmers need to write.

It works together with the `SqlDataAdapter` and is mainly used in disconnected mode.

## 2. How Does SqlCommandBuilder Work?

SqlCommandBuilder works with a SqlDataAdapter to generate SQL commands automatically.

The process is:

1. Establish a connection to the SQL Server database.
2. Create a SqlDataAdapter using a SELECT statement.
3. Create a SqlCommandBuilder using the DataAdapter.
4. Use the Fill() method to retrieve records into a DataTable.
5. Make changes to the DataTable, such as inserting, updating, or deleting records.
6. Use the Update() method of the DataAdapter to save changes to the database.

The CommandBuilder automatically generates the required SQL statements.

## 3. Main Functions

SqlCommandBuilder automatically generates three SQL commands:

- **INSERT:** Adds new records to the database.
- **UPDATE:** Modifies existing records.
- **DELETE:** Removes records from the database.

## 4. Requirements and Limitations

- It requires a SqlDataAdapter.
- The DataAdapter must have a SELECT statement.
- It works with a single database table.
- The table must have a primary key so that individual records can be identified.
- It automatically generates INSERT, UPDATE, and DELETE commands.

## 5. Practical Example
``` C Sharp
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
 ```

### screenshots
Screenshot 1: `Loading Patient Records`
![Load Button Screenshot](Screenshots/load.png)
This screenshot shows the application after clicking the Load button. The patient records are retrieved from the SQL Server database and displayed in the DataGridView.

creenshot 2: `Saving Patient Records`
![Save changes button screenshot](Screenshots/savechanges.png)
This screenshot shows the Save button and the application after saving changes to the patient records.

Screenshot 3: `Updated Database Records`
![Data base result Screenshot](Screenshots/Dataresultc#.png)
This screenshot shows the patient records stored in the SQL Server database after the changes were saved.


## 6. Conclusion

SqlCommandBuilder makes database programming easier by automatically generating SQL INSERT, UPDATE, and DELETE statements.

It reduces the amount of SQL code programmers need to write and works with SqlDataAdapter in ADO.NET's disconnected architecture.