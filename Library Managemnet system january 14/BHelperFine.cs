using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Library_Managemnet_system_january_14
{
    public class DBHelperFine
    {
        private readonly string connectionString = "data source=DESKTOP-PAHASAR\\SQLEXPRESS; database=LibraryManagement; integrated security=True";

        // Method to insert a fine record
        public bool AddFine(string username, string bookName, string author, DateTime issuedDate, DateTime dueDate, decimal fineAmount, string fineStatus)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Fines (Username, BookName, Author, IssuedDate, DueDate, FineAmount, FineStatus) VALUES (@Username, @BookName, @Author, @IssuedDate, @DueDate, @FineAmount, @FineStatus)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@BookName", bookName);
                        cmd.Parameters.AddWithValue("@Author", author);
                        cmd.Parameters.AddWithValue("@IssuedDate", issuedDate);
                        cmd.Parameters.AddWithValue("@DueDate", dueDate);
                        cmd.Parameters.AddWithValue("@FineAmount", fineAmount);
                        cmd.Parameters.AddWithValue("@FineStatus", fineStatus);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
