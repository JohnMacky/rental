using System;                           // basic tools, like dates
using System.Collections.Generic;       // lets us use List
using System.Drawing;                   // layout sizes and positions
using System.Linq;                      // lets us count things in a list
using System.Windows.Forms;             // buttons, tables, screens

namespace rental
{
    public partial class ReservedCarsUc : UserControl
    {
        // the choices shown in the Status dropdown
        private readonly string[] statusChoices = { "Reserved", "Rented", "Returned", "Cancelled" };

        // remembers each rental's status before the change (RentalID -> status)
        private readonly Dictionary<string, string> lastStatus = new Dictionary<string, string>();
        private bool reverting = false;     // true while we put an old status back

        public ReservedCarsUc()         // runs when the screen appears
        {
            InitializeComponent();      // draws the screen

            dgvRentals.Columns.Clear();               // remove the old columns
            dgvRentals.AutoGenerateColumns = true;    // make columns from the slip
            dgvRentals.DataSource = new List<RentalRecord>(RentalRecord.All); // show all slips
            dgvRentals.AllowUserToAddRows = false;    // no empty last row
            dgvRentals.ScrollBars = ScrollBars.Both;  // lets you scroll

            foreach (RentalRecord r in RentalRecord.All)
                lastStatus[r.RentalID] = r.Status;    // remember the starting statuses

            SetupStatusCombo();                       // Status column becomes a dropdown

            // save the choice as soon as it is picked, then update the rental and car
            dgvRentals.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvRentals.IsCurrentCellDirty)
                    dgvRentals.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            dgvRentals.CellValueChanged += dgvRentals_StatusChanged;
            dgvRentals.DataError += (s, e) => e.ThrowException = false;

            BackColor = SystemColors.InactiveCaption;
            label12.Dock = DockStyle.Top;
            label12.Height = 52;
            label12.Padding = new Padding(14, 0, 0, 0);
            label12.Text = "Rental Overview";
            label12.TextAlign = ContentAlignment.MiddleLeft;
            label12.BackColor = Color.MidnightBlue;
            label12.ForeColor = SystemColors.ButtonHighlight;
            label12.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold);

            StyleSummaryCards();
            label6.Text = "Find a rental";
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(55, 65, 81);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.BackColor = Color.White;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.BackColor = Color.FromArgb(25, 55, 109);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Text = "Search";

            dgvRentals.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            txtSearch.Anchor = AnchorStyles.Top;
            btnSearch.Anchor = AnchorStyles.Top;
            label6.Anchor = AnchorStyles.Top;
            Resize += (s, e) => LayoutRentedCars();
            LayoutRentedCars();
            ShowCounts();                             // fill the five numbers
        }

        // Turns the Status column into a dropdown (combo box)
        private void SetupStatusCombo()
        {
            if (!dgvRentals.Columns.Contains("Status")) return;
            if (dgvRentals.Columns["Status"] is DataGridViewComboBoxColumn) return;

            int index = dgvRentals.Columns["Status"].Index;
            dgvRentals.Columns.Remove("Status");

            var combo = new DataGridViewComboBoxColumn();
            combo.Name = "Status";
            combo.HeaderText = "Status";
            combo.DataPropertyName = "Status";        // linked to RentalRecord.Status
            combo.DataSource = statusChoices;         // the dropdown choices
            combo.FlatStyle = FlatStyle.Flat;
            combo.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            dgvRentals.Columns.Insert(index, combo);

            // only the Status column can be changed, everything else is locked
            dgvRentals.ReadOnly = false;
            dgvRentals.EditMode = DataGridViewEditMode.EditOnEnter;
            foreach (DataGridViewColumn col in dgvRentals.Columns)
                col.ReadOnly = col.Name != "Status";
        }

        // Runs when someone picks a new status in the dropdown
        private void dgvRentals_StatusChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (reverting) return;
            if (e.RowIndex < 0 || dgvRentals.Columns[e.ColumnIndex].Name != "Status") return;

            string rentalId = dgvRentals.Rows[e.RowIndex].Cells["RentalID"].Value?.ToString();
            string newStatus = dgvRentals.Rows[e.RowIndex].Cells["Status"].Value?.ToString();
            if (rentalId == null || newStatus == null) return;

            RentalRecord r = RentalRecord.All.FirstOrDefault(x => x.RentalID == rentalId);
            if (r == null) return;

            string oldStatus;
            if (!lastStatus.TryGetValue(rentalId, out oldStatus)) oldStatus = newStatus;
            if (newStatus == oldStatus) return;       // nothing changed

            // do the work after the grid finishes its edit
            BeginInvoke(new Action(() => ApplyStatusChange(r, oldStatus, newStatus)));
        }

        private void ApplyStatusChange(RentalRecord r, string oldStatus, string newStatus)
        {
            // "Returned" opens the Return Form popup first
            if (newStatus == "Returned")
            {
                if (oldStatus != "Rented")
                {
                    MessageBox.Show("Only a Rented car can be returned.");
                    RevertStatus(r, oldStatus);
                    return;
                }

                using (var returnForm = new ReturnForm(r))
                {
                    returnForm.StartPosition = FormStartPosition.CenterParent;

                    // closed without submitting, so put the old status back
                    if (returnForm.ShowDialog(this.FindForm()) != DialogResult.OK)
                    {
                        RevertStatus(r, oldStatus);
                        return;
                    }
                }

                // the Return Form already set the rental to Returned and freed the car
                lastStatus[r.RentalID] = "Returned";
                dgvRentals.Invalidate();
                ShowCounts();
                return;
            }

            // every other status: update the rental and the car
            r.Status = newStatus;

            Vehicle car = Car.vehicleList.FirstOrDefault(c => $"{c.CarID}" == r.VehicleID);
            if (car != null)
            {
                if (newStatus == "Cancelled")
                    car.CarStatus = "Available";      // car can be rented again
                else
                    car.CarStatus = newStatus;        // "Reserved" or "Rented"
            }

            lastStatus[r.RentalID] = newStatus;
            ShowCounts();                             // refresh the five cards
        }

        // puts the old status back in the rental and in the table
        private void RevertStatus(RentalRecord r, string oldStatus)
        {
            reverting = true;
            r.Status = oldStatus;
            foreach (DataGridViewRow row in dgvRentals.Rows)
            {
                if (row.Cells["RentalID"].Value?.ToString() == r.RentalID)
                    row.Cells["Status"].Value = oldStatus;
            }
            reverting = false;
            dgvRentals.Invalidate();
        }

        private void StyleSummaryCards()
        {
            GroupBox[] cards = { groupBox1, groupBox2, groupBox4, groupBox3, groupBox5 };
            Label[] titles = { label1, label2, label9, label7, label11 };
            Label[] values = { lblTotal, lblActive, lblPickUp, lblReturn, lblOverdue };
            Color[] accents =
            {
                Color.FromArgb(37, 74, 128),
                Color.FromArgb(38, 125, 92),
                Color.FromArgb(55, 117, 173),
                Color.FromArgb(190, 133, 38),
                Color.FromArgb(176, 66, 66)
            };

            label1.Text = "Total rentals";
            label2.Text = "Active rentals";
            label9.Text = "Upcoming pickups";
            label7.Text = "Due back today";
            label11.Text = "Overdue rentals";

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].BackColor = accents[i];
                cards[i].ForeColor = Color.White;
                cards[i].Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                cards[i].Padding = new Padding(8);

                titles[i].AutoSize = false;
                titles[i].Location = new Point(12, 14);
                titles[i].Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                titles[i].ForeColor = Color.FromArgb(235, 242, 250);
                titles[i].TextAlign = ContentAlignment.MiddleLeft;

                values[i].AutoSize = false;
                values[i].Location = new Point(12, 44);
                values[i].Font = new Font("Segoe UI", 22F, FontStyle.Bold);
                values[i].ForeColor = Color.White;
                values[i].TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void LayoutRentedCars()
        {
            int margin = 24;
            int gap = 16;
            int cardWidth = Math.Max(150, (Width - margin * 2 - gap * 4) / 5);
            GroupBox[] cards = { groupBox1, groupBox2, groupBox4, groupBox3, groupBox5 };
            Label[] titles = { label1, label2, label9, label7, label11 };
            Label[] values = { lblTotal, lblActive, lblPickUp, lblReturn, lblOverdue };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(margin + i * (cardWidth + gap), 76);
                cards[i].Size = new Size(cardWidth, 103);
                titles[i].Size = new Size(cardWidth - 28, 24);
                values[i].Size = new Size(cardWidth - 28, 42);
            }

            int searchWidth = 560;
            int searchLeft = Math.Max(margin, (Width - searchWidth) / 2);
            label6.Location = new Point(searchLeft, 218);
            label6.Size = new Size(100, 32);
            label6.TextAlign = ContentAlignment.MiddleLeft;
            txtSearch.Location = new Point(searchLeft + 108, 218);
            txtSearch.Size = new Size(320, 32);
            btnSearch.Location = new Point(searchLeft + 440, 217);
            btnSearch.Size = new Size(120, 34);

            // no bottom button anymore, so the table can use the space
            dgvRentals.Location = new Point(margin, 280);
            dgvRentals.Size = new Size(Math.Max(300, Width - margin * 2),
                Math.Max(120, Height - 280 - margin));
        }

        // reads a date saved as text; returns false if it can't be read
        private bool TryDate(string text, out DateTime date)
        {
            return DateTime.TryParse(text, out date);
        }

        private void ShowCounts()
        {
            DateTime today = DateTime.Today;          // today's date
            var all = RentalRecord.All;               // all the slips
            DateTime d;

            // all slips
            lblTotal.Text = all.Count.ToString();

            // cars out right now: Rented and not yet late
            lblActive.Text = all.Count(r => r.Status == "Rented"
                                         && TryDate(r.ReturnDate, out d) && d.Date >= today).ToString();

            // reserved, waiting to be picked up
            lblPickUp.Text = all.Count(r => r.Status == "Reserved").ToString();

            // rented cars that must come back today
            lblReturn.Text = all.Count(r => r.Status == "Rented"
                                         && TryDate(r.ReturnDate, out d) && d.Date == today).ToString();

            // rented cars whose return day has passed
            lblOverdue.Text = all.Count(r => r.Status == "Rented"
                                          && TryDate(r.ReturnDate, out d) && d.Date < today).ToString();
        }
    }
}