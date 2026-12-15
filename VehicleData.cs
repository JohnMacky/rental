using System;                        // basic C# tools
using System.Collections.Generic;    // lets us use List
using System.Windows.Forms;          // lets us use MessageBox
using MySql.Data.MySqlClient;        // lets us talk to MySQL

namespace rental
{
    public static class VehicleData
    {
        private const string ConnectionString =
            "server=localhost;database=vehiclerentaldb;uid=root;pwd=;";

        public static List<Vehicle> Load()
        {
            var list = new List<Vehicle>();

            const string sql =
                "SELECT v.*, c.Name AS CategoryName FROM vehicles v " +
                "LEFT JOIN vehiclecategories c ON c.CategoryId = v.CategoryId " +
                "ORDER BY v.VehicleId";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string status = r["Status"].ToString();

                            if (status == "UnderMaintenance") status = "Maintenance";

                            list.Add(new Vehicle
                            {
                                CarID = Convert.ToInt32(r["VehicleId"]),
                                CarName = r["Make"].ToString(),
                                CarModel = r["Model"].ToString(),
                                CarNumber = r["PlateNumber"].ToString(),
                                RentPrice = Convert.ToDecimal(r["DailyRate"]),
                                CarStatus = status,
                                CarColor = r["Color"].ToString(),
                                VIN = r["VIN"].ToString(),
                                Category = r["CategoryName"] == DBNull.Value ? "" : r["CategoryName"].ToString(),
                                FuelType = r["FuelType"].ToString(),
                                Transmission = r["Transmission"].ToString(),
                                SeatingCapacity = Convert.ToInt32(r["Seats"]),
                                Mileage = Convert.ToDecimal(r["Odometer"]),

                                CargoCapacity = r["CargoCapacityKg"] == DBNull.Value
                                    ? 0 : Convert.ToDecimal(r["CargoCapacityKg"]),
                                Insurance = Convert.ToBoolean(r["InsuranceIncluded"]),

                                // NEW: read the picture from the database
                                Picture = r["Picture"] == DBNull.Value
                                    ? null
                                    : ImageHelper.FromBytes((byte[])r["Picture"])
                            });
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not load cars: " + ex.Message);
            }

            return list;
        }

        public static bool Add(Vehicle v)
        {
            const string sql =
                "INSERT INTO vehicles (Code, Make, Model, Year, Color, PlateNumber, VIN, " +
                "CategoryId, Transmission, FuelType, Seats, Odometer, Status, " +
                "CargoCapacityKg, InsuranceIncluded, DailyRate, Picture) " +
                "VALUES (@code, @make, @model, YEAR(CURDATE()), @color, @plate, @vin, " +
                "@category, @transmission, @fuel, @seats, @odometer, @status, " +
                "@cargo, @insurance, @rate, @picture)";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    FillValues(cmd, v, GetCategoryId(conn, v.Category));

                    cmd.Parameters.AddWithValue("@code",
                        "CAR-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper());

                    cmd.ExecuteNonQuery();

                    v.CarID = (int)cmd.LastInsertedId;
                    return true;
                }
            }
            catch (MySqlException ex)
            {
                ShowError(ex);
                return false;
            }
        }

        public static bool Update(Vehicle v)
        {
            const string sql =
                "UPDATE vehicles SET Make=@make, Model=@model, Color=@color, " +
                "PlateNumber=@plate, VIN=@vin, CategoryId=@category, " +
                "Transmission=@transmission, FuelType=@fuel, Seats=@seats, " +
                "Odometer=@odometer, Status=@status, CargoCapacityKg=@cargo, " +
                "InsuranceIncluded=@insurance, DailyRate=@rate, Picture=@picture " +
                "WHERE VehicleId=@id";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    FillValues(cmd, v, GetCategoryId(conn, v.Category));
                    cmd.Parameters.AddWithValue("@id", v.CarID);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (MySqlException ex)
            {
                ShowError(ex);
                return false;
            }
        }

        public static bool Delete(int id)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand(
                    "DELETE FROM vehicles WHERE VehicleId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (MySqlException ex)
            {
                ShowError(ex);
                return false;
            }
        }

        public static bool SetStatus(int id, string status)
        {
            if (status == "Maintenance") status = "UnderMaintenance";
            return ExecuteVehicleUpdate("UPDATE vehicles SET Status=@status WHERE VehicleId=@id",
                id, "@status", status);
        }

        public static bool SetStatusAndMileage(int id, string status, decimal mileage)
        {
            if (status == "Maintenance") status = "UnderMaintenance";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand(
                    "UPDATE vehicles SET Status=@status, Odometer=@mileage WHERE VehicleId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@mileage", (int)mileage);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (MySqlException ex)
            {
                ShowError(ex);
                return false;
            }
        }

        private static bool ExecuteVehicleUpdate(string sql, int id, string parameter, string value)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(parameter, value);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (MySqlException ex)
            {
                ShowError(ex);
                return false;
            }
        }

        // Puts the car's values into the @ blanks of the query
        private static void FillValues(MySqlCommand cmd, Vehicle v, int categoryId)
        {
            string status = v.CarStatus == "Maintenance" ? "UnderMaintenance" : v.CarStatus;

            cmd.Parameters.AddWithValue("@make", v.CarName);
            cmd.Parameters.AddWithValue("@model", v.CarModel);
            cmd.Parameters.AddWithValue("@color", v.CarColor);
            cmd.Parameters.AddWithValue("@plate", v.CarNumber);
            cmd.Parameters.AddWithValue("@vin", v.VIN);
            cmd.Parameters.AddWithValue("@category", categoryId);
            cmd.Parameters.AddWithValue("@transmission", v.Transmission);
            cmd.Parameters.AddWithValue("@fuel", v.FuelType);
            cmd.Parameters.AddWithValue("@seats", v.SeatingCapacity);
            cmd.Parameters.AddWithValue("@odometer", (int)v.Mileage);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@cargo", v.CargoCapacity);
            cmd.Parameters.AddWithValue("@insurance", v.Insurance);
            cmd.Parameters.AddWithValue("@rate", v.RentPrice);

            // NEW: picture saved as binary (NULL if no picture)
            byte[] pic = ImageHelper.ToBytes(v.Picture);
            cmd.Parameters.Add("@picture", MySqlDbType.LongBlob).Value =
                (object)pic ?? DBNull.Value;
        }

        // Turns a category name (like SUV) into its number.
        // If the name is not there yet, it adds it.
        private static int GetCategoryId(MySqlConnection conn, string name)
        {
            const string sql =
                "INSERT INTO vehiclecategories (Name) VALUES (@name) " +
                "ON DUPLICATE KEY UPDATE CategoryId = LAST_INSERT_ID(CategoryId)";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        // Shows an easy message when something goes wrong
        private static void ShowError(MySqlException ex)
        {
            if (ex.Number == 1062)        // duplicate value
                MessageBox.Show("That plate number or VIN is already used.");
            else if (ex.Number == 1451)   // car is used by another table
                MessageBox.Show("This car has records, so it cannot be deleted.");
            else
                MessageBox.Show("Database error: " + ex.Message);
        }
    }
}