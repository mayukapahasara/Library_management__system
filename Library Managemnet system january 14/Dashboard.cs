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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void searchBookToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void searchBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchBook vb = new SearchBook();
            vb.Show();
        }

        private void addBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Addbook addBookForm = new Addbook();
            addBookForm.Show();
        }

        private void addUserToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            adduserForm adduserForm = new adduserForm();
            adduserForm.Show();
        }

        private void removeBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateBook updateBookForm = new UpdateBook();
            updateBookForm.Show();
        }

        private void removeBookToolissueBook_Click(object sender, EventArgs e)
        {
            IssueBook book = new IssueBook();
            book.Show();
        }

        private void userDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RemoveUser updateUser = new RemoveUser();
            updateUser.Show();
        }

        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            IssueBook issueBook = new IssueBook();
            issueBook.Show();
        }

        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            FineAdmin fineAdmin = new FineAdmin();
            fineAdmin.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
