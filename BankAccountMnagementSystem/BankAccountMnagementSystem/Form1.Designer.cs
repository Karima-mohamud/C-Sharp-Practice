namespace BankAccountMnagementSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpinfo = new System.Windows.Forms.GroupBox();
            this.lbltitle = new System.Windows.Forms.Label();
            this.lblid = new System.Windows.Forms.Label();
            this.txtid = new System.Windows.Forms.TextBox();
            this.lbldeposit = new System.Windows.Forms.Label();
            this.lblaccountname = new System.Windows.Forms.Label();
            this.lbldata = new System.Windows.Forms.Label();
            this.txtdeposit = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtdata = new System.Windows.Forms.TextBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btntotal = new System.Windows.Forms.Button();
            this.grprecords = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbltotalshow = new System.Windows.Forms.Label();
            this.lblcount = new System.Windows.Forms.Label();
            this.grpinfo.SuspendLayout();
            this.grprecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // grpinfo
            // 
            this.grpinfo.BackColor = System.Drawing.Color.LightBlue;
            this.grpinfo.Controls.Add(this.btntotal);
            this.grpinfo.Controls.Add(this.btnclear);
            this.grpinfo.Controls.Add(this.btndelete);
            this.grpinfo.Controls.Add(this.btnupdate);
            this.grpinfo.Controls.Add(this.btnsave);
            this.grpinfo.Controls.Add(this.txtdata);
            this.grpinfo.Controls.Add(this.txtname);
            this.grpinfo.Controls.Add(this.txtdeposit);
            this.grpinfo.Controls.Add(this.lbldata);
            this.grpinfo.Controls.Add(this.lblaccountname);
            this.grpinfo.Controls.Add(this.lbldeposit);
            this.grpinfo.Controls.Add(this.txtid);
            this.grpinfo.Controls.Add(this.lblid);
            this.grpinfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpinfo.Location = new System.Drawing.Point(31, 64);
            this.grpinfo.Name = "grpinfo";
            this.grpinfo.Size = new System.Drawing.Size(1223, 221);
            this.grpinfo.TabIndex = 0;
            this.grpinfo.TabStop = false;
            this.grpinfo.Text = "Account Information";
            // 
            // lbltitle
            // 
            this.lbltitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lbltitle.Location = new System.Drawing.Point(528, 19);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(544, 42);
            this.lbltitle.TabIndex = 1;
            this.lbltitle.Text = "Bank Account Management System";
            this.lbltitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.Location = new System.Drawing.Point(16, 28);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(137, 25);
            this.lblid.TabIndex = 0;
            this.lblid.Text = "Account ID : ";
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(235, 25);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(255, 26);
            this.txtid.TabIndex = 1;
            // 
            // lbldeposit
            // 
            this.lbldeposit.AutoSize = true;
            this.lbldeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldeposit.Location = new System.Drawing.Point(16, 82);
            this.lbldeposit.Name = "lbldeposit";
            this.lbldeposit.Size = new System.Drawing.Size(104, 25);
            this.lbldeposit.TabIndex = 2;
            this.lbldeposit.Text = "Deposit : ";
            // 
            // lblaccountname
            // 
            this.lblaccountname.AutoSize = true;
            this.lblaccountname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblaccountname.Location = new System.Drawing.Point(574, 28);
            this.lblaccountname.Name = "lblaccountname";
            this.lblaccountname.Size = new System.Drawing.Size(178, 25);
            this.lblaccountname.TabIndex = 2;
            this.lblaccountname.Text = "Account Name  : ";
            // 
            // lbldata
            // 
            this.lbldata.AutoSize = true;
            this.lbldata.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldata.Location = new System.Drawing.Point(588, 82);
            this.lbldata.Name = "lbldata";
            this.lbldata.Size = new System.Drawing.Size(159, 25);
            this.lbldata.TabIndex = 3;
            this.lbldata.Text = "Data Created : ";
            // 
            // txtdeposit
            // 
            this.txtdeposit.Location = new System.Drawing.Point(235, 83);
            this.txtdeposit.Name = "txtdeposit";
            this.txtdeposit.Size = new System.Drawing.Size(255, 26);
            this.txtdeposit.TabIndex = 4;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(749, 29);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(255, 26);
            this.txtname.TabIndex = 5;
            // 
            // txtdata
            // 
            this.txtdata.Location = new System.Drawing.Point(753, 81);
            this.txtdata.Name = "txtdata";
            this.txtdata.Size = new System.Drawing.Size(255, 26);
            this.txtdata.TabIndex = 6;
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.DarkCyan;
            this.btnsave.Location = new System.Drawing.Point(45, 152);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(128, 42);
            this.btnsave.TabIndex = 2;
            this.btnsave.Text = "Save";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.DarkCyan;
            this.btnupdate.Location = new System.Drawing.Point(235, 152);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(128, 42);
            this.btnupdate.TabIndex = 7;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.DarkCyan;
            this.btndelete.Location = new System.Drawing.Point(440, 152);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(128, 42);
            this.btndelete.TabIndex = 3;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.DarkCyan;
            this.btnclear.Location = new System.Drawing.Point(650, 152);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(128, 42);
            this.btnclear.TabIndex = 3;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btntotal
            // 
            this.btntotal.BackColor = System.Drawing.Color.DarkCyan;
            this.btntotal.Location = new System.Drawing.Point(852, 152);
            this.btntotal.Name = "btntotal";
            this.btntotal.Size = new System.Drawing.Size(128, 42);
            this.btntotal.TabIndex = 3;
            this.btntotal.Text = "Total Count";
            this.btntotal.UseVisualStyleBackColor = false;
            this.btntotal.Click += new System.EventHandler(this.btntotal_Click);
            // 
            // grprecords
            // 
            this.grprecords.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grprecords.Controls.Add(this.dataGridView1);
            this.grprecords.Location = new System.Drawing.Point(31, 393);
            this.grprecords.Name = "grprecords";
            this.grprecords.Size = new System.Drawing.Size(1242, 259);
            this.grprecords.TabIndex = 2;
            this.grprecords.TabStop = false;
            this.grprecords.Text = "Account Records";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 25);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1230, 228);
            this.dataGridView1.TabIndex = 3;
            // 
            // lbltotalshow
            // 
            this.lbltotalshow.AutoSize = true;
            this.lbltotalshow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalshow.Location = new System.Drawing.Point(879, 326);
            this.lbltotalshow.Name = "lbltotalshow";
            this.lbltotalshow.Size = new System.Drawing.Size(107, 20);
            this.lbltotalshow.TabIndex = 3;
            this.lbltotalshow.Text = "Total Count:";
            // 
            // lblcount
            // 
            this.lblcount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcount.Location = new System.Drawing.Point(1002, 326);
            this.lblcount.Name = "lblcount";
            this.lblcount.Size = new System.Drawing.Size(187, 42);
            this.lblcount.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(1549, 664);
            this.Controls.Add(this.lblcount);
            this.Controls.Add(this.lbltotalshow);
            this.Controls.Add(this.grprecords);
            this.Controls.Add(this.lbltitle);
            this.Controls.Add(this.grpinfo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.grpinfo.ResumeLayout(false);
            this.grpinfo.PerformLayout();
            this.grprecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpinfo;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.TextBox txtdata;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtdeposit;
        private System.Windows.Forms.Label lbldata;
        private System.Windows.Forms.Label lblaccountname;
        private System.Windows.Forms.Label lbldeposit;
        private System.Windows.Forms.Button btntotal;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.GroupBox grprecords;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbltotalshow;
        private System.Windows.Forms.Label lblcount;
    }
}

