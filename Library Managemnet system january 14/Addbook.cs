using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Library_Managemnet_system_january_14
{
    public partial class Addbook : Form
    {
        private DbHelperBook dbHelper;

        public Addbook()
        {
            InitializeComponent();
            dbHelper = new DbHelperBook();
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBookName.Text) && !string.IsNullOrWhiteSpace(txtAuthor.Text) &&
                !string.IsNullOrWhiteSpace(txtPublication.Text) && !string.IsNullOrWhiteSpace(txtPrice.Text) &&
                !string.IsNullOrWhiteSpace(txtQuantity.Text) && comboBox1.SelectedItem != null)
            {
                string bname = txtBookName.Text;
                string bauthor = txtAuthor.Text;
                string bpublication = txtPublication.Text;
                string pdate = dateTimePicker1.Text;
                int price = int.Parse(txtPrice.Text);
                int quantity = int.Parse(txtQuantity.Text);
                string status = comboBox1.SelectedItem.ToString();

                if (dbHelper.AddBook(bname, bauthor, bpublication, pdate, price, quantity, status))
                {
                    MessageBox.Show("Data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtBookName.Clear();
                    txtAuthor.Clear();
                    txtPublication.Clear();
                    txtPrice.Clear();
                    txtQuantity.Clear();
                    comboBox1.SelectedIndex = -1;
                }
            }
            else
            {
                MessageBox.Show("Please fill all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
