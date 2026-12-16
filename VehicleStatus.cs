using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace rental
{
    public partial class VehicleStatus : UserControl
    {
        public static Vehicle SelectedCar;

        public VehicleStatus()
        {
            InitializeComponent();

            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            picVehicle.SizeMode = PictureBoxSizeMode.Zoom;
            label1.Text = "Search vehicles";
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(55, 65, 81);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Height = 30;
            btnSearch.Text = "Search";
            btnSearch.BackColor = Color.FromArgb(25, 55, 109);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.Height = 32;
            btnSearch.Cursor = Cursors.Hand;

            btnRent.Click -= btnRent_Click;
            btnRent.Click += btnRent_Click;
            btnSearch.Click += (s, e) => ShowCars();
            txtSearch.TextChanged += (s, e) => ShowCars();
            dataGridView1.CellClick += dataGridView1_CellClick;
            this.Load += (s, e) =>
            {
                SelectedCar = null;
                Car.vehicleList = VehicleData.Load();
                ShowCars();
            };
            gbCarInfo.Anchor = AnchorStyles.Top;
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            btnSearch.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            StyleRentalDetails();
            Resize += (s, e) => LayoutVehicleStatus();
            LayoutVehicleStatus();
        }

        private void StyleRentalDetails()
        {
            BackColor = Color.FromArgb(240, 244, 249);
            gbCarInfo.Text = "Selected Vehicle";
            gbCarInfo.BackColor = Color.White;
            gbCarInfo.ForeColor = Color.FromArgb(25, 55, 109);
            gbCarInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            label15.Text = "Vehicle ID";
            label3.Text = "Vehicle name";
            label4.Text = "Model";
            label5.Text = "Registration";
            label6.Text = "Rental price";
            label2.Text = "Status";
            label8.Text = "Color";
            label9.Text = "VIN";
            label10.Text = "Category";
            label11.Text = "Fuel type";
            label12.Text = "Transmission";
            label13.Text = "Seats";
            label14.Text = "Mileage";

            foreach (TextBox textBox in new[] { txtCarID, txtCarName, txtModel, txtNumber,
                txtPrice, txtStatus, txtColor, txtVin, txtCapacity, txtMileage, txtCargoCapacity })
            {
                textBox.Font = new Font("Segoe UI", 9F);
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = Color.FromArgb(248, 250, 252);
                textBox.ReadOnly = true;
            }

            foreach (ComboBox comboBox in new[] { cmbCategory, cmbFuelType, cmbTransmission })
            {
                comboBox.Font = new Font("Segoe UI", 9F);
                comboBox.BackColor = Color.FromArgb(248, 250, 252);
                comboBox.Enabled = false;
            }

            foreach (CheckBox checkBox in new[] { chkAirCondition, chkGps, chkBluetooth,
                chkChildSeat, chkInsurance, chkFuelEffiency })
            {
                checkBox.Font = new Font("Segoe UI", 9F);
                checkBox.ForeColor = Color.FromArgb(55, 65, 81);
                checkBox.Enabled = false;
            }

            groupBox1.Text = "Features and specifications";
            groupBox1.BackColor = Color.FromArgb(247, 249, 252);
            groupBox1.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            picVehicle.BackColor = Color.FromArgb(245, 247, 250);
            picVehicle.BorderStyle = BorderStyle.FixedSingle;
            picVehicle.SizeMode = PictureBoxSizeMode.Zoom;
            btnRent.BackColor = Color.FromArgb(25, 118, 80);
            btnRent.FlatStyle = FlatStyle.Flat;
            btnRent.FlatAppearance.BorderSize = 0;
            btnRent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRent.Cursor = Cursors.Hand;
        }

        private void LayoutVehicleStatus()
        {
            int cardWidth = Math.Min(1233, Math.Max(300, Width - 32));
            int cardLeft = Math.Max(16, (Width - cardWidth) / 2);
            gbCarInfo.Location = new Point(cardLeft, 8);
            gbCarInfo.Size = new Size(cardWidth, 430);
            int rightEdge = cardWidth - 24;

            Label[] leftLabels = { label15, label3, label4, label5, label6, label2, label8, label9, label10 };
            Control[] leftFields = { txtCarID, txtCarName, txtModel, txtNumber, txtPrice,
                txtStatus, txtColor, txtVin, cmbCategory };
            for (int i = 0; i < leftLabels.Length; i++)
            {
                int y = 31 + i * 41;
                leftLabels[i].Location = new Point(24, y + 5);
                leftFields[i].Location = new Point(142, y);
                leftFields[i].Width = 190;
            }

            Label[] detailLabels = { label11, label12, label13, label14 };
            Control[] detailFields = { cmbFuelType, cmbTransmission, txtCapacity, txtMileage };
            for (int i = 0; i < detailLabels.Length; i++)
            {
                int y = 31 + i * 43;
                detailLabels[i].Location = new Point(354, y + 5);
                detailFields[i].Location = new Point(472, y);
                detailFields[i].Width = 185;
            }

            groupBox1.Location = new Point(350, 215);
            groupBox1.Size = new Size(430, 190);
            picVehicle.Location = new Point(rightEdge - 340, 24);
            picVehicle.Size = new Size(316, 274);
            btnRent.Location = new Point(rightEdge - 250, 322);
            btnRent.Size = new Size(226, 52);
            int searchGroupWidth = 500;
            int searchLeft = Math.Max(16, (Width - searchGroupWidth) / 2);
            label1.Location = new Point(searchLeft, 444);
            label1.Size = new Size(92, 24);
            txtSearch.Location = new Point(searchLeft + 100, 440);
            txtSearch.Size = new Size(280, 30);
            btnSearch.Location = new Point(searchLeft + 392, 439);
            btnSearch.Size = new Size(108, 32);
            dataGridView1.Location = new Point(0, 475);
            dataGridView1.Size = new Size(Math.Max(300, Width),
                Math.Max(120, Height - 495));
        }

        private void ShowCars()
        {
            string word = txtSearch.Text.Trim().ToLower();

            dataGridView1.DataSource = Car.vehicleList
                .Where(v => $"{v.CarID} {v.CarName} {v.CarModel} {v.CarNumber} {v.Category} {v.CarStatus} {v.CarColor} {v.VIN}"
                    .ToLower().Contains(word))
                .Select(v => new
                {
                    v.CarID,
                    v.CarName,
                    v.CarModel,
                    v.CarNumber,
                    v.Category,
                    v.RentPrice,
                    v.CarStatus
                })
                .ToList();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = (int)dataGridView1.Rows[e.RowIndex].Cells["CarID"].Value;
            Vehicle v = Car.vehicleList.FirstOrDefault(c => c.CarID == id);
            if (v == null) return;

            SelectedCar = v;
            txtCarID.Text = v.CarID.ToString();
            txtCarName.Text = v.CarName;
            txtModel.Text = v.CarModel;
            txtNumber.Text = v.CarNumber;
            txtPrice.Text = v.RentPrice.ToString();
            txtStatus.Text = v.CarStatus;
            txtColor.Text = v.CarColor;
            txtVin.Text = v.VIN;
            txtCapacity.Text = v.SeatingCapacity.ToString();
            txtMileage.Text = v.Mileage.ToString();
            txtCargoCapacity.Text = v.CargoCapacity.ToString();

            SetCombo(cmbCategory, v.Category);
            SetCombo(cmbFuelType, v.FuelType);
            SetCombo(cmbTransmission, v.Transmission);

            chkAirCondition.Checked = v.AirConditioning;
            chkGps.Checked = v.GPS;
            chkBluetooth.Checked = v.Bluetooth;
            chkChildSeat.Checked = v.ChildSeat;
            chkInsurance.Checked = v.Insurance;
            chkFuelEffiency.Checked = v.FuelEfficiency;

            picVehicle.Image = v.Picture;
        }

        private void SetCombo(ComboBox box, string value)
        {
            box.Items.Clear();
            box.Items.Add(value ?? "");
            box.SelectedIndex = 0;
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (SelectedCar == null)
            {
                MessageBox.Show("Click a car in the table first.");
                return;
            }

            if (SelectedCar.CarStatus?.Trim().ToLower() != "available")
            {
                MessageBox.Show("This car is not available.");
                return;
            }

            Control host = this.Parent;      // 1
            if (host == null) return;        // 2

            host.Controls.Clear();           // 3

            Rent rent = new Rent();          // 4
            rent.Dock = DockStyle.Fill;      // 5
            host.Controls.Add(rent);         // 6
            rent.BringToFront();             // 7
        }

        private void VehicleStatus_Load(object sender, EventArgs e)
        {

        }
    }
}