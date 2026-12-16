using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class frmDamageBilling : Form
    {
        private const string ConnStr = "Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;";
        private List<DamageClaim> shown = new List<DamageClaim>();
        private bool busy = false;   // blocks a second click while a claim is being processed

        public frmDamageBilling()
        {
            InitializeComponent();

            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.MultiSelect = false;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // remove first, then add, so the handler is attached only ONCE
            // (the designer may already have attached it)
            btnrecord.Click -= btnrecord_Click;
            btnrecord.Click += btnrecord_Click;
            button2.Click -= button2_Click;
            button2.Click += button2_Click;

            ShowClaims();
        }

        private void ShowClaims()
        {
            DamageClaim.LoadPendingFromDb(ConnStr);
            shown = DamageClaim.All.ToList();

            dataGridView2.Rows.Clear();
            foreach (DamageClaim c in shown)
            {
                string enteredBy = string.IsNullOrWhiteSpace(c.EnteredBy) ? "Return / Maintenance" : c.EnteredBy;
                dataGridView2.Rows.Add(
                    c.ClaimID,
                    c.RentalID,
                    c.Customer,
                    c.Vehicle,
                    c.Description,
                    c.Cost.ToString("N2"),
                    enteredBy
                );
            }

            // do not leave the next claim selected, so the next one is never approved by accident
            dataGridView2.ClearSelection();
            dataGridView2.CurrentCell = null;
        }

        private void Decide(bool approve)
        {
            if (busy) return;                                   // already handling a claim

            if (dataGridView2.CurrentRow == null || dataGridView2.CurrentRow.Index < 0
                || dataGridView2.CurrentRow.Index >= shown.Count)
            {
                MessageBox.Show("Click a claim in the table first.");
                return;
            }

            DamageClaim claim = shown[dataGridView2.CurrentRow.Index];

            string action = approve ? "Approve" : "Reject";
            if (MessageBox.Show(
                    $"{action} claim {claim.ClaimID} for {claim.RentalID} ({claim.Cost:N2})?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            busy = true;
            try
            {
                if (approve)
                {
                    if (Invoice.All == null)
                        Invoice.All = new List<Invoice>();

                    Invoice.SyncAll();
                    Invoice inv = Invoice.All.FirstOrDefault(x =>
                        string.Equals(x.Rental, claim.RentalID, StringComparison.OrdinalIgnoreCase));

                    if (inv == null)
                    {
                        inv = new Invoice
                        {
                            InvoiceID = "INV-" + (claim.RentalID?.StartsWith("R", StringComparison.OrdinalIgnoreCase) == true
                                ? claim.RentalID.Substring(1)
                                : claim.RentalID),
                            Rental = claim.RentalID,
                            Customer = claim.Customer
                        };
                        Invoice.All.Add(inv);
                    }

                    inv.AddDamage(claim.Cost, claim.Description);

                    SaveDamageToInvoice(inv, claim.Cost);
                    DeleteClaimFromDb(claim.ClaimID);

                    MessageBox.Show("Approved. Added " + claim.Cost.ToString("N2") + " to " + inv.InvoiceID + ".");
                }
                else
                {
                    DeleteClaimFromDb(claim.ClaimID);
                    MessageBox.Show("Claim rejected.");
                }

                ShowClaims();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while updating claim: " + ex.Message);
            }
            finally
            {
                busy = false;
            }
        }

        private void SaveDamageToInvoice(Invoice inv, decimal addedDamage)
        {
            string rentalCode = inv.Rental ?? "";
            string rentalNumber = rentalCode.TrimStart('R', 'r');
            string status = inv.Outstanding <= 0m ? "Paid" : (inv.Paid > 0m ? "Partial" : "Unpaid");

            const string updateSql = @"
                UPDATE `invoices`
                SET `Subtotal` = COALESCE(`Subtotal`, 0) + @addedDamage,
                    `DamageCharges` = COALESCE(`DamageCharges`, 0) + @addedDamage,
                    `Status` = @status
                WHERE CAST(`RentalId` AS CHAR) IN (@rentalCode, @rentalNumber);";

            // Used only when this rental has no invoice row yet
            const string insertSql = @"
                INSERT INTO `invoices`
                    (`InvoiceId`, `RentalId`, `Customer`, `Subtotal`, `LateFee`, `ExtraCharges`, `DamageCharges`, `Deposit`, `AmountPaid`, `Status`)
                VALUES
                    (@rentalNumber, @rentalNumber, @customer, @subtotal, @late, @extra, @damage, @deposit, @paid, @status);";

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(updateSql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@addedDamage", addedDamage);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@rentalCode", rentalCode);
                cmd.Parameters.AddWithValue("@rentalNumber", rentalNumber);
                if (cmd.ExecuteNonQuery() > 0) return;

                cmd.CommandText = insertSql;
                cmd.Parameters.AddWithValue("@customer", inv.Customer ?? "");
                cmd.Parameters.AddWithValue("@subtotal", inv.Subtotal);
                cmd.Parameters.AddWithValue("@deposit", inv.Deposit);
                cmd.Parameters.AddWithValue("@paid", inv.Paid);
                cmd.Parameters.AddWithValue("@late", inv.LateFee);
                cmd.Parameters.AddWithValue("@extra", inv.ExtraCharges);
                cmd.Parameters.AddWithValue("@damage", inv.DamageCharges);
                cmd.ExecuteNonQuery();
            }
        }

        private void DeleteClaimFromDb(string claimId)
        {
            const string sql = "DELETE FROM `damages` WHERE `Claim` = @claim_id;";

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@claim_id", claimId);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnrecord_Click(object sender, EventArgs e)
        {
            Decide(true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Decide(false);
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
        public string EnteredBy { get; set; } = "Maintenance";
        public string Status { get; set; }

        private static string NextClaimId()
        {
            int max = 0;
            foreach (var c in All)
                if (int.TryParse(c.ClaimID.TrimStart('C'), out int n) && n > max) max = n;
            return "C" + (max + 1);
        }

        public static void CreateFromReturn(RentalRecord rental, MaintenanceRecord job, string description, decimal cost, string connStr)
        {
            if (rental == null) return;

            LoadPendingFromDb(connStr);

            var claim = new DamageClaim
            {
                ClaimID = NextClaimId(),
                MaintenanceID = job?.ID ?? "",
                RentalID = rental.RentalID ?? "",
                Customer = rental.Customer ?? "",
                Vehicle = rental.Vehicle ?? "",
                Description = description ?? "",
                Cost = cost,
                EnteredBy = "Return Form",
                Status = "Pending"
            };

            All.Add(claim);
            UpsertClaimToDb(claim, connStr);
        }

        public static void LoadPendingFromDb(string connStr)
        {
            const string sql = @"
                SELECT `Claim`, `Rental`, `Customer`, `Vehicle`, `Description`, `Estimated cost`, `Entered by`
                FROM `damages`;";

            var loaded = new List<DamageClaim>();

            using (var conn = new MySqlConnection(connStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        loaded.Add(new DamageClaim
                        {
                            ClaimID = reader["Claim"]?.ToString() ?? "",
                            RentalID = reader["Rental"]?.ToString() ?? "",
                            Customer = reader["Customer"]?.ToString() ?? "",
                            Vehicle = reader["Vehicle"]?.ToString() ?? "",
                            Description = reader["Description"]?.ToString() ?? "",
                            Cost = reader["Estimated cost"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Estimated cost"]),
                            EnteredBy = reader["Entered by"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["Entered by"].ToString())
                                ? "Maintenance"
                                : reader["Entered by"].ToString(),
                            Status = "Pending"
                        });
                    }
                }
            }

            All = loaded;
        }

        public static bool Send(MaintenanceRecord m, string connStr = "Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;")
        {
            decimal.TryParse(m.Cost, out decimal cost);
            if (cost <= 0 || m.RentalID == null) return false;

            DamageClaim claim = All.FirstOrDefault(c => c.MaintenanceID == m.ID);
            if (claim == null)
            {
                RentalRecord r = RentalRecord.All.FirstOrDefault(x => x.RentalID == m.RentalID);
                if (r == null) return false;

                LoadPendingFromDb(connStr);

                claim = new DamageClaim
                {
                    ClaimID = NextClaimId(),
                    MaintenanceID = m.ID,
                    RentalID = r.RentalID,
                    Customer = r.Customer,
                    Vehicle = m.Vehicle,
                    Description = m.Work,
                    EnteredBy = "Maintenance",
                    Status = "Pending",
                    Cost = cost
                };
                All.Add(claim);
                UpsertClaimToDb(claim, connStr);
                return true;
            }

            if (claim.Status != "Pending") return false;

            claim.Cost = cost;
            UpsertClaimToDb(claim, connStr);
            return true;
        }

        private static void UpsertClaimToDb(DamageClaim claim, string connStr)
        {
            const string sql = @"
                INSERT INTO `damages`
                    (`Claim`, `Rental`, `Customer`, `Vehicle`, `Description`, `Estimated cost`, `Entered by`)
                VALUES
                    (@claim, @rental, @customer, @vehicle, @description, @cost, @entered_by)
                ON DUPLICATE KEY UPDATE
                    `Estimated cost` = VALUES(`Estimated cost`),
                    `Description` = VALUES(`Description`);";

            using (var conn = new MySqlConnection(connStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@claim", claim.ClaimID);
                cmd.Parameters.AddWithValue("@rental", claim.RentalID);
                cmd.Parameters.AddWithValue("@customer", claim.Customer);
                cmd.Parameters.AddWithValue("@vehicle", claim.Vehicle);
                cmd.Parameters.AddWithValue("@description", claim.Description);
                cmd.Parameters.AddWithValue("@cost", claim.Cost);
                cmd.Parameters.AddWithValue("@entered_by", claim.EnteredBy);
                cmd.ExecuteNonQuery();
            }
        }
    }
}