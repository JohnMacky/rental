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
    public partial class frmLoginAgent : Form
    {
        public frmLoginAgent()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnloginAgent_Click(object sender, EventArgs e)
        {
            if (tbAgentuser.Text == "agent" && tbAgentpass.Text == "agent123")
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
