using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Library_Managemnet_system_january_14
{
    public partial class RequestBook : Form
    {
        public RequestBook()
        {
            InitializeComponent();
        }

        private void refreshbtn_Click(object sender, EventArgs e)
        {
            txtentrolled.Clear();
            txtusern.Clear();
            txtBookID.Clear();
            txtPhonenum.Clear();
        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Requestbtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtentrolled.Text) && !string.IsNullOrWhiteSpace(txtusern.Text))
            {
                dbHelper db = new dbHelper();
                string query = "INSERT INTO RequestBook_1 (eNum, Username, bid, RequestDate, Status) VALUES (@eNum, @Username, @bid, @RequestDate, @Status)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                     new SqlParameter("@eNum", txtentrolled.Text),
                     new SqlParameter("@Username", txtusern.Text),
                     new SqlParameter("@bid", txtBookID.Text),
                     new SqlParameter("@RequestDate", dtrequest.Value),
                     new SqlParameter("@Status", "Pending")
                };

                if (db.ExecuteQuery(query, parameters))
                {
                    MessageBox.Show("Book request submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to submit the book request.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
