using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace rental
{
    public partial class Car : UserControl
    {
        public static List<Vehicle> vehicleList = new List<Vehicle>();
        private Vehicle selectedVehicle;
        private static int nextCarID = 1;

        public Car()
        {
            InitializeComponent();

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new object[] { "Sedan", "SUV", "Hatchback", "Van", "Pickup", "MPV" });

            cmbFuelType.Items.Clear();
            cmbFuelType.Items.AddRange(new object[] { "Gasoline", "Diesel", "Electric", "Hybrid" });

            cmbTransmission.Items.Clear();
            cmbTransmission.Items.AddRange(new object[] { "Manual", "Automatic", "CVT" });
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;

            // "-=" then "+=" stops a button from running twice
            btnAdd.Click -= btnAdd_Click; btnAdd.Click += btnAdd_Click;
            btnSave.Click -= btnSave_Click; btnSave.Click += btnSave_Click;
            btnDelete.Click -= btnDelete_Click; btnDelete.Click += btnDelete_Click;
            btnClear.Click -= btnClear_Click; btnClear.Click += btnClear_Click;
            btnInsert.Click -= btnInsert_Click; btnInsert.Click += btnInsert_Click;
            btnRemove.Click -= btnRemove_Click; btnRemove.Click += btnRemove_Click;
            dataGridView1.CellClick -= dataGridView1_CellClick;
            dataGridView1.CellClick += dataGridView1_CellClick;

            btnSave.Enabled = false;
            RefreshTable();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Vehicle v = new Vehicle { CarID = nextCarID };
            if (!ReadFields(v)) return;

            if (string.IsNullOrWhiteSpace(v.CarStatus))
                v.CarStatus = "Available";

            vehicleList.Add(v);
            nextCarID++;

            RefreshTable();
            ClearFields();
            MessageBox.Show("Vehicle added.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedVehicle == null)
            {
                // New car
                Vehicle v = new Vehicle { CarID = nextCarID };
                if (!ReadFields(v)) return;

                vehicleList.Add(v);
                nextCarID++;
            }
            else
            {
                // Existing car
                if (!ReadFields(selectedVehicle)) return;
            }

            RefreshTable();
            ClearFields();
            MessageBox.Show("Vehicle saved.");
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedVehicle == null)
            {
                MessageBox.Show("Select a car in the table first.");
                return;
            }

            if (MessageBox.Show("Delete this car?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            vehicleList.Remove(selectedVehicle);
            RefreshTable();
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    picVehicle.SizeMode = PictureBoxSizeMode.Zoom;
                    picVehicle.Image = Image.FromFile(dialog.FileName);
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            picVehicle.Image = null;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Vehicle v = (Vehicle)dataGridView1.Rows[e.RowIndex].DataBoundItem;
            ClearFields();
            selectedVehicle = v;

            txtCarID.Text = v.CarID.ToString();
            txtCarName.Text = v.CarName;
            txtModel.Text = v.CarModel;
            txtNumber.Text = v.CarNumber;
            txtPrice.Text = v.RentPrice.ToString();
            txtStatus.Text = v.CarStatus;
            txtColor.Text = v.CarColor;
            txtVin.Text = v.VIN;
            cmbCategory.Text = v.Category;
            cmbFuelType.Text = v.FuelType;
            cmbTransmission.Text = v.Transmission;
            txtCapacity.Text = v.SeatingCapacity.ToString();
            txtMileage.Text = v.Mileage.ToString();
            txtCargoCapacity.Text = v.CargoCapacity.ToString();
            btnSave.Enabled = true;
            chkAirCondition.Checked = v.AirConditioning;
            chkGps.Checked = v.GPS;
            chkBluetooth.Checked = v.Bluetooth;
            chkChildSeat.Checked = v.ChildSeat;
            chkInsurance.Checked = v.Insurance;
            chkFuelEffiency.Checked = v.FuelEfficiency;
            picVehicle.Image = v.Picture;
        }

        private bool ReadFields(Vehicle v)
        {
            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !int.TryParse(txtCapacity.Text, out int seats) ||
                !decimal.TryParse(txtMileage.Text, out decimal mileage) ||
                !decimal.TryParse(txtCargoCapacity.Text, out decimal cargo))
            {
                MessageBox.Show("Price, seating, mileage and cargo must be numbers.");
                return false;
            }

            v.CarName = txtCarName.Text;
            v.CarModel = txtModel.Text;
            v.CarNumber = txtNumber.Text;
            v.RentPrice = price;
            v.CarStatus = txtStatus.Text;
            v.CarColor = txtColor.Text;
            v.VIN = txtVin.Text;
            v.Category = cmbCategory.Text;
            v.FuelType = cmbFuelType.Text;
            v.Transmission = cmbTransmission.Text;
            v.SeatingCapacity = seats;
            v.Mileage = mileage;
            v.CargoCapacity = cargo;
            v.AirConditioning = chkAirCondition.Checked;
            v.GPS = chkGps.Checked;
            v.Bluetooth = chkBluetooth.Checked;
            v.ChildSeat = chkChildSeat.Checked;
            v.Insurance = chkInsurance.Checked;
            v.FuelEfficiency = chkFuelEffiency.Checked;
            v.Picture = picVehicle.Image;
            return true;
     
        }

      
         private void RefreshTable()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new List<Vehicle>(vehicleList);

            if (dataGridView1.Columns.Contains("Picture"))
                dataGridView1.Columns["Picture"].Visible = false;
        }
        

        private void ClearFields()
        {
            foreach (TextBox box in new[] { txtCarID, txtCarName, txtModel, txtNumber,
                txtPrice, txtStatus, txtColor, txtVin, txtCapacity, txtMileage,
                txtCargoCapacity })
            {
                box.Clear();
            }

            cmbCategory.SelectedIndex = -1;
            cmbFuelType.SelectedIndex = -1;
            cmbTransmission.SelectedIndex = -1;

            chkAirCondition.Checked = false;
            chkGps.Checked = false;
            chkBluetooth.Checked = false;
            chkChildSeat.Checked = false;
            chkInsurance.Checked = false;
            chkFuelEffiency.Checked = false;

            picVehicle.Image = null;
            selectedVehicle = null;
            btnSave.Enabled = false;
        }

        // Empty handlers the designer may still use
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void picVehicle_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void checkBox5_CheckedChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
    }
}