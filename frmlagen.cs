using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rental
{
    public partial class frmlagen : Form
    {
        public frmlagen()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (tbusername.Text == "admin" && tbpassword.Text == "admin123")
            {
                MessageBox.Show("Login successfull!");
                var adminform = new frmAdmin();
                adminform.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invaild username or password");
            }
        }
    }
}
