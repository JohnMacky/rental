using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace rental
{
    public class BillingManager : BaseManager
    {
        public List<Invoice> GetInvoices()
        {
            DataTable rows = GetTable("SELECT RentalId, InvoiceNumber, Subtotal, " +
                "DepositApplied, AmountPaid FROM invoices ORDER BY InvoiceNumber");
            var invoices = new List<Invoice>();

            foreach (DataRow row in rows.Rows)
            {
                int rentalId = Convert.ToInt32(row["RentalId"]);
                decimal subtotal = row["Subtotal"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Subtotal"]);
                decimal deposit = row["DepositApplied"] == DBNull.Value ? 0m : Convert.ToDecimal(row["DepositApplied"]);
                decimal paid = row["AmountPaid"] == DBNull.Value ? 0m : Convert.ToDecimal(row["AmountPaid"]);
                decimal outstanding = Math.Max(0m, subtotal - deposit - paid);

                invoices.Add(new Invoice
                {
                    InvoiceID = Convert.ToString(row["InvoiceNumber"]),
                    Rental = "R" + rentalId,
                    Customer = "Rental " + rentalId,
                    Subtotal = subtotal,
                    RentalCharges = subtotal,
                    Deposit = deposit,
                    Paid = paid,
                    Outstanding = outstanding,
                    Status = outstanding == 0m ? "Paid" : (deposit + paid > 0m ? "Partial" : "Unpaid")
                });
            }

            return invoices;
        }

        public int CreateInvoice(int rentalId, decimal subtotal, decimal deposit)
        {
            DataTable existing = GetTable("SELECT 1 FROM invoices WHERE RentalId=@r LIMIT 1",
                P("@r", rentalId));
            if (existing.Rows.Count > 0)
            {
                Run("UPDATE invoices SET Subtotal=@s, DepositApplied=@d WHERE RentalId=@r",
                    P("@s", subtotal), P("@d", deposit), P("@r", rentalId));
                return 0;
            }

            return Run("INSERT INTO invoices (RentalId, InvoiceNumber, Subtotal, " +
                "DepositApplied) VALUES (@r, @n, @s, @d)",
                P("@r", rentalId), P("@n", "INV-" + DateTime.Now.ToString("yyyyMMddHHmmssfff")),
                P("@s", subtotal), P("@d", deposit));
        }

        public decimal GetAmountPaid(int rentalId)
        {
            DataTable invoice = GetTable("SELECT AmountPaid FROM invoices WHERE RentalId=@r LIMIT 1",
                P("@r", rentalId));
            return invoice.Rows.Count == 0 || invoice.Rows[0]["AmountPaid"] == DBNull.Value
                ? 0m
                : Convert.ToDecimal(invoice.Rows[0]["AmountPaid"]);
        }

        public void Pay(int rentalId, decimal amount, string method)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException("amount", "Payment must be greater than zero.");
            if (string.IsNullOrWhiteSpace(method)) throw new ArgumentException("A payment method is required.", "method");

            using (var conn = MySQL.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    using (var cmd = new MySqlCommand(
                        "SELECT GREATEST(0, Subtotal - DepositApplied - AmountPaid) " +
                        "FROM invoices WHERE RentalId=@r FOR UPDATE", conn, tx))
                    {
                        cmd.Parameters.Add(P("@r", rentalId));
                        object result = cmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                            throw new InvalidOperationException("No invoice exists for this rental.");

                        decimal outstanding = Convert.ToDecimal(result);
                        if (amount > outstanding)
                            throw new InvalidOperationException("Payment exceeds the invoice balance.");
                    }

                    Run(conn, tx, "INSERT INTO payments (RentalId, PaymentType, Amount, Method) " +
                        "VALUES (@r, 'Final', @a, @m)",
                        P("@r", rentalId), P("@a", amount), P("@m", method));

                    Run(conn, tx, "UPDATE invoices SET AmountPaid = AmountPaid + @a " +
                        "WHERE RentalId=@r", P("@a", amount), P("@r", rentalId));

                    tx.Commit();
                }
            }
        }
    }
}
