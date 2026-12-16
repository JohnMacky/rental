using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class Maintenance : UserControl
    {
        // search box, created in code so the designer does not need to change
        private Label lblSearchMaint;
        private TextBox txtSearchMaint;

        public Maintenance()
        {
            InitializeComponent();
            BackColor = Color.FromArgb(240, 244, 249);
            label1.Text = "Maintenance";
            label1.BackColor = Color.MidnightBlue;
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Padding = new Padding(22, 0, 0, 0);
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Height = 58;

            label8.BackColor = Color.MidnightBlue;
            label8.ForeColor = Color.FromArgb(220, 230, 242);
            label8.Font = new Font("Segoe UI", 9F);
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.BringToFront();

            groupBox1.Text = "Maintenance records";
            groupBox1.BackColor = Color.White;
            groupBox1.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.Padding = new Padding(12);

            groupBox2.Text = "Add maintenance record";
            groupBox2.BackColor = Color.FromArgb(247, 249, 252);
            groupBox2.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            foreach (Label fieldLabel in new[] { label2, label3, label4, label5, label6 })
            {
                fieldLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                fieldLabel.ForeColor = Color.FromArgb(71, 85, 105);
            }

            foreach (TextBox textBox in new[] { textBox1, textBox2, textBox3 })
            {
                textBox.Font = new Font("Segoe UI", 9F);
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = Color.White;
            }

            dateTimePicker1.Font = new Font("Segoe UI", 9F);
            dateTimePicker1.CalendarMonthBackground = Color.White;
            comboBox1.Font = new Font("Segoe UI", 9F);
            comboBox1.FlatStyle = FlatStyle.Standard;
            comboBox1.BackColor = Color.White;

            button1.Text = "Submit";
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.BackColor = Color.FromArgb(25, 118, 80);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(229, 234, 241);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
            dataGridView1.RowTemplate.Height = 32;

            CreateSearchBox();

            groupBox1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            groupBox2.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutMaintenance();
            LayoutMaintenance();

            SetUpMaintenance();
            ShowRecords();
            VisibleChanged += (s, e) => { if (Visible) ShowRecords(); };
        }

        private void CreateSearchBox()
        {
            lblSearchMaint = new Label();
            lblSearchMaint.Text = "Search";
            lblSearchMaint.AutoSize = true;
            lblSearchMaint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearchMaint.ForeColor = Color.FromArgb(55, 65, 81);

            txtSearchMaint = new TextBox();
            txtSearchMaint.Width = 300;
            txtSearchMaint.Font = new Font("Segoe UI", 9F);
            txtSearchMaint.BorderStyle = BorderStyle.FixedSingle;

            // filter as you type
            txtSearchMaint.TextChanged += (s, e) => ShowRecords();

            groupBox1.Controls.Add(lblSearchMaint);
            groupBox1.Controls.Add(txtSearchMaint);
        }

        private void SetUpMaintenance()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Vehicle", "Vehicle");
            dataGridView1.Columns.Add("Work", "Work to be done");
            dataGridView1.Columns.Add("Start", "Start Date");
            dataGridView1.Columns.Add("Completed", "Date Completed");
            dataGridView1.Columns.Add("Person", "Maintenance Person");
            dataGridView1.Columns.Add("Cost", "Cost");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });

            textBox1.ReadOnly = true;

            dataGridView1.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;

                // find the record by its ID, because the table may be filtered by the search box
                string id = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value?.ToString();
                MaintenanceRecord m = MaintenanceRecord.All.FirstOrDefault(x => x.ID == id);
                if (m == null) return;

                textBox1.Text = m.ID;
                textBox2.Text = m.Person;
                textBox3.Text = m.Cost;
                textBox3.ReadOnly = !string.IsNullOrEmpty(m.Cost);   // lock after first entry
                comboBox1.Text = m.Status;
            };

            button1.Click += (s, e) => SaveRecord();
        }

        // Shows the records that match the search box (empty box = show all)
        private void ShowRecords()
        {
            string word = (txtSearchMaint?.Text ?? "").Trim().ToLower();

            dataGridView1.Rows.Clear();
            foreach (MaintenanceRecord m in MaintenanceRecord.All)
            {
                string haystack = $"{m.ID} {m.Vehicle} {m.RentalID} {m.Work} {m.Person} {m.Status}".ToLower();
                if (word.Length > 0 && !haystack.Contains(word)) continue;

                dataGridView1.Rows.Add(m.ID, m.Vehicle, m.Work, m.StartDate,
                                       m.DateCompleted, m.Person, m.Cost, m.Status);
            }
            dataGridView1.ClearSelection();
        }

        private void SaveRecord()
        {
            MaintenanceRecord m = MaintenanceRecord.All.FirstOrDefault(x => x.ID == textBox1.Text);
            if (m == null) { MessageBox.Show("Click a record in the table first."); return; }
            if (comboBox1.SelectedItem == null) { MessageBox.Show("Choose a status."); return; }

            bool newCost = string.IsNullOrEmpty(m.Cost) && textBox3.Text.Trim() != "";
            if (newCost && (!decimal.TryParse(textBox3.Text, out decimal cost) || cost <= 0))
            {
                MessageBox.Show("Type a cost greater than 0.");
                return;
            }
            if (newCost && MessageBox.Show("The cost can only be entered once. Submit it?",
                    "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            m.Person = textBox2.Text.Trim();
            m.Status = comboBox1.Text;
            m.DateCompleted = m.Status == "Completed" ? dateTimePicker1.Value.ToShortDateString() : "";

            bool sent = false;
            try
            {
                if (newCost)
                {
                    m.Cost = textBox3.Text.Trim();
                    sent = DamageClaim.Send(m);
                    if (!sent) { m.Cost = ""; MessageBox.Show("The cost could not be sent."); return; }
                }
                m.Save();
            }
            catch (MySqlException ex)
            {
                if (newCost && !sent) m.Cost = "";
                MessageBox.Show("Could not save: " + ex.Message);
                return;
            }
            textBox3.ReadOnly = !string.IsNullOrEmpty(m.Cost);

            bool stillBroken = MaintenanceRecord.All.Any(x => x.VehicleID == m.VehicleID && x.Status != "Completed");
            Vehicle car = Car.vehicleList.FirstOrDefault(c => $"{c.CarID}" == m.VehicleID);
            if (car != null && !stillBroken && car.CarStatus == "Maintenance"
                && VehicleData.SetStatus(car.CarID, "Available"))
                car.CarStatus = "Available";

            ShowRecords();
            MessageBox.Show(sent ? "Saved. Cost sent for approval." : "Record saved.");
        }

        private void LayoutMaintenance()
        {
            int margin = 24;
            int contentWidth = Math.Max(300, Width - margin * 2);
            groupBox1.Location = new Point(margin, 76);
            groupBox1.Size = new Size(contentWidth, Math.Max(300, Height - 100));
            groupBox2.Location = new Point(16, 24);
            groupBox2.Size = new Size(Math.Max(260, groupBox1.ClientSize.Width - 32), 150);

            int innerWidth = groupBox2.ClientSize.Width - 32;
            int gap = 12;
            int cellWidth = Math.Max(100, (innerWidth - gap * 5) / 6);
            Control[] fields = { textBox1, dateTimePicker1, textBox2, textBox3, comboBox1 };
            Label[] labels = { label2, label4, label5, label3, label6 };
            for (int i = 0; i < fields.Length; i++)
            {
                int x = 16 + i * (cellWidth + gap);
                labels[i].Location = new Point(x, 42);
                labels[i].Size = new Size(cellWidth, 20);
                fields[i].Location = new Point(x, 66);
                fields[i].Size = new Size(cellWidth, 30);
            }

            int submitX = 16 + 5 * (cellWidth + gap);
            button1.Location = new Point(submitX, 65);
            button1.Size = new Size(cellWidth, 34);

            // search row sits between the add form and the table
            if (txtSearchMaint != null)
            {
                lblSearchMaint.Location = new Point(16, 188);
                txtSearchMaint.Location = new Point(16 + lblSearchMaint.Width + 8, 185);
            }

            dataGridView1.Location = new Point(16, 222);
            dataGridView1.Size = new Size(Math.Max(260, groupBox1.ClientSize.Width - 32),
                Math.Max(100, groupBox1.ClientSize.Height - 242));
            label8.Location = new Point(Math.Max(12, Width - label8.Width - 24), 22);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }

    public class MaintenanceRecord
    {
        private const string ConnStr = "Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;";
        private static List<MaintenanceRecord> all;
        public static List<MaintenanceRecord> All
        {
            get { return all ?? (all = Load()); }
            set { all = value; }
        }

        public string ID { get; set; }
        public string RentalID { get; set; }
        public string VehicleID { get; set; }
        public string Vehicle { get; set; }
        public string Work { get; set; }
        public string StartDate { get; set; }
        public string DateCompleted { get; set; } = "";
        public string Person { get; set; } = "";
        public string Cost { get; set; } = "";
        public string Status { get; set; }

        private static List<MaintenanceRecord> Load()
        {
            var list = new List<MaintenanceRecord>();
            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand("SELECT * FROM maintenance_records ORDER BY LENGTH(ID), ID", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new MaintenanceRecord
                        {
                            ID = r["ID"].ToString(),
                            RentalID = r["RentalID"].ToString(),
                            VehicleID = r["VehicleID"].ToString(),
                            Vehicle = r["Vehicle"].ToString(),
                            Work = r["Work"].ToString(),
                            StartDate = r["StartDate"].ToString(),
                            DateCompleted = r["DateCompleted"].ToString(),
                            Person = r["Person"].ToString(),
                            Cost = r["Cost"].ToString(),
                            Status = r["Status"].ToString()
                        });
            }
            return list;
        }

        public void Save()
        {
            const string sql = "REPLACE INTO maintenance_records VALUES " +
                "(@id,@rental,@vid,@vehicle,@work,@start,@done,@person,@cost,@status)";
            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                object[] values = { ID, RentalID, VehicleID, Vehicle, Work, StartDate, DateCompleted, Person, Cost, Status };
                string[] names = { "@id", "@rental", "@vid", "@vehicle", "@work", "@start", "@done", "@person", "@cost", "@status" };
                for (int i = 0; i < names.Length; i++) cmd.Parameters.AddWithValue(names[i], values[i]);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}