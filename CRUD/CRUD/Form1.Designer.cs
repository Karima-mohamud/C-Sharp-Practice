namespace CRUD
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
            this.lblid = new System.Windows.Forms.Label();
            this.txtid = new System.Windows.Forms.TextBox();
            this.lblname = new System.Windows.Forms.Label();
            this.lblage = new System.Windows.Forms.Label();
            this.lblmobile = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtage = new System.Windows.Forms.TextBox();
            this.txtmobile = new System.Windows.Forms.TextBox();
            this.btnread = new System.Windows.Forms.Button();
            this.btnindert = new System.Windows.Forms.Button();
            this.btnubdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblid
            // 
            this.lblid.Location = new System.Drawing.Point(42, 53);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(111, 23);
            this.lblid.TabIndex = 0;
            this.lblid.Text = "ID :";
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(267, 53);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(226, 26);
            this.txtid.TabIndex = 1;
            // 
            // lblname
            // 
            this.lblname.Location = new System.Drawing.Point(42, 113);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(111, 23);
            this.lblname.TabIndex = 2;
            this.lblname.Text = "Full Name :";
            // 
            // lblage
            // 
            this.lblage.Location = new System.Drawing.Point(42, 173);
            this.lblage.Name = "lblage";
            this.lblage.Size = new System.Drawing.Size(111, 23);
            this.lblage.TabIndex = 3;
            this.lblage.Text = "Age  :";
            // 
            // lblmobile
            // 
            this.lblmobile.Location = new System.Drawing.Point(42, 233);
            this.lblmobile.Name = "lblmobile";
            this.lblmobile.Size = new System.Drawing.Size(111, 23);
            this.lblmobile.TabIndex = 4;
            this.lblmobile.Text = "Mobile :";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(267, 113);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(226, 26);
            this.txtname.TabIndex = 6;
            // 
            // txtage
            // 
            this.txtage.Location = new System.Drawing.Point(267, 173);
            this.txtage.Name = "txtage";
            this.txtage.Size = new System.Drawing.Size(226, 26);
            this.txtage.TabIndex = 7;
            // 
            // txtmobile
            // 
            this.txtmobile.Location = new System.Drawing.Point(267, 230);
            this.txtmobile.Name = "txtmobile";
            this.txtmobile.Size = new System.Drawing.Size(226, 26);
            this.txtmobile.TabIndex = 8;
            // 
            // btnread
            // 
            this.btnread.Location = new System.Drawing.Point(267, 321);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(104, 46);
            this.btnread.TabIndex = 9;
            this.btnread.Text = "Read";
            this.btnread.UseVisualStyleBackColor = true;
            this.btnread.Click += new System.EventHandler(this.btnread_Click);
            // 
            // btnindert
            // 
            this.btnindert.Location = new System.Drawing.Point(423, 321);
            this.btnindert.Name = "btnindert";
            this.btnindert.Size = new System.Drawing.Size(104, 46);
            this.btnindert.TabIndex = 10;
            this.btnindert.Text = "Insert";
            this.btnindert.UseVisualStyleBackColor = true;
            this.btnindert.Click += new System.EventHandler(this.btnindert_Click);
            // 
            // btnubdate
            // 
            this.btnubdate.Location = new System.Drawing.Point(587, 321);
            this.btnubdate.Name = "btnubdate";
            this.btnubdate.Size = new System.Drawing.Size(104, 46);
            this.btnubdate.TabIndex = 11;
            this.btnubdate.Text = "Update";
            this.btnubdate.UseVisualStyleBackColor = true;
            this.btnubdate.Click += new System.EventHandler(this.btnubdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(733, 321);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(104, 46);
            this.btndelete.TabIndex = 12;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(30, 406);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1109, 330);
            this.dataGridView1.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1274, 748);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnubdate);
            this.Controls.Add(this.btnindert);
            this.Controls.Add(this.btnread);
            this.Controls.Add(this.txtmobile);
            this.Controls.Add(this.txtage);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblmobile);
            this.Controls.Add(this.lblage);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.lblid);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "CRUD";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblage;
        private System.Windows.Forms.Label lblmobile;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtage;
        private System.Windows.Forms.TextBox txtmobile;
        private System.Windows.Forms.Button btnread;
        private System.Windows.Forms.Button btnindert;
        private System.Windows.Forms.Button btnubdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

