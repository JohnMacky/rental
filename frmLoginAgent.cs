using System;                      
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

            Form selectLogin = GetSelectLogin();         
            selectLogin.Hide();                      
            Hide();                                    

            using (var dashboard = new frmRentalAgent()) 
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