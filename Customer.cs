using System;
using System.Collections.Generic;
using System.Drawing;

namespace rental
{
    public class Customer
    {
        public static List<Customer> All = new List<Customer>();

        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string EmergencyContact { get; set; }
        public DateTime BirthDate { get; set; }
        public bool AgeEligible { get; set; }
        public string LicenseNumber { get; set; }
        public string IssueDate { get; set; }
        public string ExpiryDate { get; set; }
        public string State { get; set; }
        public bool International { get; set; }
        public bool ValidLicense { get; set; }
        public string Classification { get; set; }
        public Image LicensePicture { get; set; }
    }
}