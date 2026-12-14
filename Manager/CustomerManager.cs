using System;
using System.Collections.Generic;
using System.Data;

namespace rental
{
    public class CustomerManager : BaseManager
    {
        public List<Customer> GetAll()
        {
            DataTable rows = GetTable("SELECT * FROM customers");
            var customers = new List<Customer>();

            foreach (DataRow row in rows.Rows)
            {
                customers.Add(new Customer
                {
                    Name = ReadName(row),
                    Email = ReadString(row, "Email", "EmailAddress"),
                    Address = ReadString(row, "Address"),
                    Phone = ReadString(row, "Phone", "PhoneNumber", "ContactNumber"),
                    EmergencyContact = ReadString(row, "EmergencyContact", "EmergencyPhone"),
                    BirthDate = ReadDate(row, "BirthDate", "DateOfBirth"),
                    AgeEligible = ReadBool(row, "AgeEligible", "IsAgeEligible"),
                    LicenseNumber = ReadString(row, "LicenseNumber", "LicenseNo", "DriverLicense", "DriversLicense", "DriverLicenseNumber"),
                    IssueDate = ReadDateString(row, "IssueDate", "LicenseIssueDate"),
                    ExpiryDate = ReadDateString(row, "ExpiryDate", "LicenseExpiryDate"),
                    State = ReadString(row, "State", "LicenseState"),
                    International = ReadBool(row, "International", "IsInternational"),
                    ValidLicense = ReadBool(row, "ValidLicense", "IsLicenseValid"),
                    Classification = ReadString(row, "Classification", "CustomerType", "CustomerClass")
                });
            }

            return customers;
        }

        private static string ReadName(DataRow row)
        {
            string name = ReadString(row, "Name", "CustomerName", "FullName");
            if (!string.IsNullOrWhiteSpace(name)) return name;

            string firstName = ReadString(row, "FirstName", "GivenName");
            string lastName = ReadString(row, "LastName", "Surname", "FamilyName");
            return (firstName + " " + lastName).Trim();
        }

        private static string ReadString(DataRow row, params string[] names)
        {
            object value = ReadValue(row, names);
            return value == null || value == DBNull.Value ? "" : Convert.ToString(value);
        }

        private static DateTime ReadDate(DataRow row, params string[] names)
        {
            object value = ReadValue(row, names);
            DateTime date;
            return value == null || value == DBNull.Value || !DateTime.TryParse(Convert.ToString(value), out date)
                ? DateTime.Today
                : date;
        }

        private static string ReadDateString(DataRow row, params string[] names)
        {
            object value = ReadValue(row, names);
            if (value == null || value == DBNull.Value) return "";
            DateTime date;
            return DateTime.TryParse(Convert.ToString(value), out date)
                ? date.ToShortDateString()
                : Convert.ToString(value);
        }

        private static bool ReadBool(DataRow row, params string[] names)
        {
            object value = ReadValue(row, names);
            if (value == null || value == DBNull.Value) return false;
            bool result;
            if (bool.TryParse(Convert.ToString(value), out result)) return result;
            decimal numeric;
            return decimal.TryParse(Convert.ToString(value), out numeric) && numeric != 0;
        }

        private static object ReadValue(DataRow row, params string[] names)
        {
            foreach (string name in names)
            {
                foreach (DataColumn column in row.Table.Columns)
                {
                    if (string.Equals(column.ColumnName, name, StringComparison.OrdinalIgnoreCase))
                        return row[column];
                }
            }
            return null;
        }
    }
}
