using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Library_Managemnet_system_january_14
{
    public partial class Reservations : Form
    {
        public Reservations()
        {
            InitializeComponent();
        }

        private void Reservations_Load_1(object sender, EventArgs e)
        {
            LoadReservations();
        }

        private void LoadReservations()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = DESKTOP-PAHASAR\\SQLEXPRESS; database = LibraryManagement;integrated security=True";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText = "SELECT * FROM Reservations;";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            dataGridView1.DataSource = ds.Tables[0];
        }

        private void txtBookName_TextChanged(object sender, EventArgs e)
        {
            if (txtBookName.Text != "")
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source = DESKTOP-PAHASAR\\SQLEXPRESS; database = LibraryManagement;integrated security=True";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandText = "SELECT * FROM Reservations WHERE bid IN (SELECT bid FROM NewBook_1 WHERE bName LIKE '" + txtBookName.Text + "%')";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];
            }
            else
            {
                LoadReservations();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtBookName.Clear();
            LoadReservations();
        }
    }
}