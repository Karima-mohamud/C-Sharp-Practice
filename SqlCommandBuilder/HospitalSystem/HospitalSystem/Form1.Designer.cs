namespace HospitalSystem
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
            this.grpboxpatient = new System.Windows.Forms.GroupBox();
            this.lbltitle = new System.Windows.Forms.Label();
            this.lblid = new System.Windows.Forms.Label();
            this.txtid = new System.Windows.Forms.TextBox();
            this.lblage = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.lblphone = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtage = new System.Windows.Forms.TextBox();
            this.txtphone = new System.Windows.Forms.TextBox();
            this.btnload = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.grpboxpatient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.SuspendLayout();
            // 
            // grpboxpatient
            // 
            this.grpboxpatient.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.grpboxpatient.Controls.Add(this.txtphone);
            this.grpboxpatient.Controls.Add(this.txtage);
            this.grpboxpatient.Controls.Add(this.txtname);
            this.grpboxpatient.Controls.Add(this.txtid);
            this.grpboxpatient.Controls.Add(this.lblphone);
            this.grpboxpatient.Controls.Add(this.lblname);
            this.grpboxpatient.Controls.Add(this.lblage);
            this.grpboxpatient.Controls.Add(this.lblid);
            this.grpboxpatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxpatient.Location = new System.Drawing.Point(12, 72);
            this.grpboxpatient.Name = "grpboxpatient";
            this.grpboxpatient.Size = new System.Drawing.Size(649, 224);
            this.grpboxpatient.TabIndex = 0;
            this.grpboxpatient.TabStop = false;
            this.grpboxpatient.Text = "Patient Information";
            // 
            // lbltitle
            // 
            this.lbltitle.BackColor = System.Drawing.Color.Teal;
            this.lbltitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.Color.White;
            this.lbltitle.Location = new System.Drawing.Point(470, 9);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(439, 60);
            this.lbltitle.TabIndex = 1;
            this.lbltitle.Text = "Hospital System";
            this.lbltitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblid
            // 
            this.lblid.Font = new System.Drawing.Font("Poppins", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.Location = new System.Drawing.Point(15, 34);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(162, 33);
            this.lblid.TabIndex = 0;
            this.lblid.Text = "Pateint ID : ";
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(218, 41);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(221, 26);
            this.txtid.TabIndex = 1;
            // 
            // lblage
            // 
            this.lblage.Font = new System.Drawing.Font("Poppins", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblage.Location = new System.Drawing.Point(15, 130);
            this.lblage.Name = "lblage";
            this.lblage.Size = new System.Drawing.Size(162, 33);
            this.lblage.TabIndex = 1;
            this.lblage.Text = "Pateint Age: ";
            // 
            // lblname
            // 
            this.lblname.Font = new System.Drawing.Font("Poppins", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.Location = new System.Drawing.Point(15, 82);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(162, 33);
            this.lblname.TabIndex = 2;
            this.lblname.Text = "Pateint Name : ";
            // 
            // lblphone
            // 
            this.lblphone.Font = new System.Drawing.Font("Poppins", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblphone.Location = new System.Drawing.Point(15, 178);
            this.lblphone.Name = "lblphone";
            this.lblphone.Size = new System.Drawing.Size(162, 33);
            this.lblphone.TabIndex = 3;
            this.lblphone.Text = "Pateint Phone  : ";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(218, 89);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(221, 26);
            this.txtname.TabIndex = 4;
            // 
            // txtage
            // 
            this.txtage.Location = new System.Drawing.Point(218, 137);
            this.txtage.Name = "txtage";
            this.txtage.Size = new System.Drawing.Size(221, 26);
            this.txtage.TabIndex = 2;
            // 
            // txtphone
            // 
            this.txtphone.Location = new System.Drawing.Point(218, 183);
            this.txtphone.Name = "txtphone";
            this.txtphone.Size = new System.Drawing.Size(221, 26);
            this.txtphone.TabIndex = 2;
            // 
            // btnload
            // 
            this.btnload.Location = new System.Drawing.Point(328, 329);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(115, 47);
            this.btnload.TabIndex = 2;
            this.btnload.Text = "Load";
            this.btnload.UseVisualStyleBackColor = true;
            this.btnload.Click += new System.EventHandler(this.btnload_Click);
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(482, 329);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(115, 47);
            this.btnsave.TabIndex = 3;
            this.btnsave.Text = "Save ";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // btnclear
            // 
            this.btnclear.Location = new System.Drawing.Point(640, 329);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(115, 47);
            this.btnclear.TabIndex = 5;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // dgvPatients
            // 
            this.dgvPatients.AllowUserToAddRows = false;
            this.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatients.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatients.Location = new System.Drawing.Point(12, 410);
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPatients.RowHeadersWidth = 62;
            this.dgvPatients.RowTemplate.Height = 28;
            this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.Size = new System.Drawing.Size(869, 318);
            this.dgvPatients.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1296, 740);
            this.Controls.Add(this.dgvPatients);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.btnload);
            this.Controls.Add(this.lbltitle);
            this.Controls.Add(this.grpboxpatient);
            this.Name = "Form1";
            this.Text = "Hospital";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpboxpatient.ResumeLayout(false);
            this.grpboxpatient.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpboxpatient;
        private System.Windows.Forms.Label lblphone;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblage;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.TextBox txtphone;
        private System.Windows.Forms.TextBox txtage;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Button btnload;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.DataGridView dgvPatients;
    }
}

