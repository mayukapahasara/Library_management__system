using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Library_Managemnet_system_january_14
{
    public partial class ReserveBook : Form
    {
        private string connectionString = "data source = DESKTOP-PAHASAR\\SQLEXPRESS; database = LibraryManagement;integrated security=True"; // Update connection string as needed

        public ReserveBook()
        {
            InitializeComponent();
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (txtenumber.Text != "" && txtbookid.Text != "")
            {
                string eNum = txtenumber.Text;
                string bookID = txtbookid.Text;
                DateTime reservationDate = DateTime.Now;
                string status = "Pending";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        string query = "INSERT INTO Reservations (eNum, bid, ReservationDate, Status) VALUES (@eNum, @bid, @ReservationDate, @Status)";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@eNum", eNum);
                        cmd.Parameters.AddWithValue("@bid", bookID);
                        cmd.Parameters.AddWithValue("@ReservationDate", reservationDate);
                        cmd.Parameters.AddWithValue("@Status", status);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Reservation successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtenumber.Clear();
                        txtbookid.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
