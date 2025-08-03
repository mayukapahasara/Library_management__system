namespace Library_Managemnet_system_january_14
{
    partial class FineAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FineAdmin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblFine = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Exitbtn = new System.Windows.Forms.Button();
            this.Savebtn = new System.Windows.Forms.Button();
            this.refreshbtn = new System.Windows.Forms.Button();
            this.radioUnpaid = new System.Windows.Forms.RadioButton();
            this.radiopaid = new System.Windows.Forms.RadioButton();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblFineamount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtDue = new System.Windows.Forms.DateTimePicker();
            this.dtIssued = new System.Windows.Forms.DateTimePicker();
            this.lbldueDate = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.txtBookname = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblIssuedDate = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblBookname = new System.Windows.Forms.Label();
            this.lblusername = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Wheat;
            this.panel1.Controls.Add(this.lblFine);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(-1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1031, 103);
            this.panel1.TabIndex = 0;
            // 
            // lblFine
            // 
            this.lblFine.AutoSize = true;
            this.lblFine.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFine.Location = new System.Drawing.Point(458, 38);
            this.lblFine.Name = "lblFine";
            this.lblFine.Size = new System.Drawing.Size(156, 29);
            this.lblFine.TabIndex = 1;
            this.lblFine.Text = "Update Fine";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(363, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(104, 82);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(489, 108);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(541, 438);
            this.dataGridView1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(234)))), ((int)(((byte)(214)))));
            this.panel2.Controls.Add(this.Exitbtn);
            this.panel2.Controls.Add(this.Savebtn);
            this.panel2.Controls.Add(this.refreshbtn);
            this.panel2.Controls.Add(this.radioUnpaid);
            this.panel2.Controls.Add(this.radiopaid);
            this.panel2.Controls.Add(this.txtAmount);
            this.panel2.Controls.Add(this.lblFineamount);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.dtDue);
            this.panel2.Controls.Add(this.dtIssued);
            this.panel2.Controls.Add(this.lbldueDate);
            this.panel2.Controls.Add(this.txtAuthor);
            this.panel2.Controls.Add(this.txtBookname);
            this.panel2.Controls.Add(this.txtUsername);
            this.panel2.Controls.Add(this.lblIssuedDate);
            this.panel2.Controls.Add(this.lblAuthor);
            this.panel2.Controls.Add(this.lblBookname);
            this.panel2.Controls.Add(this.lblusername);
            this.panel2.Location = new System.Drawing.Point(-1, 108);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(484, 438);
            this.panel2.TabIndex = 2;
            // 
            // Exitbtn
            // 
            this.Exitbtn.BackColor = System.Drawing.Color.Wheat;
            this.Exitbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Exitbtn.Location = new System.Drawing.Point(325, 322);
            this.Exitbtn.Name = "Exitbtn";
            this.Exitbtn.Size = new System.Drawing.Size(104, 36);
            this.Exitbtn.TabIndex = 18;
            this.Exitbtn.Text = "Exit";
            this.Exitbtn.UseVisualStyleBackColor = false;
            this.Exitbtn.Click += new System.EventHandler(this.Exitbtn_Click);
            // 
            // Savebtn
            // 
            this.Savebtn.BackColor = System.Drawing.Color.Wheat;
            this.Savebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Savebtn.Location = new System.Drawing.Point(199, 322);
            this.Savebtn.Name = "Savebtn";
            this.Savebtn.Size = new System.Drawing.Size(104, 36);
            this.Savebtn.TabIndex = 17;
            this.Savebtn.Text = "Add";
            this.Savebtn.UseVisualStyleBackColor = false;
            this.Savebtn.Click += new System.EventHandler(this.Savebtn_Click);
            // 
            // refreshbtn
            // 
            this.refreshbtn.BackColor = System.Drawing.Color.Wheat;
            this.refreshbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refreshbtn.Location = new System.Drawing.Point(71, 322);
            this.refreshbtn.Name = "refreshbtn";
            this.refreshbtn.Size = new System.Drawing.Size(104, 36);
            this.refreshbtn.TabIndex = 16;
            this.refreshbtn.Text = "Refresh";
            this.refreshbtn.UseVisualStyleBackColor = false;
            this.refreshbtn.Click += new System.EventHandler(this.refreshbtn_Click);
            // 
            // radioUnpaid
            // 
            this.radioUnpaid.AutoSize = true;
            this.radioUnpaid.Location = new System.Drawing.Point(279, 282);
            this.radioUnpaid.Name = "radioUnpaid";
            this.radioUnpaid.Size = new System.Drawing.Size(70, 19);
            this.radioUnpaid.TabIndex = 15;
            this.radioUnpaid.TabStop = true;
            this.radioUnpaid.Text = "Unpaid";
            this.radioUnpaid.UseVisualStyleBackColor = true;
            // 
            // radiopaid
            // 
            this.radiopaid.AutoSize = true;
            this.radiopaid.Location = new System.Drawing.Point(205, 282);
            this.radiopaid.Name = "radiopaid";
            this.radiopaid.Size = new System.Drawing.Size(54, 19);
            this.radiopaid.TabIndex = 14;
            this.radiopaid.TabStop = true;
            this.radiopaid.Text = "Paid";
            this.radiopaid.UseVisualStyleBackColor = true;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(199, 247);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(180, 22);
            this.txtAmount.TabIndex = 13;
            // 
            // lblFineamount
            // 
            this.lblFineamount.AutoSize = true;
            this.lblFineamount.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFineamount.Location = new System.Drawing.Point(67, 247);
            this.lblFineamount.Name = "lblFineamount";
            this.lblFineamount.Size = new System.Drawing.Size(118, 24);
            this.lblFineamount.TabIndex = 12;
            this.lblFineamount.Text = "Fine Amount";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(67, 278);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 24);
            this.label1.TabIndex = 11;
            this.label1.Text = "Fine Status";
            // 
            // dtDue
            // 
            this.dtDue.Location = new System.Drawing.Point(199, 214);
            this.dtDue.Name = "dtDue";
            this.dtDue.Size = new System.Drawing.Size(180, 22);
            this.dtDue.TabIndex = 10;
            // 
            // dtIssued
            // 
            this.dtIssued.Location = new System.Drawing.Point(199, 179);
            this.dtIssued.Name = "dtIssued";
            this.dtIssued.Size = new System.Drawing.Size(180, 22);
            this.dtIssued.TabIndex = 9;
            // 
            // lbldueDate
            // 
            this.lbldueDate.AutoSize = true;
            this.lbldueDate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldueDate.Location = new System.Drawing.Point(67, 212);
            this.lbldueDate.Name = "lbldueDate";
            this.lbldueDate.Size = new System.Drawing.Size(87, 24);
            this.lbldueDate.TabIndex = 8;
            this.lbldueDate.Text = "Due Date";
            // 
            // txtAuthor
            // 
            this.txtAuthor.Location = new System.Drawing.Point(199, 146);
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.Size = new System.Drawing.Size(180, 22);
            this.txtAuthor.TabIndex = 6;
            // 
            // txtBookname
            // 
            this.txtBookname.Location = new System.Drawing.Point(199, 110);
            this.txtBookname.Name = "txtBookname";
            this.txtBookname.Size = new System.Drawing.Size(180, 22);
            this.txtBookname.TabIndex = 5;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(199, 73);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(180, 22);
            this.txtUsername.TabIndex = 4;
            // 
            // lblIssuedDate
            // 
            this.lblIssuedDate.AutoSize = true;
            this.lblIssuedDate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssuedDate.Location = new System.Drawing.Point(67, 179);
            this.lblIssuedDate.Name = "lblIssuedDate";
            this.lblIssuedDate.Size = new System.Drawing.Size(107, 24);
            this.lblIssuedDate.TabIndex = 3;
            this.lblIssuedDate.Text = "Issued Date";
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthor.Location = new System.Drawing.Point(67, 146);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(69, 24);
            this.lblAuthor.TabIndex = 2;
            this.lblAuthor.Text = "Author";
            this.lblAuthor.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblBookname
            // 
            this.lblBookname.AutoSize = true;
            this.lblBookname.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBookname.Location = new System.Drawing.Point(67, 107);
            this.lblBookname.Name = "lblBookname";
            this.lblBookname.Size = new System.Drawing.Size(106, 24);
            this.lblBookname.TabIndex = 1;
            this.lblBookname.Text = "Book Name";
            // 
            // lblusername
            // 
            this.lblusername.AutoSize = true;
            this.lblusername.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblusername.Location = new System.Drawing.Point(67, 70);
            this.lblusername.Name = "lblusername";
            this.lblusername.Size = new System.Drawing.Size(95, 24);
            this.lblusername.TabIndex = 0;
            this.lblusername.Text = "Username";
            // 
            // FineAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 612);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Name = "FineAdmin";
            this.Text = "FineAdmin";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblFine;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.TextBox txtBookname;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblIssuedDate;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblBookname;
        private System.Windows.Forms.Label lblusername;
        private System.Windows.Forms.Label lbldueDate;
        private System.Windows.Forms.DateTimePicker dtDue;
        private System.Windows.Forms.DateTimePicker dtIssued;
        private System.Windows.Forms.RadioButton radioUnpaid;
        private System.Windows.Forms.RadioButton radiopaid;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblFineamount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Exitbtn;
        private System.Windows.Forms.Button Savebtn;
        private System.Windows.Forms.Button refreshbtn;
    }
}