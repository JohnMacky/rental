using System;
using System.Collections.Generic;   // lets us use List
using System.Linq;
using MySql.Data.MySqlClient;

namespace rental                    // same "family name" as your project
{
    public class RentalRecord       // a blank rental slip
    {
        private const string ConnStr = "Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;";

        // one list that keeps all the slips. It is filled from the database the first time it is used.
        private static List<RentalRecord> all;
        private static bool vehicleInfoMissing;   // true until rate and transmission are filled in
        public static List<RentalRecord> All
        {
            get
            {
                if (all == null)
                {
                    all = new List<RentalRecord>();
                    try { LoadFromDatabase(); }
                    catch (Exception ex)         // keep going with an empty list, but show why
                    {
                        System.Windows.Forms.MessageBox.Show("Could not load rentals from the database: " + ex.Message,
                            "Rental loading error");
                    }
                }
                if (vehicleInfoMissing && Car.vehicleList != null)
                    FillVehicleInfo();
                return all;
            }
            set { all = value; }
        }

        // each line below is one blank space on the slip
        public string RentalID { get; set; }       // R1, R2, R3
        public string Status { get; set; }         // Reserved, Rented, Returned, Cancelled
        public string Transmission { get; set; }   // Manual or Automatic
        public string VehicleID { get; set; }      // the car's ID
        public string Customer { get; set; }       // who rented it
        public string Vehicle { get; set; }        // the car's name
        public string PickUpDate { get; set; }     // when they get it
        public string ReturnDate { get; set; }     // when they bring it back
        public string DownPayment { get; set; }    // money paid first
        public string Rate { get; set; }           // rent price
        public string MileageBefore { get; set; }  // mileage before renting
        public string Notes { get; set; }          // extra remarks (not saved in the database)
        public DateTime? ActualReturn { get; set; } // NEW: the day the car really came back

        public static void LoadFromDatabase()
        {
            const string sql = @"
                SELECT r.RentalId, r.VehicleId, r.PickupDate, r.ExpectedReturn,
                       r.StartOdometer, r.DepositPaid, r.Status, r.ActualReturn,
                       c.FullName, v.Make, v.Model
                FROM rentals r
                LEFT JOIN customers c ON c.CustomerId = r.CustomerId
                LEFT JOIN vehicles v ON v.VehicleId = r.VehicleId
                ORDER BY r.RentalId;";

            var loaded = new List<RentalRecord>();

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string vehicleId = reader["VehicleId"].ToString();
                        string status = reader["Status"].ToString();
                        if (status == "Active") status = "Rented";          // older rows
                        else if (status == "Completed") status = "Returned";

                        // rate and transmission come from the vehicle list, if it is loaded
                        Vehicle car = Car.vehicleList?.FirstOrDefault(c => $"{c.CarID}" == vehicleId);

                        if (car == null) vehicleInfoMissing = true;

                        loaded.Add(new RentalRecord
                        {
                            RentalID = "R" + reader["RentalId"],
                            Status = status,
                            Transmission = car != null ? $"{car.Transmission}" : "",
                            VehicleID = vehicleId,
                            Customer = reader["FullName"] == DBNull.Value ? "" : reader["FullName"].ToString(),
                            Vehicle = (reader["Make"] + " " + reader["Model"]).Trim(),
                            PickUpDate = Convert.ToDateTime(reader["PickupDate"]).ToShortDateString(),
                            ReturnDate = Convert.ToDateTime(reader["ExpectedReturn"]).ToShortDateString(),
                            DownPayment = Convert.ToDecimal(reader["DepositPaid"]).ToString("0.00"),
                            Rate = car != null ? $"{car.RentPrice}" : "",
                            MileageBefore = reader["StartOdometer"].ToString(),
                            Notes = "",
                            ActualReturn = reader["ActualReturn"] == DBNull.Value                 // NEW
                                ? (DateTime?)null : Convert.ToDateTime(reader["ActualReturn"])    // NEW
                        });
                    }
                }
            }

            all = loaded;
        }

        // the vehicle list may load after the rentals, so fill in rate and transmission later
        private static void FillVehicleInfo()
        {
            vehicleInfoMissing = false;
            foreach (RentalRecord r in all)
            {
                Vehicle car = Car.vehicleList.FirstOrDefault(c => $"{c.CarID}" == r.VehicleID);
                if (car == null) { vehicleInfoMissing = true; continue; }

                r.Transmission = $"{car.Transmission}";
                r.Rate = $"{car.RentPrice}";
            }
        }

        private static bool TryGetNumber(string rentalId, out int number)
        {
            number = 0;
            if (string.IsNullOrEmpty(rentalId)) return false;
            return int.TryParse(rentalId.TrimStart('R', 'r'), out number);
        }

        public static void SaveStatus(string rentalId, string status)
        {
            if (!TryGetNumber(rentalId, out int id)) return;

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand("UPDATE rentals SET Status = @status WHERE RentalId = @id;", conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void SaveReturn(string rentalId, DateTime returnedOn, int mileage, int fuelPercent)
        {
            if (!TryGetNumber(rentalId, out int id)) return;

            const string sql = @"
                UPDATE rentals
                SET Status = 'Returned',
                    ActualReturn = @returned,
                    EndOdometer = @mileage,
                    EndFuelPct = @fuel
                WHERE RentalId = @id;";

            using (var conn = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@returned", returnedOn);
                cmd.Parameters.AddWithValue("@mileage", mileage);
                cmd.Parameters.AddWithValue("@fuel", fuelPercent);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            // NEW: also remember the date in the list the app is already holding
            RentalRecord record = all?.FirstOrDefault(x => x.RentalID == rentalId);
            if (record != null) record.ActualReturn = returnedOn;
        }
    }
}