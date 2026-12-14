using System;                      
using System.Collections.Generic;   
using System.Linq;                  
using System.Windows.Forms;      

namespace rental
{
    public partial class frmDamageBilling : Form
    {
        private List<DamageClaim> shown = new List<DamageClaim>();   

        public frmDamageBilling()           
        {
            InitializeComponent();         

            dataGridView2.ReadOnly = true;                 
            dataGridView2.AllowUserToAddRows = false;      
            dataGridView2.MultiSelect = false;            
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnrecord.Click += (s, e) => Decide(true); 
            button2.Click += (s, e) => Decide(false);     

            ShowClaims();
        }

        private void ShowClaims()        
        {
            shown = DamageClaim.All.Where(c => c.Status == "Pending").ToList();

            dataGridView2.Rows.Clear();
            foreach (DamageClaim c in shown)
                dataGridView2.Rows.Add(c.ClaimID, c.RentalID, c.Customer, c.Vehicle,
                                       c.Description, c.Cost.ToString("N2"), "Maintenance");
        }

        private void Decide(bool approve)   
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Click a claim in the table first.");
                return;
            }
            DamageClaim claim = shown[dataGridView2.CurrentRow.Index];  

            if (approve)
            {
                Invoice.SyncAll();         
                Invoice inv = Invoice.All.FirstOrDefault(x => x.Rental == claim.RentalID);
                if (inv == null)
                {
                    MessageBox.Show("No invoice found for this rental.");
                    return;
                }
                inv.AddDamage(claim.Cost, claim.Description);   
                claim.Status = "Approved";
                MessageBox.Show("Approved. Added " + claim.Cost.ToString("N2") + " to " + inv.InvoiceID + ".");
            }
            else
            {
                claim.Status = "Rejected";   
                MessageBox.Show("Claim rejected.");
            }

            ShowClaims();                   
        }
    }

   
    public class DamageClaim
    {
        public static List<DamageClaim> All = new List<DamageClaim>();   

        public string ClaimID { get; set; }       
        public string MaintenanceID { get; set; }  
        public string RentalID { get; set; }
        public string Customer { get; set; }
        public string Vehicle { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string Status { get; set; }       

       
        public static bool Send(MaintenanceRecord m)
        {
            decimal.TryParse(m.Cost, out decimal cost);
            if (cost <= 0 || m.RentalID == null) return false;   

            DamageClaim claim = All.FirstOrDefault(c => c.MaintenanceID == m.ID);
            if (claim == null)                                 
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

            
            if (claim.Status != "Pending") return false;

            claim.Cost = cost;             
            return true;
        }
    }
}