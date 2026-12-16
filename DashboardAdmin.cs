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
    public partial class UserControl1 : UserControl
    {
        private const string ConnStr = "Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;";

        public UserControl1()
        {
            InitializeComponent();
            BackColor = Color.FromArgb(240, 244, 249);
            panel1.Dock = DockStyle.Fill;
            panel1.Margin = new Padding(0);
            panel1.BackColor = Color.FromArgb(240, 244, 249);

            panel2.Height = 56;
            panel2.BackColor = Color.MidnightBlue;
            label20.Location = new Point(22, 8);
            label20.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label20.ForeColor = Color.White;
            label21.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label21.Location = new Point(panel2.Width - label21.Width - 22, 20);
            label21.ForeColor = Color.FromArgb(220, 230, 242);

            StyleDashboardCards();
            label19.Text = "Active rentals and reservations";
            label19.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label19.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox10.BackColor = Color.White;
            groupBox10.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox10.Padding = new Padding(12, 34, 12, 12);
            dataGridView1.Dock = DockStyle.None;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutDashboard();
            LayoutDashboard();
            ShowNumbers();                 // fill the nine boxes
            ShowActiveRentalsTable();      // fill the bottom table

            // recalculate every time the dashboard is shown again
            VisibleChanged += (s, e) =>
            {
                if (Visible) { ShowNumbers(); ShowActiveRentalsTable(); }
            };
        }

        private void ShowNumbers()       // counts everything and writes it in the boxes
        {
            // load saved rentals from the database first
            try { RentalLoader.LoadMissing(); }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not load rentals: " + ex.Message);
            }

            DateTime today = DateTime.Today;                 // today's date
            var rentals = RentalRecord.All;                  // all rental slips

            label2.Text = rentals.Count(r => r.Status != "Returned"
                              && DateTime.Parse(r.PickUpDate).Date == today).ToString();   // today's pickups
            label3.Text = rentals.Count(r => r.Status == "Rented"
                              && DateTime.Parse(r.ReturnDate).Date == today).ToString();   // today's returns
            label11.Text = rentals.Count(r => r.Status == "Rented").ToString();            // active rentals
            label13.Text = CountVehicles("Available").ToString();                          // available cars
            label14.Text = CountPendingReservations().ToString();                          // pending reservations
            label15.Text = CountMaintenance().ToString();                                  // under maintenance
            label16.Text = rentals.Count(r => IsOverdue(r)).ToString();                    // overdue returns

            // money: payments from Record Payment + down payments (counted on pick up date)
            decimal revenueToday = 0;
            decimal revenueMonth = 0;

            foreach (var day in Invoice.PaidPerDay)          // Key = date, Value = money
            {
                if (day.Key == today) revenueToday += day.Value;
                if (day.Key.Month == today.Month && day.Key.Year == today.Year) revenueMonth += day.Value;
            }

            foreach (RentalRecord r in rentals)
            {
                if (r.Status == "Reserved") continue;        // skip cars not picked up yet
                DateTime pickUp = DateTime.Parse(r.PickUpDate).Date;
                decimal.TryParse(r.DownPayment, out decimal deposit);   // words to number
                if (pickUp == today) revenueToday += deposit;
                if (pickUp.Month == today.Month && pickUp.Year == today.Year) revenueMonth += deposit;
            }

            label17.Text = revenueToday.ToString("N0");      // N0 = no decimals
            label18.Text = revenueMonth.ToString("N0");
        }

        private int CountPendingReservations()   // reserved cars not picked up yet
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM rentals r
                JOIN vehicles v ON v.VehicleId = r.VehicleId
                WHERE r.Status = 'Active'
                  AND v.Status = 'Reserved'
                  AND r.RentalId = (SELECT MAX(r2.RentalId) FROM rentals r2
                                    WHERE r2.VehicleId = r.VehicleId AND r2.Status = 'Active');";
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not count reservations: " + ex.Message);
                return 0;
            }
        }

        private int CountVehicles(string status)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM vehicles WHERE Status = @s;", conn))
                {
                    conn.Open();
                    cmd.Parameters.AddWithValue("@s", status);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not count vehicles: " + ex.Message);
                return 0;
            }
        }

        private int CountMaintenance()    // any status that contains "maint", e.g. Maintenance
        {
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                using (var cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM vehicles WHERE Status LIKE '%maint%';", conn))
                {
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not count maintenance: " + ex.Message);
                return 0;
            }
        }

        private bool IsOverdue(RentalRecord r)   // still rented and return date has passed
        {
            return r.Status == "Rented" && DateTime.Parse(r.ReturnDate).Date < DateTime.Today;
        }

        private void ShowActiveRentalsTable()    // lists rentals that are Rented or Reserved
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Rental", "Rental");
            dataGridView1.Columns.Add("Customer", "Customer");
            dataGridView1.Columns.Add("Vehicle", "Vehicle");
            dataGridView1.Columns.Add("PickUp", "Pick up");
            dataGridView1.Columns.Add("Return", "Return");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.Columns.Add("Down", "Down payment");
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (RentalRecord r in RentalRecord.All
                         .Where(x => x.Status == "Rented" || x.Status == "Reserved")
                         .OrderByDescending(x => RentalNumber(x)))
            {
                int row = dataGridView1.Rows.Add(r.RentalID, r.Customer, r.Vehicle,
                                                 r.PickUpDate, r.ReturnDate, r.Status, r.DownPayment);

                if (IsOverdue(r))                 // overdue rentals get a light red background
                    dataGridView1.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(253, 232, 232);
                else if (r.Status == "Reserved")  // reservations get a light yellow background
                    dataGridView1.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
            }
        }

        private int RentalNumber(RentalRecord r)    // "R12" becomes 12, used for sorting
        {
            return int.TryParse((r.RentalID ?? "").TrimStart('R', 'r'), out int n) ? n : 0;
        }

        private void StyleDashboardCards()
        {
            GroupBox[] cards = { groupBox1, groupBox2, groupBox3, groupBox4, groupBox5,
                groupBox6, groupBox7, groupBox8, groupBox9 };
            Label[] titles = { label1, label12, label4, label5, label6,
                label7, label8, label9, label10 };
            Label[] values = { label2, label3, label11, label13, label14,
                label15, label16, label17, label18 };
            Color[] accents =
            {
                Color.FromArgb(37, 74, 128), Color.FromArgb(38, 125, 92),
                Color.FromArgb(55, 117, 173), Color.FromArgb(91, 103, 163),
                Color.FromArgb(190, 133, 38), Color.FromArgb(125, 91, 153),
                Color.FromArgb(176, 66, 66), Color.FromArgb(38, 125, 92),
                Color.FromArgb(37, 74, 128)
            };

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].BackColor = Color.White;
                cards[i].ForeColor = Color.FromArgb(25, 55, 109);
                cards[i].Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                cards[i].Padding = new Padding(10);

                titles[i].AutoSize = false;
                titles[i].Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                titles[i].ForeColor = Color.FromArgb(91, 103, 120);
                titles[i].TextAlign = ContentAlignment.MiddleLeft;

                values[i].AutoSize = false;
                values[i].Font = new Font("Segoe UI", 20F, FontStyle.Bold);
                values[i].ForeColor = accents[i];
                values[i].TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void LayoutDashboard()
        {
            int margin = 24;
            int gap = 16;
            int availableWidth = Math.Max(300, panel1.ClientSize.Width - margin * 2);
            int cardWidth = Math.Max(150, (availableWidth - gap * 4) / 5);
            int cardHeight = 94;
            int firstRowY = panel2.Bottom + 18;
            int secondRowY = firstRowY + cardHeight + 14;

            GroupBox[] firstRow = { groupBox1, groupBox2, groupBox3, groupBox4, groupBox5 };
            for (int i = 0; i < firstRow.Length; i++)
                LayoutMetricCard(firstRow[i], i, margin + i * (cardWidth + gap), firstRowY, cardWidth, cardHeight);

            GroupBox[] secondRow = { groupBox6, groupBox7, groupBox8, groupBox9 };
            int secondRowWidth = secondRow.Length * cardWidth + (secondRow.Length - 1) * gap;
            int secondRowX = Math.Max(margin, (panel1.ClientSize.Width - secondRowWidth) / 2);
            for (int i = 0; i < secondRow.Length; i++)
                LayoutMetricCard(secondRow[i], i + 5, secondRowX + i * (cardWidth + gap), secondRowY, cardWidth, cardHeight);

            int sectionY = secondRowY + cardHeight + 18;
            int sectionHeight = Math.Max(150, panel1.ClientSize.Height - sectionY - margin);
            groupBox10.Location = new Point(margin, sectionY);
            groupBox10.Size = new Size(availableWidth, sectionHeight);
            label19.Location = new Point(12, 8);
            dataGridView1.Location = new Point(12, 38);
            dataGridView1.Size = new Size(Math.Max(250, groupBox10.ClientSize.Width - 24),
                Math.Max(90, groupBox10.ClientSize.Height - 50));
            label21.Location = new Point(panel2.ClientSize.Width - label21.Width - 22, 20);
        }

        private void LayoutMetricCard(GroupBox card, int index, int x, int y, int width, int height)
        {
            Label[] titles = { label1, label12, label4, label5, label6,
                label7, label8, label9, label10 };
            Label[] values = { label2, label3, label11, label13, label14,
                label15, label16, label17, label18 };

            card.Location = new Point(x, y);
            card.Size = new Size(width, height);
            titles[index].Location = new Point(12, 12);
            titles[index].Size = new Size(width - 28, 22);
            values[index].Location = new Point(12, 38);
            values[index].Size = new Size(width - 28, 40);
        }
    }
}