using System;                        // basic tools
using System.Collections.Generic;    // lets us use List
using System.Linq;                   // lets us search a list
using System.Windows.Forms;          // windows, tables, buttons

namespace rental
{
    public partial class frmDamageBilling : Form
    {
        private List<DamageClaim> shown = new List<DamageClaim>();   // claims in the table

        public frmDamageBilling()            // runs when the window opens
        {
            InitializeComponent();           // draws the window

            dataGridView2.ReadOnly = true;                  // no typing in the table
            dataGridView2.AllowUserToAddRows = false;       // removes the empty * row
            dataGridView2.MultiSelect = false;              // pick one only
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnrecord.Click += (s, e) => Decide(true);      // Approve button
            button2.Click += (s, e) => Decide(false);       // Reject button

            ShowClaims();
        }

        private void ShowClaims()            // shows only claims still waiting
        {
            shown = DamageClaim.All.Where(c => c.Status == "Pending").ToList();

            dataGridView2.Rows.Clear();
            foreach (DamageClaim c in shown) // same order as your columns
                dataGridView2.Rows.Add(c.ClaimID, c.RentalID, c.Customer, c.Vehicle,
                                       c.Description, c.Cost.ToString("N2"), "Maintenance");
        }

        private void Decide(bool approve)    // true = Approve, false = Reject
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Click a claim in the table first.");
                return;
            }
            DamageClaim claim = shown[dataGridView2.CurrentRow.Index];   // the clicked one

            if (approve)
            {
                Invoice.SyncAll();           // make sure the invoices are up to date
                Invoice inv = Invoice.All.FirstOrDefault(x => x.Rental == claim.RentalID);
                if (inv == null)
                {
                    MessageBox.Show("No invoice found for this rental.");
                    return;
                }
                inv.AddDamage(claim.Cost, claim.Description);   // add to what the customer pays
                claim.Status = "Approved";
                MessageBox.Show("Approved. Added " + claim.Cost.ToString("N2") + " to " + inv.InvoiceID + ".");
            }
            else
            {
                claim.Status = "Rejected";   // customer is not charged
                MessageBox.Show("Claim rejected.");
            }

            ShowClaims();                    // it leaves the waiting list
        }
    }

    // a blank damage claim. Keep it BELOW the frmDamageBilling class.
    public class DamageClaim
    {
        public static List<DamageClaim> All = new List<DamageClaim>();   // all claims

        public string ClaimID { get; set; }        // C1, C2, C3
        public string MaintenanceID { get; set; }  // which repair it came from
        public string RentalID { get; set; }
        public string Customer { get; set; }
        public string Vehicle { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string Status { get; set; }         // Pending, Approved, Rejected

        // called by Maintenance. Answers true if a claim is now waiting.
        public static bool Send(MaintenanceRecord m)
        {
            decimal.TryParse(m.Cost, out decimal cost);
            if (cost <= 0 || m.RentalID == null) return false;   // nothing to charge

            DamageClaim claim = All.FirstOrDefault(c => c.MaintenanceID == m.ID);
            if (claim == null)                                   // first time: make one
            {
                RentalRecord r = RentalRecord.All.FirstOrDefault(x => x.RentalID == m.RentalID);
                if (r == null) return false;

                claim = new DamageClaim
                {
                    ClaimID = "C" + (All.Count + 1),
                    MaintenanceID = m.ID,
                    RentalID = r.RentalID,
                    Customer = r.Customer,
                    Vehicle = m.Vehicle,
                    Description = m.Work,
                    Status = "Pending"
                };
                All.Add(claim);
            }

            // already approved or rejected: do not charge twice
            if (claim.Status != "Pending") return false;

            claim.Cost = cost;               // newest cost
            return true;
        }
    }
}