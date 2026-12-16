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
    public partial class FRMAddUser : Form
    {
        private const string ConnectionString =
           "server=localhost;database=vehiclerentaldb;uid=root;pwd=;connection timeout=3;";
        public FRMAddUser()
        {
            InitializeComponent();
            cbRole.Items.AddRange(new object[] { "Admin", "RentalAgent" });
            cbRole.DropDownStyle = ComboBoxStyle.DropDownList;

            tbPassword.UseSystemPasswordChar = true;
            tbCPassword.UseSystemPasswordChar = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstName = tbFirstname.Text.Trim();
            string lastName = tbLastname.Text.Trim();
            string username = tbUsername.Text.Trim();
            string password = tbPassword.Text;

            if (firstName == "" || lastName == "" || username == "" ||
                password == "" || cbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (password != tbCPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            const string sql =
            "INSERT INTO users (Username, Password, FullName, Role, IsActive) " +
            "VALUES (@username, @password, @fullName, @role, 1)";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@fullName", firstName + " " + lastName);
                    cmd.Parameters.AddWithValue("@role", cbRole.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User saved successfully.");
                DialogResult = DialogResult.OK;      
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("That username is already taken.");
            }
            catch (MySqlException ex)      
            {
                if (UserAccount.Temporary.Any(u => u.Username == username))
                {
                    MessageBox.Show("That username is already taken.");
                    return;
                }
                UserAccount.Temporary.Add(new UserAccount
                {
                    FullName = firstName + " " + lastName,
                    Username = username,
                    Role = cbRole.Text,
                    Status = "Not in database"
                });
                MessageBox.Show("Database not connected, so this user is kept only until you close the app.\n\n" + ex.Message);
                DialogResult = DialogResult.OK;
            }
        }

        private void tbFirstname_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }

}