using System;                        
using System.Collections.Generic;    
using System.ComponentModel;        
using System.Drawing;                
using System.Linq;                 
using System.Windows.Forms;         
using MySql.Data.MySqlClient;      

namespace rental
{
    public partial class AccManagementUc : UserControl
    {
        private const string ConnectionString =
            "server=localhost;database=vehiclerentaldb;uid=root;pwd=;connection timeout=3;";

        private List<UserAccount> users = new List<UserAccount>();   
        private Label note = new Label();  

        private readonly Color navy = Color.FromArgb(25, 55, 109);
        private readonly Color gray = Color.FromArgb(91, 103, 120);

        public AccManagementUc()            
        {
            InitializeComponent();         
            StylePage();                  
            Resize += (s, e) => LayoutPage();
            LayoutPage();

            button1.Click += (s, e) => ShowUsers();          
            textBox1.TextChanged += (s, e) => ShowUsers();   
            button2.Click += (s, e) => AddUser();           

            LoadUsers();                     
            ShowUsers();                     
        }

        private void StylePage()           
        {
            BackColor = Color.FromArgb(240, 244, 249);

            label8.Height = 58;
            label8.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label8.TextAlign = ContentAlignment.MiddleLeft;
            label8.Padding = new Padding(22, 0, 0, 0);

            foreach (GroupBox card in new[] { groupBox1, groupBox3 })     
                card.BackColor = Color.White;

            label1.Text = "Total accounts";
            label6.Text = "Admins  |  Rental agents";
            foreach (Label title in new[] { label1, label6 })
            {
                title.BackColor = Color.White;
                title.ForeColor = gray;
                title.Font = new Font("Segoe UI", 9F);
            }
            foreach (Label number in new[] { label2, label5 })
            {
                number.ForeColor = navy;
                number.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            }

            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.ForeColor = navy;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.BorderStyle = BorderStyle.FixedSingle;

            StyleButton(button1, navy);
            StyleButton(button2, Color.FromArgb(25, 118, 80));
            button2.Text = "+ Add User";

            note.AutoSize = true;
            note.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            note.ForeColor = Color.FromArgb(176, 66, 66);
            Controls.Add(note);

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(229, 234, 241);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
            dataGridView1.RowTemplate.Height = 34;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("FullName", "Full name");
            dataGridView1.Columns.Add("Username", "Username");
            dataGridView1.Columns.Add("Role", "Role");
            dataGridView1.Columns.Add("Status", "Status");
        }

        private void StyleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void LayoutPage()         
        {
            int margin = 24;
            int width = Math.Max(600, ClientSize.Width - margin * 2);

            groupBox1.Location = new Point(margin, 74);
            groupBox1.Size = new Size(240, 100);
            groupBox3.Location = new Point(margin + 256, 74);
            groupBox3.Size = new Size(240, 100);

            label7.Location = new Point(margin, 198);
            textBox1.Location = new Point(margin + 80, 195);
            textBox1.Width = 320;
            button1.Location = new Point(margin + 412, 192);
            button1.Size = new Size(110, 32);
            button2.Location = new Point(margin + width - 130, 192);
            button2.Size = new Size(130, 34);

            note.Location = new Point(margin, 232);
            dataGridView1.Location = new Point(margin, 256);
            dataGridView1.Size = new Size(width, Math.Max(150, ClientSize.Height - 256 - margin));
        }

        private void LoadUsers()           
        {
            users.Clear();
            note.Text = "";
            try                            
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand("SELECT Username, FullName, Role, IsActive FROM users", conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())        
                        {
                            users.Add(new UserAccount
                            {
                                Username = reader["Username"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Role = reader["Role"].ToString(),
                                Status = Convert.ToBoolean(reader["IsActive"]) ? "Active" : "Inactive"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)           
            {
                note.Text = "Database not connected: " + ex.Message;
            }

            users.AddRange(UserAccount.Temporary);   
        }

        private void ShowUsers()          
        {
            string word = textBox1.Text.Trim().ToLower();   

            dataGridView1.Rows.Clear();
            foreach (UserAccount u in users.Where(x => $"{x.FullName} {x.Username} {x.Role}".ToLower().Contains(word)))
                dataGridView1.Rows.Add(u.FullName, u.Username, u.Role, u.Status);

            label2.Text = users.Count.ToString();
            label5.Text = users.Count(u => u.Role == "Admin") + "  |  " + users.Count(u => u.Role == "RentalAgent");
        }

        private void AddUser()
        {
            using (var addUser = new FRMAddUser())
            {
                addUser.ShowDialog(this);   
            }
            LoadUsers();                    
            ShowUsers();                 
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e) { }
        private void AccManagementUc_Load(object sender, EventArgs e) { }
    }


    public class UserAccount
    {
  
        public static List<UserAccount> Temporary = new List<UserAccount>();

        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }
}