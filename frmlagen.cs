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
    public partial class frmlagen : Form
    {
        public frmlagen()
        {
            InitializeComponent();
            tbPassword.UseSystemPasswordChar = true;
            AcceptButton = btnlogin;
        }
        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string password = tbPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            string fullName;
            try
            {
                fullName = Users.Login(username, password, "Admin");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return;
            }

            if (fullName == null)
            {
                MessageBox.Show("Invalid username or password.");
                tbPassword.Clear();
                tbPassword.Focus();
                return;
            }

            MessageBox.Show("Welcome, " + fullName + "!");

            using (var dashboard = new frmAdmin())
            {
                dashboard.Show();
            }

            // Closing the dashboard returns to the login screen
            tbPassword.Clear();
            Show();
        }
    }
}
