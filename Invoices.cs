using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;

namespace rental
{
    public class Invoice
    {
        public static List<Invoice> All = new List<Invoice>();
        private const decimal LateFeeMultiplier = 1.5m;

        public static Dictionary<DateTime, decimal> PaidPerDay = new Dictionary<DateTime, decimal>();

        public string InvoiceID { get; set; }
        public string Customer { get; set; }
        public string Rental { get; set; }
        public decimal RentalCharges { get; set; }
        public decimal LateFee { get; set; }
        public decimal ExtraCharges { get; set; }
        public decimal DamageCharges { get; set; }
        public string Notes { get; set; } = "";
        public decimal Subtotal { get; set; }
        public decimal Deposit { get; set; }
        public decimal Paid { get; set; }
        public decimal Outstanding { get; set; }
        public string Status { get; set; }
        public decimal Change { get; set; }
        public DateTime? ReturnedOn { get; set; }

        public decimal Rate { get; set; }
        public int PlannedDays { get; set; }
        public DateTime PlannedReturn { get; set; }

        public decimal? DatabaseSubtotal { get; set; }

        public void AddPayment(decimal amount)
        {
            Paid += amount;

            PaidPerDay.TryGetValue(DateTime.Today, out decimal soFar);
            PaidPerDay[DateTime.Today] = soFar + amount;
            Recalculate();
        }

        public void AddExtra(decimal amount, string note)
        {
            ExtraCharges += amount;
            if (DatabaseSubtotal.HasValue) DatabaseSubtotal += amount;
            AddNote("Extra: " + note);
            Recalculate();
        }

        public void AddDamage(decimal amount, string note)
        {
            DamageCharges += amount;
            if (DatabaseSubtotal.HasValue) DatabaseSubtotal += amount;
            AddNote("Damage: " + note);
            Recalculate();
        }

        private void AddNote(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || text.EndsWith(": ")) return;
            Notes = Notes == "" ? text : Notes + "; " + text;
        }

        public void Recalculate()
        {
            DateTime end = ReturnedOn.HasValue ? ReturnedOn.Value.Date : DateTime.Today;
            int lateDays = Math.Max(0, (end - PlannedReturn).Days);

            if (DatabaseSubtotal.HasValue)
            {
                Subtotal = DatabaseSubtotal.Value;
                RentalCharges = Math.Max(0, Subtotal - LateFee - ExtraCharges - DamageCharges);
            }
            else
            {
                LateFee = lateDays * Rate * LateFeeMultiplier;
                RentalCharges = PlannedDays * Rate;
                Subtotal = RentalCharges + LateFee + ExtraCharges + DamageCharges;
            }

            Outstanding = Math.Max(0, Subtotal - Deposit - Paid);

            if (ReturnedOn == null)
                Status = lateDays > 0 ? "Overdue" : "Rented";
            else if (Outstanding == 0)
                Status = "Paid";
            else
                Status = (Paid + Deposit) > 0 ? "Partial" : "Unpaid";
        }

        // NEW: tells us when a car came back. Empty means it is not back yet.
        public static DateTime? GetReturnDate(RentalRecord r)
        {
            if (r.Status != "Returned") return null;
            return r.ActualReturn ?? ParseDate(r.ReturnDate);
        }

        public void SetRentalInfo(RentalRecord r)
        {
            if (r == null) return;

            DateTime pickup = ParseDate(r.PickUpDate);
            PlannedReturn = ParseDate(r.ReturnDate);
            PlannedDays = Math.Max(1, (PlannedReturn - pickup).Days);

            decimal.TryParse(r.Rate, out decimal rate);
            Rate = rate;
            ReturnedOn = GetReturnDate(r);   // NEW
        }

        public void SaveChargesToDatabase()
        {
            string rentalCode = Rental ?? "";
            string rentalNumber = rentalCode.TrimStart('R', 'r');
            string status = Outstanding <= 0m ? "Paid" : (Paid > 0m ? "Partial" : "Unpaid");

            const string updateSql = @"
                UPDATE `invoices`
                SET `Subtotal` = @subtotal, `LateFee` = @late, `ExtraCharges` = @extra,
                    `DamageCharges` = @damage, `Status` = @status
                WHERE CAST(`RentalId` AS CHAR) IN (@rentalCode, @rentalNumber);";

            const string insertSql = @"
                INSERT INTO `invoices`
                    (`InvoiceId`, `RentalId`, `Customer`, `Subtotal`, `LateFee`, `ExtraCharges`,
                     `DamageCharges`, `Deposit`, `AmountPaid`, `Status`)
                VALUES
                    (@rentalNumber, @rentalNumber, @customer, @subtotal, @late, @extra,
                     @damage, @deposit, @paid, @status);";

            using (var conn = new MySqlConnection("Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;"))
            using (var cmd = new MySqlCommand(updateSql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@subtotal", Subtotal);
                cmd.Parameters.AddWithValue("@late", LateFee);
                cmd.Parameters.AddWithValue("@extra", ExtraCharges);
                cmd.Parameters.AddWithValue("@damage", DamageCharges);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@rentalCode", rentalCode);
                cmd.Parameters.AddWithValue("@rentalNumber", rentalNumber);
                if (cmd.ExecuteNonQuery() > 0) return;

                cmd.CommandText = insertSql;
                cmd.Parameters.AddWithValue("@customer", Customer ?? "");
                cmd.Parameters.AddWithValue("@deposit", Deposit);
                cmd.Parameters.AddWithValue("@paid", Paid);
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadFrom(RentalRecord r)
        {
            DateTime pickup = ParseDate(r.PickUpDate);
            PlannedReturn = ParseDate(r.ReturnDate);
            PlannedDays = Math.Max(1, (PlannedReturn - pickup).Days);

            decimal.TryParse(r.Rate, out decimal rate);
            decimal.TryParse(r.DownPayment, out decimal deposit);
            Rate = rate;
            Deposit = deposit;

            Recalculate();
        }

        private static DateTime ParseDate(string text)
        {
            return DateTime.TryParse(text, out DateTime d) ? d.Date : DateTime.Today;
        }

        private static Invoice FindOrCreate(RentalRecord r)
        {
            Invoice inv = All.FirstOrDefault(x => x.Rental == r.RentalID);
            if (inv == null)
            {
                inv = new Invoice
                {
                    InvoiceID = "INV" + (All.Count + 1),
                    Customer = r.Customer,
                    Rental = r.RentalID
                };
                All.Add(inv);
            }
            return inv;
        }

        public static void SyncAll()
        {
            foreach (RentalRecord r in RentalRecord.All)
            {
                if (r.Status != "Rented" && r.Status != "Returned") continue;

                Invoice inv = FindOrCreate(r);
                if (r.Status == "Returned" && inv.ReturnedOn == null)
                    inv.ReturnedOn = GetReturnDate(r);   // NEW
                inv.LoadFrom(r);
            }
        }

        public static Invoice MarkReturned(RentalRecord r, DateTime returnedOn)
        {
            Invoice inv = FindOrCreate(r);
            inv.ReturnedOn = returnedOn.Date;
            inv.LoadFrom(r);

            if (inv.DatabaseSubtotal.HasValue)
            {
                int lateDays = Math.Max(0, (returnedOn.Date - inv.PlannedReturn).Days);
                decimal late = lateDays * inv.Rate * LateFeeMultiplier;
                if (late > inv.LateFee)
                {
                    inv.DatabaseSubtotal += late - inv.LateFee;
                    inv.LateFee = late;
                    inv.Recalculate();
                }
            }

            return inv;
        }
    }
}