using System;                     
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

            Form selectLogin = GetSelectLogin();
            selectLogin.Hide();
            Hide();

            using (var dashboard = new frmAdmin())
            {
                dashboard.ShowDialog();
            }

            selectLogin.Show();
            Close();
        }
        private void btnreturn_Click(object sender, EventArgs e)  
        {
            GetSelectLogin().Show();                  
            Close();                               
        }

        private Form GetSelectLogin()                 
        {
            Form selectLogin = Application.OpenForms["frmSelectLogin"];   

            if (selectLogin == null)                   
            {
                selectLogin = new frmSelectLogin();    
            }

            return selectLogin;                         
        }
    }
}