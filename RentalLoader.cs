using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;

namespace rental
{
    // Loads saved rentals/reservations from the database into RentalRecord.All
    public static class RentalLoader
    {
        private const string ConnStr = "Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;";

        private class Row
        {
            public int RentalId, VehicleId;
            public string DbStatus, VehicleStatus, Customer, Make, Model, Transmission;
            public DateTime Pickup, Expected;
            public decimal Deposit, DailyRate;
            public int Odometer;
        }

        // Adds database rentals that are not already in the list (keeps anything already in memory)
        public static void LoadMissing()
        {
            var rows = new List<Row>();

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(@"
                SELECT r.RentalId, r.VehicleId, r.PickupDate, r.ExpectedReturn, r.StartOdometer,
                       r.DepositPaid, r.Status,
                       c.FullName, v.Make, v.Model, v.Transmission, v.DailyRate, v.Status AS VehicleStatus
                FROM rentals r
                JOIN customers c ON c.CustomerId = r.CustomerId
                JOIN vehicles  v ON v.VehicleId  = r.VehicleId
                ORDER BY r.RentalId;", conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        rows.Add(new Row
                        {
                            RentalId = rd.GetInt32("RentalId"),
                            VehicleId = rd.GetInt32("VehicleId"),
                            Pickup = rd.GetDateTime("PickupDate"),
                            Expected = rd.GetDateTime("ExpectedReturn"),
                            Odometer = rd.GetInt32("StartOdometer"),
                            Deposit = rd.GetDecimal("DepositPaid"),
                            DbStatus = rd.GetString("Status"),
                            Customer = rd.GetString("FullName"),
                            Make = rd.GetString("Make"),
                            Model = rd.GetString("Model"),
                            Transmission = rd.GetString("Transmission"),
                            DailyRate = rd.GetDecimal("DailyRate"),
                            VehicleStatus = rd.GetString("VehicleStatus")
                        });
                    }
                }
            }

            // Only the newest Active rental of a car can match the car's current status
            var latestActive = rows.Where(x => x.DbStatus == "Active")
                                   .GroupBy(x => x.VehicleId)
                                   .ToDictionary(g => g.Key, g => g.Max(x => x.RentalId));

            foreach (Row x in rows)
            {
                string id = "R" + x.RentalId;
                if (RentalRecord.All.Any(existing => existing.RentalID == id)) continue;   // already in memory

                string status;
                if (x.DbStatus == "Completed") status = "Returned";
                else if (latestActive[x.VehicleId] != x.RentalId) status = "Cancelled";
                else if (x.VehicleStatus == "Reserved") status = "Reserved";
                else if (x.VehicleStatus == "Rented") status = "Rented";
                else status = "Cancelled";                                   // Active but the car is Available again

                RentalRecord r = new RentalRecord();
                r.RentalID = id;
                r.Status = status;
                r.Transmission = x.Transmission;
                r.VehicleID = $"{x.VehicleId}";
                r.Customer = x.Customer;
                r.Vehicle = $"{x.Make} {x.Model}";
                r.PickUpDate = x.Pickup.ToShortDateString();
                r.ReturnDate = x.Expected.ToShortDateString();
                r.DownPayment = x.Deposit.ToString("0.##");
                r.Rate = x.DailyRate.ToString("0.##");
                r.MileageBefore = x.Odometer.ToString();
                r.Notes = "";
                RentalRecord.All.Add(r);
            }
        }
    }
}