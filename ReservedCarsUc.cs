using System;                           // basic tools, like dates
using System.Collections.Generic;       // lets us use List
using System.Drawing;                   // layout sizes and positions
using System.Linq;                      // lets us count things in a list
using System.Windows.Forms;             // buttons, tables, screens

namespace rental
{
    public partial class ReservedCarsUc : UserControl
    {
        public ReservedCarsUc()         // runs when the screen appears
        {
            InitializeComponent();      // draws the screen

            dgvRentals.Columns.Clear();               // remove the old columns
            dgvRentals.AutoGenerateColumns = true;    // make columns from the slip
            dgvRentals.DataSource = new List<RentalRecord>(RentalRecord.All); // show all slips
            dgvRentals.ReadOnly = true;               // no typing in the table
            dgvRentals.AllowUserToAddRows = false;    // no empty last row
            dgvRentals.ScrollBars = ScrollBars.Both;  // lets you scroll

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

            btnsubmit.Text = "Process Return";
            btnsubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnsubmit.BackColor = Color.FromArgb(25, 118, 80);
            btnsubmit.ForeColor = Color.White;
            btnsubmit.FlatStyle = FlatStyle.Flat;
            btnsubmit.FlatAppearance.BorderSize = 0;
            btnsubmit.Cursor = Cursors.Hand;

            dgvRentals.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            txtSearch.Anchor = AnchorStyles.Top;
            btnSearch.Anchor = AnchorStyles.Top;
            label6.Anchor = AnchorStyles.Top;
            btnsubmit.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutRentedCars();
            LayoutRentedCars();
            ShowCounts();                             // fill the five numbers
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
                Math.Max(120, Height - 350));
            btnsubmit.Location = new Point(margin, Math.Max(320, Height - 54));
        }

        private void ShowCounts()
        {
            DateTime today = DateTime.Today;          // today's date
            var all = RentalRecord.All;               // all the slips

            // all slips
            lblTotal.Text = all.Count.ToString();

            // already started, and not yet late
            lblActive.Text = all.Count(r => DateTime.Parse(r.PickUpDate) <= today
                                         && DateTime.Parse(r.ReturnDate) >= today).ToString();

            // pick up day has not arrived yet
            lblPickUp.Text = all.Count(r => DateTime.Parse(r.PickUpDate) > today).ToString();

            // must be returned today
            lblReturn.Text = all.Count(r => DateTime.Parse(r.ReturnDate) == today).ToString();

            // return day has passed
            lblOverdue.Text = all.Count(r => DateTime.Parse(r.ReturnDate) < today).ToString();
        }

        private void btnsubmit_Click(object sender, EventArgs e)   // Submit button
        {
            var returnfrm = new ReturnForm();   // make the Return window
            returnfrm.Show();                   // show it
            this.Hide();                        // hide this screen
        }
    }
}