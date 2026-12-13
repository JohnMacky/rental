using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rental
{
    public class Vehicle
    {
        public int CarID { get; set; }
        public string CarName { get; set; }
        public string CarModel { get; set; }
        public string CarNumber { get; set; }
        public decimal RentPrice { get; set; }
        public string CarStatus { get; set; }
        public string CarColor { get; set; }
        public string VIN { get; set; }
        public string Category { get; set; }
        public string FuelType { get; set; }
        public string Transmission { get; set; }
        public int SeatingCapacity { get; set; }
        public decimal Mileage { get; set; }
        public decimal Rate { get; set; }
        public decimal CargoCapacity { get; set; }

        public bool AirConditioning{ get; set; }
        public bool GPS { get; set; }
        public bool Bluetooth { get; set; }
        public bool ChildSeat { get; set; }
        public bool Insurance { get; set; }
        public bool FuelEfficiency { get; set; }
        public System.Drawing.Image Picture { get; set; }
    }
}
