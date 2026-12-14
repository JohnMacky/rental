using System;                        // basic tools
using System.Collections.Generic;    // lets us use List
using System.ComponentModel;         // needed by the Designer file
using System.Drawing;                // colors, letters, positions
using System.Linq;                   // lets us filter and count
using System.Windows.Forms;          // tables, boxes, buttons
using MySql.Data.MySqlClient;        // talks to the MySQL database

namespace rental
{
    public partial class AccManagementUc : UserControl
    {
        private const string ConnectionString =
            "server=localhost;database=vehiclerentaldb;uid=root;pwd=;connection timeout=3;";

        private List<UserAccount> users = new List<UserAccount>();   // everyone we found
        private Label note = new Label();    // small message above the table

        private readonly Color navy = Color.FromArgb(25, 55, 109);
        private readonly Color gray = Color.FromArgb(91, 103, 120);

        public AccManagementUc()             // runs when the screen opens
        {
            InitializeComponent();           // draws the screen
            StylePage();                     // the new design
            Resize += (s, e) => LayoutPage();
            LayoutPage();

            button1.Click += (s, e) => ShowUsers();           // Search button
            textBox1.TextChanged += (s, e) => ShowUsers();    // while typing
            button2.Click += (s, e) => AddUser();             // Add User button

            LoadUsers();                     // get the users
            ShowUsers();                     // put them in the table
        }

        private void StylePage()             // colors and letters
        {
            BackColor = Color.FromArgb(240, 244, 249);

            label8.Height = 58;
            label8.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label8.TextAlign = ContentAlignment.MiddleLeft;
            label8.Padding = new Padding(22, 0, 0, 0);

            foreach (GroupBox card in new[] { groupBox1, groupBox3 })      // the two boxes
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

        private void LayoutPage()            // decides where things sit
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

        private void LoadUsers()             // reads users from the database
        {
            users.Clear();
            note.Text = "";
            try                              // try this...
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand("SELECT Username, FullName, Role, IsActive FROM users", conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())        // one user at a time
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
            catch (Exception ex)             // ...if it fails, show why
            {
                note.Text = "Database not connected: " + ex.Message;
            }

            users.AddRange(UserAccount.Temporary);   // plus the ones kept in the app
        }

        private void ShowUsers()             // fills the table and the two boxes
        {
            string word = textBox1.Text.Trim().ToLower();   // what you typed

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
                addUser.ShowDialog(this);    // open Add User and wait
            }
            LoadUsers();                     // read the users again
            ShowUsers();                     // the new one shows up
        }

        // the Designer file looks for these two, so keep them
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e) { }
        private void AccManagementUc_Load(object sender, EventArgs e) { }
    }

    // a blank user slip. Keep it BELOW the AccManagementUc class.
    public class UserAccount
    {
        // users kept only while the app is open (when the database is off)
        public static List<UserAccount> Temporary = new List<UserAccount>();

        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }
}