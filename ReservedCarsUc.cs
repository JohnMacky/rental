using System;                           // basic tools, like dates
using System.Collections.Generic;       // lets us use List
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

            ShowCounts();                             // fill the five numbers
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