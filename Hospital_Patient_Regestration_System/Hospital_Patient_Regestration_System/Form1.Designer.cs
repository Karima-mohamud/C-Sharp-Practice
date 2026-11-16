namespace Hospital_Patient_Regestration_System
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
            this.lbltitle = new System.Windows.Forms.Label();
            this.grpatientinfo = new System.Windows.Forms.GroupBox();
            this.gropurecord = new System.Windows.Forms.GroupBox();
            this.lblid = new System.Windows.Forms.Label();
            this.textid = new System.Windows.Forms.TextBox();
            this.lblname = new System.Windows.Forms.Label();
            this.lblage = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textname = new System.Windows.Forms.TextBox();
            this.textage = new System.Windows.Forms.TextBox();
            this.radmale = new System.Windows.Forms.RadioButton();
            this.radfemale = new System.Windows.Forms.RadioButton();
            this.btnregister = new System.Windows.Forms.Button();
            this.btnview = new System.Windows.Forms.Button();
            this.btnremove = new System.Windows.Forms.Button();
            this.btncount = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnexit = new System.Windows.Forms.Button();
            this.Result = new System.Windows.Forms.ListBox();
            this.lblcountshow = new System.Windows.Forms.Label();
            this.lblcount = new System.Windows.Forms.Label();
            this.grpatientinfo.SuspendLayout();
            this.gropurecord.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbltitle
            // 
            this.lbltitle.BackColor = System.Drawing.Color.Navy;
            this.lbltitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.Color.White;
            this.lbltitle.Location = new System.Drawing.Point(247, 9);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(862, 61);
            this.lbltitle.TabIndex = 0;
            this.lbltitle.Text = "Hospital Patient Registration System";
            this.lbltitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // grpatientinfo
            // 
            this.grpatientinfo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpatientinfo.Controls.Add(this.radfemale);
            this.grpatientinfo.Controls.Add(this.radmale);
            this.grpatientinfo.Controls.Add(this.textage);
            this.grpatientinfo.Controls.Add(this.textname);
            this.grpatientinfo.Controls.Add(this.textid);
            this.grpatientinfo.Controls.Add(this.label1);
            this.grpatientinfo.Controls.Add(this.lblage);
            this.grpatientinfo.Controls.Add(this.lblname);
            this.grpatientinfo.Controls.Add(this.lblid);
            this.grpatientinfo.Location = new System.Drawing.Point(12, 77);
            this.grpatientinfo.Name = "grpatientinfo";
            this.grpatientinfo.Size = new System.Drawing.Size(486, 168);
            this.grpatientinfo.TabIndex = 1;
            this.grpatientinfo.TabStop = false;
            this.grpatientinfo.Text = "Patient Information";
            // 
            // gropurecord
            // 
            this.gropurecord.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.gropurecord.Controls.Add(this.lblcount);
            this.gropurecord.Controls.Add(this.lblcountshow);
            this.gropurecord.Controls.Add(this.Result);
            this.gropurecord.Location = new System.Drawing.Point(868, 90);
            this.gropurecord.Name = "gropurecord";
            this.gropurecord.Size = new System.Drawing.Size(556, 288);
            this.gropurecord.TabIndex = 0;
            this.gropurecord.TabStop = false;
            this.gropurecord.Text = "Patient Record";
            // 
            // lblid
            // 
            this.lblid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.Location = new System.Drawing.Point(17, 31);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(100, 23);
            this.lblid.TabIndex = 0;
            this.lblid.Text = "Patient ID: ";
            // 
            // textid
            // 
            this.textid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textid.Location = new System.Drawing.Point(213, 25);
            this.textid.Name = "textid";
            this.textid.Size = new System.Drawing.Size(258, 26);
            this.textid.TabIndex = 1;
            // 
            // lblname
            // 
            this.lblname.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.Location = new System.Drawing.Point(17, 65);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(157, 27);
            this.lblname.TabIndex = 2;
            this.lblname.Text = "Patient Name : ";
            // 
            // lblage
            // 
            this.lblage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblage.Location = new System.Drawing.Point(17, 92);
            this.lblage.Name = "lblage";
            this.lblage.Size = new System.Drawing.Size(157, 27);
            this.lblage.TabIndex = 3;
            this.lblage.Text = "Patient Age : ";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 27);
            this.label1.TabIndex = 4;
            this.label1.Text = "Gender : ";
            // 
            // textname
            // 
            this.textname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textname.Location = new System.Drawing.Point(213, 63);
            this.textname.Name = "textname";
            this.textname.Size = new System.Drawing.Size(258, 26);
            this.textname.TabIndex = 5;
            // 
            // textage
            // 
            this.textage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textage.Location = new System.Drawing.Point(213, 95);
            this.textage.Name = "textage";
            this.textage.Size = new System.Drawing.Size(258, 26);
            this.textage.TabIndex = 6;
            // 
            // radmale
            // 
            this.radmale.AutoSize = true;
            this.radmale.Location = new System.Drawing.Point(189, 127);
            this.radmale.Name = "radmale";
            this.radmale.Size = new System.Drawing.Size(68, 24);
            this.radmale.TabIndex = 7;
            this.radmale.TabStop = true;
            this.radmale.Text = "Male";
            this.radmale.UseVisualStyleBackColor = true;
            // 
            // radfemale
            // 
            this.radfemale.AutoSize = true;
            this.radfemale.Location = new System.Drawing.Point(345, 131);
            this.radfemale.Name = "radfemale";
            this.radfemale.Size = new System.Drawing.Size(87, 24);
            this.radfemale.TabIndex = 8;
            this.radfemale.TabStop = true;
            this.radfemale.Text = "Female";
            this.radfemale.UseVisualStyleBackColor = true;
            // 
            // btnregister
            // 
            this.btnregister.Location = new System.Drawing.Point(33, 408);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(170, 57);
            this.btnregister.TabIndex = 2;
            this.btnregister.Text = "Register Patient";
            this.btnregister.UseVisualStyleBackColor = true;
            this.btnregister.Click += new System.EventHandler(this.btnregister_Click);
            // 
            // btnview
            // 
            this.btnview.Location = new System.Drawing.Point(274, 408);
            this.btnview.Name = "btnview";
            this.btnview.Size = new System.Drawing.Size(170, 57);
            this.btnview.TabIndex = 3;
            this.btnview.Text = "View From File";
            this.btnview.UseVisualStyleBackColor = true;
            this.btnview.Click += new System.EventHandler(this.btnview_Click);
            // 
            // btnremove
            // 
            this.btnremove.Location = new System.Drawing.Point(482, 408);
            this.btnremove.Name = "btnremove";
            this.btnremove.Size = new System.Drawing.Size(170, 57);
            this.btnremove.TabIndex = 4;
            this.btnremove.Text = "Remove Selected";
            this.btnremove.UseVisualStyleBackColor = true;
            this.btnremove.Click += new System.EventHandler(this.btnremove_Click);
            // 
            // btncount
            // 
            this.btncount.Location = new System.Drawing.Point(726, 408);
            this.btncount.Name = "btncount";
            this.btncount.Size = new System.Drawing.Size(170, 57);
            this.btncount.TabIndex = 5;
            this.btncount.Text = "Count Patient";
            this.btncount.UseVisualStyleBackColor = true;
            this.btncount.Click += new System.EventHandler(this.btncount_Click);
            // 
            // btnclear
            // 
            this.btnclear.Location = new System.Drawing.Point(939, 408);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(170, 57);
            this.btnclear.TabIndex = 6;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnexit
            // 
            this.btnexit.Location = new System.Drawing.Point(1150, 408);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(170, 57);
            this.btnexit.TabIndex = 7;
            this.btnexit.Text = "Exit";
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // Result
            // 
            this.Result.FormattingEnabled = true;
            this.Result.ItemHeight = 20;
            this.Result.Location = new System.Drawing.Point(20, 18);
            this.Result.Name = "Result";
            this.Result.Size = new System.Drawing.Size(475, 204);
            this.Result.TabIndex = 0;
            // 
            // lblcountshow
            // 
            this.lblcountshow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcountshow.Location = new System.Drawing.Point(29, 239);
            this.lblcountshow.Name = "lblcountshow";
            this.lblcountshow.Size = new System.Drawing.Size(149, 35);
            this.lblcountshow.TabIndex = 8;
            this.lblcountshow.Text = "Total Patient : ";
            // 
            // lblcount
            // 
            this.lblcount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcount.Location = new System.Drawing.Point(261, 249);
            this.lblcount.Name = "lblcount";
            this.lblcount.Size = new System.Drawing.Size(241, 25);
            this.lblcount.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1446, 550);
            this.Controls.Add(this.btnexit);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btncount);
            this.Controls.Add(this.btnremove);
            this.Controls.Add(this.btnview);
            this.Controls.Add(this.btnregister);
            this.Controls.Add(this.gropurecord);
            this.Controls.Add(this.grpatientinfo);
            this.Controls.Add(this.lbltitle);
            this.Name = "Form1";
            this.Text = "Hospital Patient Regestration System";
            this.grpatientinfo.ResumeLayout(false);
            this.grpatientinfo.PerformLayout();
            this.gropurecord.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.GroupBox grpatientinfo;
        private System.Windows.Forms.Label lblage;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.GroupBox gropurecord;
        private System.Windows.Forms.TextBox textid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton radfemale;
        private System.Windows.Forms.RadioButton radmale;
        private System.Windows.Forms.TextBox textage;
        private System.Windows.Forms.TextBox textname;
        private System.Windows.Forms.Button btnregister;
        private System.Windows.Forms.Button btnview;
        private System.Windows.Forms.Button btnremove;
        private System.Windows.Forms.Button btncount;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Label lblcount;
        private System.Windows.Forms.Label lblcountshow;
        private System.Windows.Forms.ListBox Result;
    }
}

