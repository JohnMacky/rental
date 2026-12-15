using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class frmLoginAgent : Form
    {
        public frmLoginAgent()
        {
            InitializeComponent();
            tbAgentPass.UseSystemPasswordChar = true;
            AcceptButton = btnloginAgent;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnloginAgent_Click(object sender, EventArgs e)
        {
            string username = tbAgentUser.Text.Trim();
            string password = tbAgentPass.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            string fullName;
            try
            {
                fullName = Users.Login(username, password, "RentalAgent");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return;
            }

            if (fullName == null)
            {
                MessageBox.Show("Invalid username or password.");
                tbAgentPass.Clear();
                tbAgentPass.Focus();
                return;
            }

            MessageBox.Show("Welcome, " + fullName + "!");

            Hide();
            using (var dashboard = new frmRentalAgent())
            {
                dashboard.ShowDialog();
            }

            tbAgentPass.Clear();
            Show();
        }

        private void btnreturn_Click(object sender, EventArgs e)
        {
            var selectLoginForm = new frmSelectLogin();
            selectLoginForm.Show();
            this.Close();
        }
    }
}
