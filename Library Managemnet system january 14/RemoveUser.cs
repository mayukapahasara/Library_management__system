using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Library_Managemnet_system_january_14
{
    public partial class RemoveUser : Form
    {

        // SQL Connection String - Update this for your system
        private string connectionString = "Server=DESKTOP-PAHASAR\\SQLEXPRESS;Database=LibraryManagement;Integrated Security=True;";

        public RemoveUser()
        {
            InitializeComponent();
            UpdateUser();
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm?", "Alert", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void UpdateUser()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT fName AS 'fName', username AS 'username', passwd AS 'passwd', pNumber AS 'pNumber', email AS 'email', eNum AS 'eNum' FROM adduser_1"; // Updated table name
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtfullname.Text = row.Cells["fName"].Value.ToString();
                txtUsername.Text = row.Cells["username"].Value.ToString();
                txtpass.Text = row.Cells["passwd"].Value.ToString();
                txtemail.Text = row.Cells["email"].Value.ToString();
                textBox2.Text = row.Cells["pNumber"].Value.ToString();
                txtentroll.Text = row.Cells["eNum"].Value.ToString();
            }
        }

        // Update Button - Update Selected User

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("Please select a user to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE adduser_1 SET fName = @FullName, passwd = @Password, pNumber = @PhoneNumber, email = @Email WHERE username = @Username"; // Updated table name
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FullName", txtfullname.Text);
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@Password", txtpass.Text);
                    cmd.Parameters.AddWithValue("@PhoneNumber", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateUser();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Delete Button - Delete Selected User
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("Please select a user to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM adduser_1 WHERE username = @Username";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UpdateUser();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
        }

        // Method to Clear Textboxes
        private void ClearFields()
        {
            txtfullname.Text = "";
            txtUsername.Text = "";
            txtpass.Text = "";
            textBox2.Text = "";
            txtemail.Text = "";
            txtentroll.Text = "";
        }
    }
}