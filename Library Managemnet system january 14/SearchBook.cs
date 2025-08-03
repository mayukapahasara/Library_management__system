using System;
using System.Windows.Forms;

namespace Library_Managemnet_system_january_14
{
    public partial class SearchBook : Form
    {
        private DbHelperBook dbHelper;

        public SearchBook()
        {
            InitializeComponent();
            dbHelper = new DbHelperBook();
        }

        private void SearchBook_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dbHelper.GetAllBooks();
        }

        private void txtBookName_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBookName.Text))
            {
                dataGridView1.DataSource = dbHelper.SearchBooks(txtBookName.Text);
            }
            else
            {
                dataGridView1.DataSource = dbHelper.GetAllBooks();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtBookName.Clear();
            dataGridView1.DataSource = dbHelper.GetAllBooks();
        }
    }
}
