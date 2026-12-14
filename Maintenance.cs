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
    public partial class Maintenance : UserControl
    {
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

            groupBox1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            groupBox2.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutMaintenance();
            LayoutMaintenance();

            SetUpMaintenance();   // columns, status list, clicks
            ShowRecords();        // fill the table
        }

        private void SetUpMaintenance()
        {
            dataGridView1.Columns.Clear();   // rebuild the columns, with ID first
            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Vehicle", "Vehicle");
            dataGridView1.Columns.Add("Work", "Work to be done");
            dataGridView1.Columns.Add("Start", "Start Date");
            dataGridView1.Columns.Add("Completed", "Date Completed");
            dataGridView1.Columns.Add("Person", "Maintenance Person");
            dataGridView1.Columns.Add("Cost", "Cost");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.ReadOnly = true;                 // no typing in the table
            dataGridView1.AllowUserToAddRows = false;      // no empty last row
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;   // choose only
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });

            textBox1.ReadOnly = true;        // ID fills itself when you click a row

            // click a row: copy it into the boxes on top
            dataGridView1.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;                          // title row
                MaintenanceRecord m = MaintenanceRecord.All[e.RowIndex];
                textBox1.Text = m.ID;
                textBox2.Text = m.Person;
                textBox3.Text = m.Cost;
                comboBox1.Text = m.Status;
            };

            button1.Click += (s, e) => SaveRecord();   // Submit button
        }

        private void ShowRecords()               // puts every record in the table
        {
            dataGridView1.Rows.Clear();
            foreach (MaintenanceRecord m in MaintenanceRecord.All)
                dataGridView1.Rows.Add(m.ID, m.Vehicle, m.Work, m.StartDate,
                                       m.DateCompleted, m.Person, m.Cost, m.Status);
            dataGridView1.ClearSelection();
        }

        private void SaveRecord()                // saves what you typed on top
        {
            MaintenanceRecord m = MaintenanceRecord.All.FirstOrDefault(x => x.ID == textBox1.Text);
            if (m == null)
            {
                MessageBox.Show("Click a record in the table first.");
                return;
            }
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Choose a status.");
                return;
            }
            if (textBox3.Text.Trim() != "" && (!decimal.TryParse(textBox3.Text, out decimal cost) || cost < 0))
            {
                MessageBox.Show("Type the cost as a number.");
                return;
            }

            m.Person = textBox2.Text.Trim();
            m.Cost = textBox3.Text.Trim();
            m.Status = comboBox1.Text;
            // only a Completed job has a completed date
            m.DateCompleted = m.Status == "Completed" ? dateTimePicker1.Value.ToShortDateString() : "";

            // is there another unfinished job for this same car?
            bool stillBroken = MaintenanceRecord.All.Any(x => x.VehicleID == m.VehicleID && x.Status != "Completed");
            Vehicle car = Car.vehicleList.FirstOrDefault(c => $"{c.CarID}" == m.VehicleID);
            if (car != null && !stillBroken && car.CarStatus == "Maintenance")
            {
                if (!VehicleData.SetStatus(car.CarID, "Available")) return;
                car.CarStatus = "Available";     // fixed, so it can be rented again
            }

            ShowRecords();                       // refresh the table

            // if there is a cost, send it to Damage Billing for approval
            bool sent = DamageClaim.Send(m);
            MessageBox.Show(sent ? "Record saved. Cost sent to Damage Billing." : "Record saved.");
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

            dataGridView1.Location = new Point(16, 190);
            dataGridView1.Size = new Size(Math.Max(260, groupBox1.ClientSize.Width - 32),
                Math.Max(100, groupBox1.ClientSize.Height - 210));
            label8.Location = new Point(Math.Max(12, Width - label8.Width - 24), 22);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

    // a blank maintenance slip. Keep it BELOW the Maintenance class.
    public class MaintenanceRecord
    {
        public static List<MaintenanceRecord> All = new List<MaintenanceRecord>();   // all slips

        public string ID { get; set; }             // M1, M2, M3
        public string RentalID { get; set; }       // which rental caused the damage
        public string VehicleID { get; set; }      // which car
        public string Vehicle { get; set; }        // the car's name
        public string Work { get; set; }           // what needs fixing
        public string StartDate { get; set; }
        public string DateCompleted { get; set; } = "";
        public string Person { get; set; } = "";   // who fixes it
        public string Cost { get; set; } = "";
        public string Status { get; set; }         // Pending, In Progress, Completed
    }
}