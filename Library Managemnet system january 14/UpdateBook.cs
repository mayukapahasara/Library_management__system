using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Library_Managemnet_system_january_14
{
    public partial class UpdateBook : Form
    {
        private string connectionString = "Server=DESKTOP-PAHASAR\\SQLEXPRESS;Database=LibraryManagement;Integrated Security=True;";

        public UpdateBook()
        {
            InitializeComponent();
            LoadBooks();
            dataGridView3.CellClick += dataGridView3_CellClick;
        }
        private void LoadBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT bName AS 'bName', bAuthor AS 'Author', bPubl AS 'Publisher', bDate AS 'Purchase Date', bPrice AS 'Price', bQual AS 'Quantity', bstatus AS 'status' FROM NewBook_1";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView3.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dataGridView3.Rows[e.RowIndex];
                txtBookName.Text = row.Cells["bName"].Value.ToString();
                txtAuthorN.Text = row.Cells["Author"].Value.ToString();
                txtPublisher.Text = row.Cells["Publisher"].Value.ToString();
                dtpPurchaseDate.Value = Convert.ToDateTime(row.Cells["Purchase Date"].Value);
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                comboBox1.SelectedItem = row.Cells["status"].Value.ToString();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        // Update Button - Update Selected Book
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBookName.Text))
            {
                MessageBox.Show("Please select a book to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE NewBook_1 SET bAuthor = @Author, bPubl = @Publisher, bDate = @Date, bPrice = @Price, bQual = @Quantity, bstatus = @Status WHERE bName = @Name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", txtBookName.Text);
                    cmd.Parameters.AddWithValue("@Author", txtAuthorN.Text);
                    cmd.Parameters.AddWithValue("@Publisher", txtPublisher.Text);
                    cmd.Parameters.AddWithValue("@Date", dtpPurchaseDate.Value);
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@Status", comboBox1.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Delete Button - Delete Selected Book
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBookName.Text))
            {
                MessageBox.Show("Please select a book to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to delete this book?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM NewBook_1 WHERE bName = @Name";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Name", txtBookName.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Book deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBooks();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ClearFields()
        {
            txtBookName.Text = "";
            txtAuthorN.Text = "";
            txtPublisher.Text = "";
            dtpPurchaseDate.Value = DateTime.Now;
            txtPrice.Text = "";
            txtQuantity.Text = "";
            comboBox1.SelectedIndex = -1;
        }
    }
}
