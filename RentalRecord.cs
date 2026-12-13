using System.Collections.Generic;   // lets us use List

namespace rental                    // same "family name" as your project
{
    public class RentalRecord       // a blank rental slip
    {
        // one list that keeps all the slips while the program is open
        public static List<RentalRecord> All = new List<RentalRecord>();

        // each line below is one blank space on the slip
        public string RentalID { get; set; }       // R1, R2, R3
        public string Status { get; set; }         // Rented
        public string Transmission { get; set; }   // Manual or Automatic
        public string VehicleID { get; set; }      // the car's ID
        public string Customer { get; set; }       // who rented it
        public string Vehicle { get; set; }        // the car's name
        public string PickUpDate { get; set; }     // when they get it
        public string ReturnDate { get; set; }     // when they bring it back
        public string DownPayment { get; set; }    // money paid first
        public string Rate { get; set; }           // rent price
        public string MileageBefore { get; set; }  // mileage before renting
        public string Notes { get; set; }          // extra remarks
    }
}