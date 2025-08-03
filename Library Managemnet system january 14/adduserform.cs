using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Library_Managemnet_system_january_14
{
    public partial class adduserForm : Form
    {
        public adduserForm()
        {
            InitializeComponent();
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
            Usertext.Clear();
            txtfullname.Clear();
            passtxt.Clear();
            txtentroll.Clear();
            txtphone.Clear();
            txtemail.Clear();
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            if (txtfullname.Text != "" && Usertext.Text != "" && passtxt.Text != "" && txtentroll.Text != "" && txtphone.Text != "" && txtemail.Text != "")
            {
                string fullname = txtfullname.Text.Trim();
                string username2 = Usertext.Text.Trim();
                string password2 = passtxt.Text.Trim();
                string enroll = txtentroll.Text.Trim();
                string email = txtemail.Text.Trim();

                if (!Int64.TryParse(txtphone.Text, out Int64 mobile))
                {
                    MessageBox.Show("Invalid phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection con = new SqlConnection("data source=DESKTOP-PAHASAR\\SQLEXPRESS; database=LibraryManagement; integrated security=True"))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO adduser_1 (fName, username, passwd, pNumber, email) VALUES (@fullname, @username, @password, @phone, @email)", con))
                    {
                        cmd.Parameters.AddWithValue("@fullname", fullname);
                        cmd.Parameters.AddWithValue("@username", username2);
                        cmd.Parameters.AddWithValue("@password", password2);
                        cmd.Parameters.AddWithValue("@phone", mobile);
                        cmd.Parameters.AddWithValue("@email", email);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        try
                        {
                            using (MailMessage mail = new MailMessage())
                            {
                                mail.From = new MailAddress("pahasara837@gmail.com");
                                mail.To.Add(email);

                                mail.Subject = "Try your user account with username and password";
                                mail.Body = $"Username: {username2} and Password: {password2}";
                                mail.IsBodyHtml = true;

                                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                                {
                                    smtp.Credentials = new System.Net.NetworkCredential("pahasara837@gmail.com", "gapf hoym vyuf gdzh");
                                    smtp.EnableSsl = true;
                                    smtp.Send(mail);
                                    label1.Text = "Mail sent successfully.";
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            label1.Text = "Error: " + ex.Message;
                        }

                    }
                }

                txtfullname.Clear();
                Usertext.Clear();
                passtxt.Clear();
                txtentroll.Clear();
                txtphone.Clear();
                txtemail.Clear();
            }
            else
            {
                MessageBox.Show("Empty field NOT Allowed", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
