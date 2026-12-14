using System;
using System.Collections.Generic;
using System.Linq;

namespace rental
{
    public class Invoice
    {
        public static List<Invoice> All = new List<Invoice>();
        private const decimal LateFeeMultiplier = 1.5m;   // late days cost 1.5x the daily rate

        // money recorded per day: (date, total paid that day). Used by the Dashboard.
        public static Dictionary<DateTime, decimal> PaidPerDay = new Dictionary<DateTime, decimal>();

        public string InvoiceID { get; set; }
        public string Customer { get; set; }
        public string Rental { get; set; }              // RentalID
        public decimal RentalCharges { get; set; }
        public decimal LateFee { get; set; }
        public decimal ExtraCharges { get; set; }       // from the Return Form
        public decimal DamageCharges { get; set; }      // from Damage Billing
        public string Notes { get; set; } = "";
        public decimal Subtotal { get; set; }
        public decimal Deposit { get; set; }
        public decimal Paid { get; set; }
        public decimal Outstanding { get; set; }
        public string Status { get; set; }
        public DateTime? ReturnedOn { get; set; }       // empty while the car is still rented

        public decimal Rate { get; set; }
        public int PlannedDays { get; set; }
        public DateTime PlannedReturn { get; set; }

        public void AddPayment(decimal amount)
        {
            Paid += amount;

            PaidPerDay.TryGetValue(DateTime.Today, out decimal soFar);   // today's total so far
            PaidPerDay[DateTime.Today] = soFar + amount;                 // add this payment
            Recalculate();
        }

        public void AddExtra(decimal amount, string note)
        {
            ExtraCharges += amount;
            AddNote("Extra: " + note);
            Recalculate();
        }

        public void AddDamage(decimal amount, string note)
        {
            DamageCharges += amount;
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

            RentalCharges = PlannedDays * Rate;
            LateFee = lateDays * Rate * LateFeeMultiplier;
            Subtotal = RentalCharges + LateFee + ExtraCharges + DamageCharges;
            Outstanding = Math.Max(0, Subtotal - Deposit - Paid);

            if (ReturnedOn == null)
                Status = lateDays > 0 ? "Overdue" : "Rented";
            else if (Outstanding == 0)
                Status = "Paid";
            else
                Status = (Paid + Deposit) > 0 ? "Partial" : "Unpaid";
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

        // makes or updates an invoice for every Rented and Returned rental
        public static void SyncAll()
        {
            foreach (RentalRecord r in RentalRecord.All)
            {
                if (r.Status != "Rented" && r.Status != "Returned") continue;

                Invoice inv = FindOrCreate(r);
                if (r.Status == "Returned" && inv.ReturnedOn == null)
                    inv.ReturnedOn = DateTime.Today;
                inv.LoadFrom(r);
            }
        }

        // called by the Return Form
        public static Invoice MarkReturned(RentalRecord r, DateTime returnedOn)
        {
            Invoice inv = FindOrCreate(r);
            inv.ReturnedOn = returnedOn.Date;
            inv.LoadFrom(r);
            return inv;
        }
    }
}