using System;                        // basic tools, like dates
using System.Collections.Generic;    // lets us use List
using System.Drawing;                // colors
using System.Linq;                   // lets us filter a list
using System.Windows.Forms;          // buttons, boxes, tables
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class Rent : UserControl
    {
        private Customer selectedCustomer;                      // the customer you clicked
        private List<Customer> shown = new List<Customer>();    // customers now in the table

        public Rent()                        // runs when the screen opens
        {
            InitializeComponent();           // draws the screen
            StyleRentalScreen();
            Resize += (s, e) => LayoutRentalScreen();
            LayoutRentalScreen();
            ShowSelectedCar();               // shows the chosen car

            btnSearch.Click += (s, e) => ShowCustomers();       // Search button
            txtSearch.TextChanged += (s, e) => ShowCustomers(); // while typing
            btnReserve.Click += (s, e) => SaveRental("Reserved"); // Reserve button

            dgvCustomers.CellClick += (s, e) =>           // when you click the table
            {
                if (e.RowIndex >= 0)                      // not the title row
                    selectedCustomer = shown[e.RowIndex]; // remember that customer
            };

            ConfigureCustomerTable();
            try
            {
                Customer.All = new CustomerManager().GetAll();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not load customers from the database: " + ex.Message,
                    "Customer loading error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ShowCustomers();                 // fill the customer table
        }

        private void ConfigureCustomerTable()
        {
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.GridColor = Color.FromArgb(229, 234, 241);
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvCustomers.ColumnHeadersHeight = 38;
            dgvCustomers.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCustomers.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 70);
            dgvCustomers.DefaultCellStyle.Padding = new Padding(8, 3, 8, 3);
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 55, 109);
            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
            dgvCustomers.RowTemplate.Height = 34;
        }

        private void StyleRentalScreen()
        {
            BackColor = Color.FromArgb(240, 244, 249);

            foreach (GroupBox section in new[] { gbCarInfo, groupBox1, groupBox2 })
            {
                section.BackColor = Color.White;
                section.ForeColor = Color.FromArgb(25, 55, 109);
                section.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                section.Padding = new Padding(12);
            }
            gbCarInfo.Text = "Selected vehicle";
            groupBox1.Text = "Choose customer";
            groupBox2.Text = "Rental details";

            dgvBoxVehicle.BackgroundColor = Color.White;
            dgvBoxVehicle.BorderStyle = BorderStyle.None;
            dgvBoxVehicle.RowHeadersVisible = false;
            dgvBoxVehicle.ColumnHeadersVisible = false;
            dgvBoxVehicle.ScrollBars = ScrollBars.None;
            dgvBoxVehicle.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            picVehicle.BackColor = Color.FromArgb(245, 247, 250);
            picVehicle.BorderStyle = BorderStyle.FixedSingle;
            picVehicle.SizeMode = PictureBoxSizeMode.Zoom;

            label1.Text = "Search customers";
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(71, 85, 105);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.BackColor = Color.White;
            btnSearch.Text = "Search";

            foreach (TextBox textBox in new[] { txtMileage, txtDownpayment, txtRate, txtNotes })
            {
                textBox.Font = new Font("Segoe UI", 9F);
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = Color.White;
            }
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtRate.ReadOnly = true;
            txtMileage.ReadOnly = true;

            foreach (DateTimePicker picker in new[] { dtpPickup, dtpReturned })
                picker.Font = new Font("Segoe UI", 9F);

            foreach (Label fieldLabel in new[] { label2, label3, label6, label7, label8, label9 })
            {
                fieldLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                fieldLabel.ForeColor = Color.FromArgb(71, 85, 105);
            }

            StyleRentalButton(btnSearch, Color.FromArgb(25, 55, 109));
            StyleRentalButton(button1, Color.FromArgb(55, 117, 173));
            StyleRentalButton(btnReserve, Color.FromArgb(25, 55, 109));
            StyleRentalButton(btnrented, Color.FromArgb(25, 118, 80));
        }

        private void StyleRentalButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void LayoutRentalScreen()
        {
            int margin = 24;
            int gap = 18;
            int availableWidth = Math.Max(400, ClientSize.Width - margin * 2);
            int vehicleHeight = Math.Min(320, Math.Max(240, (ClientSize.Height - 3 * margin) * 38 / 100));
            int lowerTop = margin + vehicleHeight + gap;
            int lowerHeight = Math.Max(280, ClientSize.Height - lowerTop - margin);

            gbCarInfo.Location = new Point(margin, margin);
            gbCarInfo.Size = new Size(availableWidth, vehicleHeight);

            int photoWidth = Math.Min(360, Math.Max(230, availableWidth * 30 / 100));
            int innerTop = 28;
            picVehicle.Location = new Point(availableWidth - photoWidth - 18, innerTop);
            picVehicle.Size = new Size(photoWidth, Math.Max(140, vehicleHeight - innerTop - 20));
            dgvBoxVehicle.Location = new Point(18, innerTop);
            dgvBoxVehicle.Size = new Size(Math.Max(220, availableWidth - photoWidth - 54),
                Math.Max(140, vehicleHeight - innerTop - 20));

            int customerWidth = (availableWidth - gap) * 43 / 100;
            groupBox1.Location = new Point(margin, lowerTop);
            groupBox1.Size = new Size(customerWidth, lowerHeight);
            groupBox2.Location = new Point(margin + customerWidth + gap, lowerTop);
            groupBox2.Size = new Size(availableWidth - customerWidth - gap, lowerHeight);

            int customerInnerWidth = groupBox1.ClientSize.Width - 24;
            label1.Location = new Point(12, 31);
            label1.Size = new Size(126, 28);
            txtSearch.Location = new Point(142, 30);
            txtSearch.Size = new Size(Math.Max(100, customerInnerWidth - 276), 30);
            btnSearch.Location = new Point(customerInnerWidth - 122, 29);
            btnSearch.Size = new Size(112, 32);
            dgvCustomers.Location = new Point(12, 72);
            dgvCustomers.Size = new Size(customerInnerWidth, Math.Max(100, lowerHeight - 132));
            button1.Location = new Point(customerInnerWidth - 142, lowerHeight - 48);
            button1.Size = new Size(132, 34);

            int rentalWidth = groupBox2.ClientSize.Width - 32;
            int columnGap = 20;
            int columnWidth = (rentalWidth - columnGap) / 2;
            int secondColumnX = 16 + columnWidth + columnGap;
            LayoutRentalField(label2, dtpPickup, 16, 38, columnWidth);
            LayoutRentalField(label3, dtpReturned, secondColumnX, 38, columnWidth);
            LayoutRentalField(label7, txtMileage, 16, 96, columnWidth);
            LayoutRentalField(label6, txtDownpayment, secondColumnX, 96, columnWidth);
            LayoutRentalField(label9, txtRate, 16, 154, columnWidth);
            label8.Location = new Point(16, 210);
            label8.Size = new Size(100, 22);
            txtNotes.Location = new Point(16, 236);
            txtNotes.Size = new Size(rentalWidth - 16, Math.Max(48, lowerHeight - 330));

            // Rented on the far right, Reserve just to its left
            btnrented.Location = new Point(rentalWidth - 150, lowerHeight - 48);
            btnrented.Size = new Size(134, 36);
            btnReserve.Location = new Point(rentalWidth - 150 - 144, lowerHeight - 48);
            btnReserve.Size = new Size(134, 36);
        }

        private void LayoutRentalField(Label fieldLabel, Control field, int x, int y, int width)
        {
            fieldLabel.Location = new Point(x, y);
            fieldLabel.Size = new Size(width, 20);
            field.Location = new Point(x, y + 23);
            field.Size = new Size(width, 30);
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

            if (dgvCustomers.Columns.Contains("Name"))
                dgvCustomers.Columns["Name"].HeaderText = "Customer name";
            if (dgvCustomers.Columns.Contains("Phone"))
                dgvCustomers.Columns["Phone"].HeaderText = "Phone number";
            if (dgvCustomers.Columns.Contains("LicenseNumber"))
                dgvCustomers.Columns["LicenseNumber"].HeaderText = "Driver license";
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
            SaveRental("Rented");
        }

        // One method for both buttons. status is "Rented" or "Reserved".
        private void SaveRental(string status)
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
            if (status == "Reserved" && dtpPickup.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Reservation pick up date cannot be in the past.");
                return;
            }

            RentalRecord r = new RentalRecord();                   // take a blank slip
            r.RentalID = "R" + (RentalRecord.All.Count + 1);       // R1, R2, R3...
            r.Status = status;                                     // "Rented" or "Reserved"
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

            if (!VehicleData.SetStatus(v.CarID, status)) return;

            RentalRecord.All.Add(r);      // keep the slip
            v.CarStatus = status;         // the car is now Rented or Reserved

            MessageBox.Show(status == "Reserved" ? "Car reserved." : "Car rented.");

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
