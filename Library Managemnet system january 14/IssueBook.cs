using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Library_Managemnet_system_january_14;

namespace Library_Managemnet_system_january_14
{
    public partial class IssueBook : Form
    {
        public IssueBook()
        {
            InitializeComponent();
        }

        private void IssueBook_Load_1(object sender, EventArgs e)
        {
            LoadRequestedBooks();
        }


        private void btnIssue_Click_1(object sender, EventArgs e)
        {
            if (int.TryParse(txtRequestID.Text.Trim(), out int requestId))
            {
                dbHelper db = new dbHelper();

                string selectQuery = "SELECT * FROM RequestBook_1 WHERE RequestID = @RequestID AND Status = 'Pending'";
                SqlParameter[] selectParams = new SqlParameter[]
                {
                           new SqlParameter("@RequestID", requestId)
                };

                SqlDataReader reader = db.ExecuteReader(selectQuery, selectParams);

                if (reader != null && reader.Read())
                {
                    string eNum = reader["eNum"].ToString();
                    string username = reader["Username"].ToString();
                    string bid = reader["bid"].ToString();

                    reader.Close();

                    string insertQuery = "INSERT INTO IssueBook (RequestID, eNum, Username, bid, IssueDate, ReturnDate, Status) " +
                                         "VALUES (@RequestID, @eNum, @Username, @bid, @IssueDate, @ReturnDate, @Status)";
                    SqlParameter[] insertParams = new SqlParameter[]
                    {
                              new SqlParameter("@RequestID", requestId),
                              new SqlParameter("@eNum", eNum),
                              new SqlParameter("@Username", username),
                              new SqlParameter("@bid", bid),
                              new SqlParameter("@IssueDate", dateTimePicker.Value),
                              new SqlParameter("@ReturnDate", dateTimePicker1.Value),
                              new SqlParameter("@Status", "Issued")
                    };

                    if (db.ExecuteQuery(insertQuery, insertParams))
                    {
                        string updateQuery = "UPDATE RequestBook_1 SET Status = 'Issued' WHERE RequestID = @RequestID";
                        db.ExecuteQuery(updateQuery, selectParams);

                        MessageBox.Show("Book issued successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to issue the book.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Request not found or already processed.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Invalid Request ID. Please enter a numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadRequestedBooks()
        {
            dbHelper db = new dbHelper();
            string query = "SELECT RequestID, eNum, Username, bid, RequestDate, Status FROM RequestBook_1 WHERE Status = 'Pending'";

            SqlDataAdapter adapter = new SqlDataAdapter(query, db.GetConnection());
            DataTable table = new DataTable();
            adapter.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}