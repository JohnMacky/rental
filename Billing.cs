using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class Billing : UserControl
    {
        private const string ConnStr = "server=localhost;database=vehiclerentaldb;uid=root;pwd=;";
        private const string InvoicesTable = "invoices";

        // search box, created in code so the designer does not need to change
        private Label lblSearchInvoice;
        private TextBox txtSearchInvoice;

        public Billing()
        {
            InitializeComponent();
            panel1.Dock = DockStyle.Top;
            panel1.Height = 56;
            label10.Text = "Billing";

            CreateSearchBox();

            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnrecord.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnprint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btndamage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgvInvoices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvLines.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutBilling();
            LayoutBilling();

            SetUpColumns();

            dgvInvoices.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0) ShowDetails();
            };

            VisibleChanged += (s, e) =>
            {
                if (Visible) ShowInvoices();
            };

            ShowInvoices();
        }

        private void CreateSearchBox()
        {
            lblSearchInvoice = new Label();
            lblSearchInvoice.Text = "Search";
            lblSearchInvoice.AutoSize = true;
            lblSearchInvoice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearchInvoice.ForeColor = Color.FromArgb(55, 65, 81);

            txtSearchInvoice = new TextBox();
            txtSearchInvoice.Width = 260;
            txtSearchInvoice.Font = new Font("Segoe UI", 9F);
            txtSearchInvoice.BorderStyle = BorderStyle.FixedSingle;
            txtSearchInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearchInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // filter as you type (does not reload the database, only the table)
            txtSearchInvoice.TextChanged += (s, e) => FillInvoiceTable();

            Controls.Add(lblSearchInvoice);
            Controls.Add(txtSearchInvoice);
            lblSearchInvoice.BringToFront();
            txtSearchInvoice.BringToFront();
        }

        private void SetUpColumns()
        {
            dgvInvoices.Columns.Clear();
            dgvInvoices.Columns.Add("InvoiceID", "Invoice");
            dgvInvoices.Columns.Add("Customer", "Customer");
            dgvInvoices.Columns.Add("Rental", "Rental");
            dgvInvoices.Columns.Add("Subtotal", "Subtotal");
            dgvInvoices.Columns.Add("Deposit", "Deposit");
            dgvInvoices.Columns.Add("Paid", "Paid");
            dgvInvoices.Columns.Add("Outstanding", "Outstanding");
            dgvInvoices.Columns.Add("Change", "Change");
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

        private string FormatInvoiceCode(string rawInvoiceId, string formattedRentalId)
        {
            string trimmed = (rawInvoiceId ?? "").Trim();
            if (trimmed.StartsWith("INV-", StringComparison.OrdinalIgnoreCase))
                return trimmed.ToUpperInvariant();

            if (int.TryParse(trimmed, out int num) && num > 0)
                return "INV-" + num;

            if (!string.IsNullOrEmpty(formattedRentalId) && formattedRentalId.StartsWith("R", StringComparison.OrdinalIgnoreCase))
                return "INV-" + formattedRentalId.Substring(1);

            return string.IsNullOrEmpty(trimmed) ? "INV-1" : trimmed;
        }

        private string FormatRentalCode(string rawRentalId)
        {
            string trimmed = (rawRentalId ?? "").Trim();
            if (string.IsNullOrEmpty(trimmed)) return "R1";
            if (trimmed.StartsWith("R", StringComparison.OrdinalIgnoreCase))
                return "R" + trimmed.Substring(1);
            if (int.TryParse(trimmed, out int num) && num > 0)
                return "R" + num;
            return trimmed;
        }

        private int GetInvoiceNumber(string invoiceId)
        {
            string digits = (invoiceId ?? "").Replace("INV-", "").Trim();
            return int.TryParse(digits, out int n) ? n : 0;
        }

        // Loads from the database, then fills the table (respecting the search box)
        public void ShowInvoices()
        {
            Dictionary<string, decimal> previousChanges = Invoice.All?
                .Where(x => !string.IsNullOrEmpty(x.InvoiceID))
                .GroupBy(x => x.InvoiceID)
                .ToDictionary(g => g.Key, g => g.Last().Change)
                ?? new Dictionary<string, decimal>();

            if (Invoice.All == null)
                Invoice.All = new List<Invoice>();

            try
            {
                Invoice.All = LoadInvoicesFromDatabase();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not load billing data from the database: " + ex.Message,
                    "Billing error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            SyncRentalsToInvoices();

            foreach (Invoice inv in Invoice.All)
            {
                if (!string.IsNullOrEmpty(inv.InvoiceID) && previousChanges.TryGetValue(inv.InvoiceID, out decimal prevChange))
                {
                    inv.Change = prevChange;
                }
            }
            Invoice.All = Invoice.All
                .OrderByDescending(x => GetInvoiceNumber(x.InvoiceID))
                .ToList();

            FillInvoiceTable();
        }

        // Shows the invoices that match the search box (empty box = show all)
        private void FillInvoiceTable()
        {
            string word = (txtSearchInvoice?.Text ?? "").Trim().ToLower();

            dgvInvoices.Rows.Clear();
            dgvLines.Rows.Clear();

            foreach (Invoice inv in Invoice.All)
            {
                string haystack = $"{inv.InvoiceID} {inv.Rental} {inv.Customer}".ToLower();
                if (word.Length > 0 && !haystack.Contains(word)) continue;

                dgvInvoices.Rows.Add(
                    inv.InvoiceID,
                    inv.Customer,
                    inv.Rental,
                    inv.Subtotal.ToString("N2"),
                    inv.Deposit.ToString("N2"),
                    inv.Paid.ToString("N2"),
                    inv.Outstanding.ToString("N2"),
                    inv.Change.ToString("N2"),
                    inv.Outstanding <= 0m ? "Fully Paid" : "Pending");
            }

            dgvInvoices.ClearSelection();
        }

        private List<Invoice> LoadInvoicesFromDatabase()
        {
            var list = new List<Invoice>();
            string sql = $"SELECT InvoiceId, RentalId, Customer, Subtotal, Deposit, AmountPaid, Status, LateFee, ExtraCharges, DamageCharges FROM {InvoicesTable};";

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string rentalCode = FormatRentalCode(reader["RentalId"]?.ToString());
                        string invoiceCode = FormatInvoiceCode(reader["InvoiceId"]?.ToString(), rentalCode);
                        string customer = reader["Customer"]?.ToString() ?? "";
                        decimal subtotal = reader["Subtotal"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Subtotal"]);
                        decimal deposit = reader["Deposit"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Deposit"]);
                        decimal paid = reader["AmountPaid"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["AmountPaid"]);
                        decimal lateFee = reader["LateFee"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["LateFee"]);
                        decimal extra = reader["ExtraCharges"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["ExtraCharges"]);
                        decimal damage = reader["DamageCharges"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["DamageCharges"]);

                        var inv = new Invoice
                        {
                            InvoiceID = invoiceCode,
                            Rental = rentalCode,
                            Customer = customer,
                            DatabaseSubtotal = subtotal,
                            LateFee = lateFee,
                            ExtraCharges = extra,
                            DamageCharges = damage,
                            Deposit = deposit,
                            Paid = paid
                        };
                        inv.SetRentalInfo(RentalRecord.All?.FirstOrDefault(x =>
                            string.Equals(x.RentalID, rentalCode, StringComparison.OrdinalIgnoreCase)));
                        inv.Recalculate();
                        list.Add(inv);
                    }
                }
            }

            return list;
        }

        private void SaveInvoicePaymentToDatabase(Invoice inv)
        {
            string rentalCode = inv.Rental ?? "";
            string rentalNumber = rentalCode.TrimStart('R', 'r');
            string newStatus = inv.Outstanding <= 0m ? "Paid" : "Partial";

            string updateSql = $@"
                UPDATE {InvoicesTable}
                SET AmountPaid = @AmountPaid,
                    Status = @Status
                WHERE CAST(RentalId AS CHAR) IN (@RentalCode, @RentalNumber);";

            string insertSql = $@"
                INSERT INTO {InvoicesTable}
                    (InvoiceId, RentalId, Customer, Subtotal, LateFee, ExtraCharges, DamageCharges, Deposit, AmountPaid, Status)
                VALUES
                    (@RentalNumber, @RentalNumber, @Customer, @Subtotal, @LateFee, @ExtraCharges, @DamageCharges, @Deposit, @AmountPaid, @Status);";

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(updateSql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@AmountPaid", inv.Paid);
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@RentalCode", rentalCode);
                cmd.Parameters.AddWithValue("@RentalNumber", rentalNumber);
                if (cmd.ExecuteNonQuery() > 0) return;

                cmd.CommandText = insertSql;
                cmd.Parameters.AddWithValue("@Customer", inv.Customer ?? "");
                cmd.Parameters.AddWithValue("@Subtotal", inv.Subtotal);
                cmd.Parameters.AddWithValue("@Deposit", inv.Deposit);
                cmd.Parameters.AddWithValue("@LateFee", inv.LateFee);
                cmd.Parameters.AddWithValue("@ExtraCharges", inv.ExtraCharges);
                cmd.Parameters.AddWithValue("@DamageCharges", inv.DamageCharges);
                cmd.ExecuteNonQuery();
            }
        }

        private void SyncRentalsToInvoices()
        {
            if (RentalRecord.All == null) return;

            foreach (RentalRecord r in RentalRecord.All)
            {
                if (string.IsNullOrWhiteSpace(r.RentalID)) continue;
                if (string.Equals(r.Status, "Cancelled", StringComparison.OrdinalIgnoreCase)) continue;

                string rentalCode = FormatRentalCode(r.RentalID);
                bool exists = Invoice.All.Any(inv =>
                    string.Equals(inv.Rental, rentalCode, StringComparison.OrdinalIgnoreCase));
                if (exists) continue;

                decimal.TryParse(r.Rate, out decimal rate);
                decimal.TryParse(r.DownPayment, out decimal deposit);

                int plannedDays = 1;
                DateTime plannedReturn = DateTime.Today;
                if (DateTime.TryParse(r.PickUpDate, out DateTime pickUp) &&
                    DateTime.TryParse(r.ReturnDate, out DateTime returnDate))
                {
                    int diff = (returnDate.Date - pickUp.Date).Days;
                    plannedDays = Math.Max(1, diff);
                    plannedReturn = returnDate.Date;
                }

                decimal rentalCharges = rate * plannedDays;
                string numericPart = rentalCode.StartsWith("R", StringComparison.OrdinalIgnoreCase)
                    ? rentalCode.Substring(1)
                    : rentalCode;

                var newInvoice = new Invoice
                {
                    InvoiceID = "INV-" + numericPart,
                    Customer = r.Customer ?? "",
                    Rental = rentalCode,
                    PlannedDays = plannedDays,
                    Rate = rate,
                    RentalCharges = rentalCharges,
                    LateFee = 0m,
                    ExtraCharges = 0m,
                    DamageCharges = 0m,
                    Deposit = deposit,
                    Paid = 0m,
                    Notes = r.Notes ?? "",
                    PlannedReturn = plannedReturn,
                    ReturnedOn = Invoice.GetReturnDate(r)   // NEW
                };
                newInvoice.Recalculate();
                Invoice.All.Add(newInvoice);
            }
        }

        private bool TryGetDatabaseRentalId(string rentalId, out int databaseId)
        {
            databaseId = 0;
            if (string.IsNullOrEmpty(rentalId)) return false;

            string numericPart = rentalId.StartsWith("R", StringComparison.OrdinalIgnoreCase)
                ? rentalId.Substring(1)
                : rentalId;

            return int.TryParse(numericPart, out databaseId) && databaseId > 0;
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

            if (inv.Change > 0m)
            {
                dgvLines.Rows.Add("Change", inv.Change.ToString("N2"));
            }

            if (!string.IsNullOrEmpty(inv.Notes)) dgvLines.Rows.Add("Notes: " + inv.Notes, "");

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

            // search box sits to the left of the Damage button, lined up with the buttons
            if (txtSearchInvoice != null)
            {
                int boxY = 76 + Math.Max(0, (btnrecord.Height - txtSearchInvoice.Height) / 2);
                int boxX = Math.Max(margin + 200, btndamage.Left - 16 - txtSearchInvoice.Width);
                txtSearchInvoice.Location = new Point(boxX, boxY);
                lblSearchInvoice.Location = new Point(boxX - lblSearchInvoice.Width - 8, boxY + 2);
            }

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
            if (inv.Outstanding <= 0m)
            {
                MessageBox.Show("This invoice has no balance.");
                return;
            }

            using (frmRecordPayment rpayment = new frmRecordPayment())
            {
                if (rpayment.ShowDialog(this) != DialogResult.OK) return;

                if (rpayment.Amount <= 0m)
                {
                    MessageBox.Show("Enter a payment amount greater than 0.00.");
                    return;
                }

                if (!TryGetDatabaseRentalId(inv.Rental, out int rentalId))
                {
                    MessageBox.Show("The rental ID " + inv.Rental + " is not a valid database rental ID.");
                    return;
                }

                decimal tendered = rpayment.Amount;
                decimal appliedAmount = Math.Min(tendered, inv.Outstanding);
                decimal change = Math.Max(0m, tendered - inv.Outstanding);

                try
                {
                    inv.AddPayment(appliedAmount);
                    inv.Change = change;
                    SaveInvoicePaymentToDatabase(inv);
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

                string note = "Paid " + tendered.ToString("N2") + " by " + rpayment.Method;
                if (change > 0m)
                {
                    note += " (Change: " + change.ToString("N2") + ")";
                }
                inv.Notes = string.IsNullOrEmpty(inv.Notes) ? note : inv.Notes + "; " + note;

                if (change > 0m)
                {
                    MessageBox.Show("Payment recorded.\nChange to return: " + change.ToString("N2"),
                        "Change", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            ShowInvoices();

            foreach (DataGridViewRow row in dgvInvoices.Rows)
            {
                if (row.Cells["InvoiceID"].Value?.ToString() == inv.InvoiceID)
                {
                    dgvInvoices.CurrentCell = row.Cells[0];
                    ShowDetails();
                    break;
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

        private void Billing_Load(object sender, EventArgs e)
        {
            ShowInvoices();
        }

        private void dgvLines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}