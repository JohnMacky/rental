using System;                        // basic tools, like dates
using System.Drawing;                // sizes and positions
using System.Linq;                   // lets us search a list
using System.Windows.Forms;          // buttons, tables, screens
using MySql.Data.MySqlClient;

namespace rental                     // same "family name" as your project
{
    public partial class Billing : UserControl   // the Billing screen
    {
        public Billing()             // runs every time Billing opens
        {
            InitializeComponent();   // draws the screen
            panel1.Dock = DockStyle.Top;     // blue bar stays at the top
            panel1.Height = 56;              // how tall the blue bar is
            label10.Text = "Billing";        // the title

            // keeps things in place when the window changes size
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnrecord.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnprint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btndamage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgvInvoices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvLines.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutBilling();   // rearrange on resize
            LayoutBilling();                       // arrange now

            SetUpColumns();                        // make the column titles

            // when you click a row in the top table, show its details below
            dgvInvoices.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0) ShowDetails();   // ignore the title row
            };

            ShowInvoices();                        // fill the top table
        }

        private void SetUpColumns()                // prepares both tables
        {
            dgvInvoices.Columns.Clear();           // remove the old columns
            // Add("secret name", "title you see")
            dgvInvoices.Columns.Add("InvoiceID", "Invoice");   // Print Invoice uses this name
            dgvInvoices.Columns.Add("Customer", "Customer");
            dgvInvoices.Columns.Add("Rental", "Rental");
            dgvInvoices.Columns.Add("Subtotal", "Subtotal");
            dgvInvoices.Columns.Add("Deposit", "Deposit");
            dgvInvoices.Columns.Add("Paid", "Paid");
            dgvInvoices.Columns.Add("Outstanding", "Outstanding");
            dgvInvoices.Columns.Add("Status", "Status");

            dgvLines.Columns.Clear();
            dgvLines.Columns.Add("Description", "Description");
            dgvLines.Columns.Add("Amount", "Amount");

            foreach (DataGridView table in new[] { dgvInvoices, dgvLines })  
            {
                table.ReadOnly = true;                 
                table.AllowUserToAddRows = false;       
                table.MultiSelect = false;             
                table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;    
                table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;  
            }
        }

        private void ShowInvoices()              
        {
            try
            {
                Invoice.All = new BillingManager().GetInvoices();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not load billing data from the database: " + ex.Message,
                    "Billing error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvInvoices.Rows.Clear();             
            dgvLines.Rows.Clear();

            foreach (Invoice inv in Invoice.All)   
            {
                dgvInvoices.Rows.Add(              
                    inv.InvoiceID,
                    inv.Customer,
                    inv.Rental,
                    inv.Subtotal.ToString("N2"),   
                    inv.Deposit.ToString("N2"),
                    inv.Paid.ToString("N2"),
                    inv.Outstanding.ToString("N2"),
                    inv.Status);
            }

            dgvInvoices.ClearSelection();         
        }

        private bool TryGetDatabaseRentalId(string rentalId, out int databaseId)
        {
            databaseId = 0;
            return !string.IsNullOrEmpty(rentalId)
                && rentalId.StartsWith("R", StringComparison.Ordinal)
                && int.TryParse(rentalId.Substring(1), out databaseId)
                && databaseId > 0;
        }

        private Invoice GetClickedInvoice()        
        {
            if (dgvInvoices.CurrentRow == null) return null;   
            string id = dgvInvoices.CurrentRow.Cells["InvoiceID"].Value?.ToString();
            return Invoice.All.FirstOrDefault(x => x.InvoiceID == id);  
        }

        private void ShowDetails()                 
        {
            Invoice inv = GetClickedInvoice();
            if (inv == null) return;

            dgvLines.Rows.Clear();                 

          
            dgvLines.Rows.Add("Rental charges (" + inv.PlannedDays + " day/s x " + inv.Rate.ToString("N2") + ")",
                              inv.RentalCharges.ToString("N2"));
            dgvLines.Rows.Add("Late fee", inv.LateFee.ToString("N2"));
            dgvLines.Rows.Add("Extra charges", inv.ExtraCharges.ToString("N2"));
            dgvLines.Rows.Add("Damage charges", inv.DamageCharges.ToString("N2"));
            dgvLines.Rows.Add("Subtotal", inv.Subtotal.ToString("N2"));
            dgvLines.Rows.Add("Less: down payment", "-" + inv.Deposit.ToString("N2"));
            dgvLines.Rows.Add("Less: paid", "-" + inv.Paid.ToString("N2"));
            dgvLines.Rows.Add("Balance to pay", inv.Outstanding.ToString("N2"));
            if (inv.Notes != "") dgvLines.Rows.Add("Notes: " + inv.Notes, "");

            dgvLines.ClearSelection();
        }

        private void LayoutBilling()             
        {
            int margin = 24;                     
            int contentWidth = Math.Max(300, ClientSize.Width - margin * 2);
            int firstGridHeight = Math.Max(160, (ClientSize.Height - 220) / 2);
            int secondGridTop = 142 + firstGridHeight + 16;

            btnrecord.Location = new Point(margin, 76);
            btnprint.Location = new Point(margin + btnrecord.Width + 12, 76);
            btndamage.Location = new Point(Math.Max(margin, ClientSize.Width - margin - btndamage.Width), 76);

            dgvInvoices.Location = new Point(margin, 136);
            dgvInvoices.Size = new Size(contentWidth, firstGridHeight);
            dgvLines.Location = new Point(margin, secondGridTop);
            dgvLines.Size = new Size(contentWidth,
                Math.Max(120, ClientSize.Height - secondGridTop - margin));
            label9.Location = new Point(Math.Max(12, panel1.ClientSize.Width - label9.Width - 20), 19);
        }

        private void btnrecord_Click(object sender, EventArgs e)   
        {
            Invoice inv = GetClickedInvoice();          
            if (inv == null)                           
            {
                MessageBox.Show("Click an invoice in the table first.");
                return;                               
            }
            if (inv.Outstanding == 0)                 
            {
                MessageBox.Show("This invoice has no balance.");
                return;
            }

            using (frmRecordPayment rpayment = new frmRecordPayment())  
            {
               
                if (rpayment.ShowDialog(this) != DialogResult.OK) return;

                if (rpayment.Amount > inv.Outstanding)  
                {
                    MessageBox.Show("Amount is more than the balance: " + inv.Outstanding.ToString("N2"));
                    return;
                }

                if (!TryGetDatabaseRentalId(inv.Rental, out int rentalId))
                {
                    MessageBox.Show("The rental ID " + inv.Rental + " is not a valid database rental ID.");
                    return;
                }

                try
                {
                    new BillingManager().Pay(rentalId, rpayment.Amount, rpayment.Method);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Could not record the payment: " + ex.Message,
                        "Billing error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Billing error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                inv.AddPayment(rpayment.Amount);    

            
                string note = "Paid " + rpayment.Amount.ToString("N2") + " by " + rpayment.Method;
                inv.Notes = inv.Notes == "" ? note : inv.Notes + "; " + note;
            }

            ShowInvoices();                         

            foreach (DataGridViewRow row in dgvInvoices.Rows)  
            {
                if (row.Cells["InvoiceID"].Value.ToString() == inv.InvoiceID)  
                {
                    dgvInvoices.CurrentCell = row.Cells[0];     
                    ShowDetails();                             
                }
            }
        }

        private void btnprint_Click(object sender, EventArgs e)    
        {
            Invoice inv = GetClickedInvoice();
            if (inv == null)
            {
                MessageBox.Show("Click an invoice in the table first.");
                return;
            }

            using (var f = new frmPrintInvoice(inv))
            {
                f.ShowDialog();
            }
        }

        private void btndamage_Click(object sender, EventArgs e)  
        {
            using (frmDamageBilling damage = new frmDamageBilling())
            {
                damage.ShowDialog(this);
            }
            ShowInvoices();                       
        }
    }
}