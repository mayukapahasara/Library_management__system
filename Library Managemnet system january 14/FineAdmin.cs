using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Managemnet_system_january_14
{
    public partial class FineAdmin : Form
    {
        private DBHelperFine dbHelper;

        public FineAdmin()
        {
            InitializeComponent();
            dbHelper = new DBHelperFine();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm?", "Alert", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void refreshbtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string bookName = txtBookname.Text.Trim();
            string author = txtAuthor.Text.Trim();
            DateTime issuedDate = dtIssued.Value;
            DateTime dueDate = dtDue.Value;
            decimal fineAmount = Convert.ToDecimal(txtAmount.Text.Trim());
            string fineStatus = radiopaid.Checked ? "Paid" : "Unpaid";

            if (dbHelper.AddFine(username, bookName, author, issuedDate, dueDate, fineAmount, fineStatus))
            {
                MessageBox.Show("Fine added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Error adding fine.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtBookname.Clear();
            txtAuthor.Clear();
            txtAmount.Clear();
            radiopaid.Checked = false;
            radioUnpaid.Checked = true;
            dtIssued.Value = DateTime.Now;
            dtDue.Value = DateTime.Now;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioUnpaid_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
