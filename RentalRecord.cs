using System;
using System.Collections.Generic;   
using System.Linq;
using MySql.Data.MySqlClient;

namespace rental                    
{
    public class RentalRecord       
    {
        private const string ConnStr = "Server=localhost;Database=vehiclerentaldb;Uid=root;Pwd=;";

        
        private static List<RentalRecord> all;
        private static bool vehicleInfoMissing;   
        public static List<RentalRecord> All
        {
            get
            {
                if (all == null)
                {
                    all = new List<RentalRecord>();
                    try { LoadFromDatabase(); }
                    catch (Exception ex)         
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

        
        public string RentalID { get; set; }      
        public string Status { get; set; }         
        public string Transmission { get; set; }   
        public string VehicleID { get; set; }      
        public string Customer { get; set; }       
        public string Vehicle { get; set; }        
        public string PickUpDate { get; set; }     
        public string ReturnDate { get; set; }     
        public string DownPayment { get; set; }    
        public string Rate { get; set; }           
        public string MileageBefore { get; set; }  
        public string Notes { get; set; }          
        public DateTime? ActualReturn { get; set; } 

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
                        if (status == "Active") status = "Rented";          
                        else if (status == "Completed") status = "Returned";

                        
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
                            ActualReturn = reader["ActualReturn"] == DBNull.Value                 
                                ? (DateTime?)null : Convert.ToDateTime(reader["ActualReturn"])    
                        });
                    }
                }
            }

            all = loaded;
        }

        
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

            
            RentalRecord record = all?.FirstOrDefault(x => x.RentalID == rentalId);
            if (record != null) record.ActualReturn = returnedOn;
        }
    }
}