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
    public partial class frmSelectLogin : Form
    {
        public frmSelectLogin()
        {
            InitializeComponent();
        }
        private void btnloginadmin_Click(object sender, EventArgs e)
        {
            var adminlogin = new frmlagen();
            adminlogin.Show();
            this.Hide();
        }

        private void btnloginagent_Click(object sender, EventArgs e)
        {
            var agentlogin = new frmLoginAgent();
            agentlogin.Show();
            this.Hide();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            var addUser = new FRMAddUser();
            addUser.Show();
            this.Hide();
        }
    }
}
