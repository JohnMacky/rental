using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace rental
{
    public partial class ReservedCarsUc : UserControl
    {
        private readonly string[] statusChoices = { "Reserved", "Rented", "Returned", "Cancelled" };

        private readonly Dictionary<string, string> lastStatus = new Dictionary<string, string>();
        private bool reverting = false;

        public ReservedCarsUc()
        {
            InitializeComponent();
            try { RentalLoader.LoadMissing(); }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                MessageBox.Show("Could not load rentals: " + ex.Message);
            }


            dgvRentals.Columns.Clear();
            dgvRentals.AutoGenerateColumns = true;
            dgvRentals.DataSource = new List<RentalRecord>(
                 RentalRecord.All.OrderByDescending(r =>
                 int.TryParse((r.RentalID ?? "").TrimStart('R', 'r'), out int n) ? n : 0));
            dgvRentals.AllowUserToAddRows = false;
            dgvRentals.ScrollBars = ScrollBars.Both;

            foreach (RentalRecord r in RentalRecord.All)
                lastStatus[r.RentalID] = r.Status;

            SetupStatusCombo();

            // Use our own header colors so the green Status header can show
            dgvRentals.EnableHeadersVisualStyles = false;
            dgvRentals.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
            dgvRentals.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRentals.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvRentals.Columns["Status"].HeaderCell.Style.BackColor = Color.FromArgb(25, 118, 80);
            dgvRentals.Columns["Status"].HeaderCell.Style.ForeColor = Color.White;

            // Hand cursor when the mouse is over the Status column
            dgvRentals.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                    dgvRentals.Columns[e.ColumnIndex].Name == "Status")
                    dgvRentals.Cursor = Cursors.Hand;
            };
            dgvRentals.CellMouseLeave += (s, e) => dgvRentals.Cursor = Cursors.Default;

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
            ShowCounts();
        }

        private void SetupStatusCombo()
        {
            if (!dgvRentals.Columns.Contains("Status")) return;
            if (dgvRentals.Columns["Status"] is DataGridViewComboBoxColumn) return;

            dgvRentals.Columns.Remove("Status");

            var combo = new DataGridViewComboBoxColumn();
            combo.Name = "Status";
            combo.HeaderText = "Status (click to change)";
            combo.DataPropertyName = "Status";
            combo.DataSource = statusChoices;
            combo.FlatStyle = FlatStyle.Flat;
            combo.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            combo.MinimumWidth = 170;

            combo.HeaderCell.Style.BackColor = Color.FromArgb(25, 118, 80);
            combo.HeaderCell.Style.ForeColor = Color.White;
            combo.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
            combo.DefaultCellStyle.ForeColor = Color.FromArgb(25, 55, 109);
            combo.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvRentals.Columns.Add(combo);

            dgvRentals.ReadOnly = false;
            dgvRentals.EditMode = DataGridViewEditMode.EditOnEnter;
            foreach (DataGridViewColumn col in dgvRentals.Columns)
                col.ReadOnly = col.Name != "Status";
        }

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
            if (newStatus == oldStatus) return;

            BeginInvoke(new Action(() => ApplyStatusChange(r, oldStatus, newStatus)));
        }

        private void ApplyStatusChange(RentalRecord r, string oldStatus, string newStatus)
        {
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

                    if (returnForm.ShowDialog(this.FindForm()) != DialogResult.OK)
                    {
                        RevertStatus(r, oldStatus);
                        return;
                    }
                }

                r.Status = "Returned";
                lastStatus[r.RentalID] = "Returned";
                RefreshOpenBillingViews();
                dgvRentals.Invalidate();
                ShowCounts();
                return;
            }

            Vehicle car = Car.vehicleList.FirstOrDefault(c => $"{c.CarID}" == r.VehicleID);
            string vehicleStatus = newStatus == "Cancelled" ? "Available" : newStatus;
            if (car != null && !VehicleData.SetStatus(car.CarID, vehicleStatus))
            {
                RevertStatus(r, oldStatus);
                return;
            }

            r.Status = newStatus;
            if (car != null) car.CarStatus = vehicleStatus;

            lastStatus[r.RentalID] = newStatus;
            RefreshOpenBillingViews();
            ShowCounts();
        }

        private void RefreshOpenBillingViews()
        {
            Form parentForm = this.FindForm();
            if (parentForm == null) return;

            foreach (Billing billingControl in parentForm.Controls.OfType<Billing>())
            {
                billingControl.Refresh();
            }
        }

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

            dgvRentals.Location = new Point(margin, 280);
            dgvRentals.Size = new Size(Math.Max(300, Width - margin * 2),
                Math.Max(120, Height - 280 - margin));
        }

        private bool TryDate(string text, out DateTime date)
        {
            return DateTime.TryParse(text, out date);
        }

        private void ShowCounts()
        {
            DateTime today = DateTime.Today;
            var all = RentalRecord.All;
            DateTime d;

            lblTotal.Text = all.Count.ToString();

            lblActive.Text = all.Count(r => r.Status == "Rented"
                                         && TryDate(r.ReturnDate, out d) && d.Date >= today).ToString();

            lblPickUp.Text = all.Count(r => r.Status == "Reserved").ToString();

            lblReturn.Text = all.Count(r => r.Status == "Rented"
                                         && TryDate(r.ReturnDate, out d) && d.Date == today).ToString();

            lblOverdue.Text = all.Count(r => r.Status == "Rented"
                                          && TryDate(r.ReturnDate, out d) && d.Date < today).ToString();
        }

        private void ReservedCarsUc_Load(object sender, EventArgs e)
        {

        }
    }
}