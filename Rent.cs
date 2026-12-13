using System;                        // basic tools, like dates
using System.Collections.Generic;    // lets us use List
using System.Drawing;                // colors
using System.Linq;                   // lets us filter a list
using System.Windows.Forms;          // buttons, boxes, tables

namespace rental
{
    public partial class Rent : UserControl
    {
        private Customer selectedCustomer;                      // the customer you clicked
        private List<Customer> shown = new List<Customer>();    // customers now in the table

        public Rent()                        // runs when the screen opens
        {
            InitializeComponent();           // draws the screen
            ShowSelectedCar();               // shows the chosen car

            btnSearch.Click += (s, e) => ShowCustomers();       // Search button
            txtSearch.TextChanged += (s, e) => ShowCustomers(); // while typing

            dgvCustomers.CellClick += (s, e) =>           // when you click the table
            {
                if (e.RowIndex >= 0)                      // not the title row
                    selectedCustomer = shown[e.RowIndex]; // remember that customer
            };

            ShowCustomers();                 // fill the customer table
        }

        private void ShowCustomers()
        {
            string word = txtSearch.Text.Trim().ToLower();   // what you typed

            shown = Customer.All             // from all customers, keep the matches
                .Where(c => $"{c.Name} {c.Phone} {c.LicenseNumber}".ToLower().Contains(word))
                .ToList();

            selectedCustomer = null;         // the table changed, so choose again

            dgvCustomers.DataSource = shown  // show only 3 details
                .Select(c => new { c.Name, c.Phone, c.LicenseNumber })
                .ToList();
        }

        private void ShowSelectedCar()
        {
            Vehicle v = VehicleStatus.SelectedCar;   // the car from Vehicle Status
            if (v == null) return;                   // no car, so stop

            Label details = new Label();             // make a text area
            details.Dock = DockStyle.Fill;           // fill the white box
            details.Padding = new Padding(10);       // space around the text
            details.BackColor = Color.White;         // white background
            details.Text =                           // the words to show
                $"Car ID: {v.CarID}\n" +
                $"Car: {v.CarName} {v.CarModel}\n" +
                $"Plate Number: {v.CarNumber}\n" +
                $"Category: {v.Category}\n" +
                $"Rent Price: {v.RentPrice}\n" +
                $"Mileage: {v.Mileage}\n" +
                $"Status: {v.CarStatus}";

            dgvBoxVehicle.Controls.Clear();          // empty the box
            dgvBoxVehicle.Controls.Add(details);     // put the text in

            picVehicle.SizeMode = PictureBoxSizeMode.Zoom;  // fit the picture
            picVehicle.Image = v.Picture;                   // show the picture

            txtRate.Text = $"{v.RentPrice}";         // fill Rate for you
            txtMileage.Text = $"{v.Mileage}";        // fill Mileage for you
        }

        private void btnrented_Click(object sender, EventArgs e)   // Rented button
        {
            Vehicle v = VehicleStatus.SelectedCar;                 // the chosen car

            if (v == null || v.CarStatus != "Available")           // no car, or taken
            {
                MessageBox.Show("Choose an Available car first.");
                return;                                            // stop here
            }
            if (selectedCustomer == null)                          // no customer clicked
            {
                MessageBox.Show("Click a customer in the table.");
                return;
            }
            if (txtDownpayment.Text.Trim() == "")                  // nothing typed
            {
                MessageBox.Show("Type the down payment.");
                return;
            }
            if (dtpReturned.Value.Date < dtpPickup.Value.Date)     // return is too early
            {
                MessageBox.Show("Return date cannot be before pick up date.");
                return;
            }

            RentalRecord r = new RentalRecord();                   // take a blank slip
            r.RentalID = "R" + (RentalRecord.All.Count + 1);       // R1, R2, R3...
            r.Status = "Rented";
            r.Transmission = $"{v.Transmission}";
            r.VehicleID = $"{v.CarID}";
            r.Customer = selectedCustomer.Name;
            r.Vehicle = $"{v.CarName} {v.CarModel}";
            r.PickUpDate = dtpPickup.Value.ToShortDateString();    // date as words
            r.ReturnDate = dtpReturned.Value.ToShortDateString();
            r.DownPayment = txtDownpayment.Text;
            r.Rate = txtRate.Text;
            r.MileageBefore = txtMileage.Text;
            r.Notes = txtNotes.Text;

            RentalRecord.All.Add(r);      // keep the slip
            v.CarStatus = "Rented";       // the car is now taken

            if (this.Parent is Panel mainPanel)        // the area holding this screen
            {
                ReservedCarsUc reservedCars = new ReservedCarsUc(); // make Rented Cars
                reservedCars.Dock = DockStyle.Fill;    // fill the area
                mainPanel.Controls.Clear();            // remove the Rent screen
                mainPanel.Controls.Add(reservedCars);  // show Rented Cars
            }
        }

        private void button1_Click(object sender, EventArgs e)   // Add button
        {
            using (var addCustomer = new frmAddCustomer())
            {
                addCustomer.ShowDialog();   // open Add Customer and wait
            }
            ShowCustomers();                // show the new customer
        }
    }
}