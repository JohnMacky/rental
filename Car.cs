using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace rental
{
    public partial class Car : UserControl
    {
        public static List<Vehicle> vehicleList = new List<Vehicle>();
        private Vehicle selectedVehicle;
        private static int nextCarID = 1;

        // ---------- SEARCH CONTROLS (NEW) ----------
        private readonly Label lblSearch = new Label();
        private readonly TextBox txtSearch = new TextBox();

        public Car()
        {
            InitializeComponent();

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Available", "Reserved", "Rented", "Maintenance" });
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new object[] { "Sedan", "SUV", "Hatchback", "Van", "Pickup", "MPV" });

            cmbFuelType.Items.Clear();
            cmbFuelType.Items.AddRange(new object[] { "Gasoline", "Diesel", "Electric", "Hybrid" });

            cmbTransmission.Items.Clear();
            cmbTransmission.Items.AddRange(new object[] { "Manual", "Automatic" });

            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;

            btnAdd.Click -= btnAdd_Click; btnAdd.Click += btnAdd_Click;
            btnSave.Click -= btnSave_Click; btnSave.Click += btnSave_Click;
            btnDelete.Click -= btnDelete_Click; btnDelete.Click += btnDelete_Click;
            btnClear.Click -= btnClear_Click; btnClear.Click += btnClear_Click;
            btnInsert.Click -= btnInsert_Click; btnInsert.Click += btnInsert_Click;
            btnRemove.Click -= btnRemove_Click; btnRemove.Click += btnRemove_Click;
            dataGridView1.CellClick -= dataGridView1_CellClick;
            dataGridView1.CellClick += dataGridView1_CellClick;

            btnSave.Enabled = false;
            panel1.Anchor = AnchorStyles.Top;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            StyleVehicleEntry();
            SetupSearch();
            Resize += (s, e) => LayoutVehiclePage();
            LayoutVehiclePage();
            ReloadVehicles();
        }

        private void ReloadVehicles()
        {
            List<Vehicle> loadedVehicles = VehicleData.Load();
            vehicleList = loadedVehicles;
            nextCarID = vehicleList.Count == 0 ? 1 : vehicleList.Max(v => v.CarID) + 1;
            RefreshTable();
        }

        private void StyleVehicleEntry()
        {
            BackColor = Color.FromArgb(240, 244, 249);
            label1.Text = "Vehicle Information";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.ForeColor = Color.White;
            label1.BackColor = Color.FromArgb(25, 55, 109);
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            label3.Text = "Vehicle name";
            label4.Text = "Model";
            label5.Text = "Registration";
            label6.Text = "Daily rental price";
            label7.Text = "Status";
            label8.Text = "Color";
            label9.Text = "VIN";
            label10.Text = "Category";
            label11.Text = "Fuel type";
            label12.Text = "Transmission";
            label13.Text = "Seating capacity";
            label14.Text = "Mileage";
            label16.Text = "Cargo capacity";
            groupBox1.Text = "Features and specifications";

            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            groupBox1.BackColor = Color.FromArgb(247, 249, 252);
            groupBox1.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            foreach (TextBox textBox in new[] { txtCarName, txtModel, txtNumber,
                txtPrice, txtColor, txtVin, txtCapacity, txtMileage, txtCargoCapacity })
            {
                textBox.Font = new Font("Segoe UI", 9F);
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = Color.FromArgb(248, 250, 252);
            }

            foreach (ComboBox comboBox in new[] { cmbStatus, cmbCategory, cmbFuelType, cmbTransmission })
            {
                comboBox.Font = new Font("Segoe UI", 9F);
                comboBox.FlatStyle = FlatStyle.Standard;
                comboBox.BackColor = Color.White;
            }

            foreach (CheckBox checkBox in new[] { chkAirCondition, chkGps, chkBluetooth,
                chkChildSeat, chkInsurance, chkFuelEffiency })
            {
                checkBox.Font = new Font("Segoe UI", 9F);
                checkBox.ForeColor = Color.FromArgb(55, 65, 81);
            }

            foreach (Control control in panel1.Controls)
                if (control is Label && control != label15)
                    control.ForeColor = Color.FromArgb(55, 65, 81);

            picVehicle.BackColor = Color.FromArgb(245, 247, 250);
            picVehicle.BorderStyle = BorderStyle.FixedSingle;
            picVehicle.SizeMode = PictureBoxSizeMode.Zoom;

            StyleVehicleButton(btnAdd, Color.FromArgb(25, 118, 80));
            StyleVehicleButton(btnSave, Color.FromArgb(25, 55, 109));
            StyleVehicleButton(btnDelete, Color.FromArgb(183, 54, 54));
            StyleVehicleButton(btnClear, Color.FromArgb(96, 110, 128));
            StyleVehicleButton(btnInsert, Color.FromArgb(37, 99, 170));
            StyleVehicleButton(btnRemove, Color.FromArgb(96, 110, 128));
        }

        private void StyleVehicleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void LayoutVehiclePage()
        {
            panel1.Size = new Size(1209, 490);
            panel1.Location = new Point(Math.Max(18, (Width - panel1.Width) / 2), 87);

            int leftFieldX = 142;
            int leftFieldWidth = 190;
            Label[] leftLabels = { label3, label4, label5, label6, label7, label8, label9, label10, label11 };
            Control[] leftFields = { txtCarName, txtModel, txtNumber, txtPrice,
                cmbStatus, txtColor, txtVin, cmbCategory, cmbFuelType };
            int[] leftRows = { 24, 70, 116, 162, 208, 254, 300, 346, 392, 428 };
            for (int i = 0; i < leftLabels.Length; i++)
            {
                leftLabels[i].Location = new Point(24, leftRows[i] + 4);
                leftLabels[i].Size = new Size(112, 22);
                leftFields[i].Location = new Point(leftFieldX, leftRows[i]);
                leftFields[i].Size = new Size(leftFieldWidth, 28);
            }

            label12.Location = new Point(360, 32);
            cmbTransmission.Location = new Point(480, 28);
            cmbTransmission.Size = new Size(205, 28);
            label13.Location = new Point(360, 80);
            txtCapacity.Location = new Point(480, 76);
            txtCapacity.Size = new Size(205, 26);
            label14.Location = new Point(360, 120);
            txtMileage.Location = new Point(480, 116);
            txtMileage.Size = new Size(205, 26);
            groupBox1.Location = new Point(350, 158);
            groupBox1.Size = new Size(360, 260);

            picVehicle.Location = new Point(740, 24);
            picVehicle.Size = new Size(445, 320);
            btnInsert.Location = new Point(770, 358);
            btnRemove.Location = new Point(1060, 358);
            btnInsert.Size = new Size(100, 32);
            btnRemove.Size = new Size(100, 32);

            int actionWidth = 94;
            int actionGap = 12;
            int actionStart = 740 + (445 - (actionWidth * 4 + actionGap * 3)) / 2;
            Button[] actions = { btnSave, btnAdd, btnClear, btnDelete };
            for (int i = 0; i < actions.Length; i++)
            {
                actions[i].Location = new Point(actionStart + i * (actionWidth + actionGap), 430);
                actions[i].Size = new Size(actionWidth, 34);
            }

            // Search bar sits between the panel and the table
            lblSearch.Location = new Point(18, 584);
            lblSearch.Size = new Size(64, 26);
            txtSearch.Location = new Point(86, 584);
            txtSearch.Size = new Size(300, 26);

            dataGridView1.Location = new Point(18, 618);
            dataGridView1.Size = new Size(Math.Max(300, Width - 36),
                Math.Max(120, Height - 636));
        }

        // ---------- SEARCH (NEW) ----------

        private void SetupSearch()
        {
            lblSearch.Text = "Search:";
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(25, 55, 109);
            lblSearch.TextAlign = ContentAlignment.MiddleLeft;

            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += (s, e) =>
            {
                RefreshTable();
                dataGridView1.ClearSelection();
            };

            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
        }

        private List<Vehicle> GetFilteredVehicles()
        {
            string[] terms = txtSearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Every word typed must match at least one field
            return vehicleList.Where(v => terms.All(term =>
                new[]
                {
                    v.CarID.ToString(), v.CarName, v.CarModel, v.CarNumber, v.VIN,
                    v.CarColor, v.Category, v.CarStatus, v.FuelType, v.Transmission
                }
                .Any(field => field != null &&
                     field.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)))
                .ToList();
        }

        // ---------- PICTURE HELPERS ----------

        // Makes an independent in-memory copy (no file lock, safe to dispose/replace)
        private static Image CloneImage(Image source)
        {
            return source == null ? null : new Bitmap(source);
        }

        // Shows the vehicle's picture in the box on the right
        private void ShowVehiclePicture(Vehicle v)
        {
            Image old = picVehicle.Image;
            picVehicle.SizeMode = PictureBoxSizeMode.Zoom;
            picVehicle.Image = (v == null) ? null : CloneImage(v.Picture);
            if (old != null) old.Dispose();
        }

        // ---------- BUTTONS ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Vehicle v = new Vehicle { CarID = nextCarID };
            if (!ReadFields(v)) return;

            if (!VehicleData.Add(v)) return;

            vehicleList.Add(v);
            nextCarID = vehicleList.Max(existing => existing.CarID) + 1;

            RefreshTable();
            ClearFields();
            MessageBox.Show("Vehicle added.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedVehicle == null)
            {
                MessageBox.Show("Select a car in the table first.");
                return;
            }

            if (!ReadFields(selectedVehicle)) return;
            if (!VehicleData.Update(selectedVehicle))
            {
                ReloadVehicles();
                ClearFields();
                return;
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

            if (!VehicleData.Delete(selectedVehicle.CarID)) return;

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
                    // Load into memory so the file is not locked
                    using (Image temp = Image.FromFile(dialog.FileName))
                    {
                        Image old = picVehicle.Image;
                        picVehicle.SizeMode = PictureBoxSizeMode.Zoom;
                        picVehicle.Image = new Bitmap(temp);
                        if (old != null) old.Dispose();
                    }
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            Image old = picVehicle.Image;
            picVehicle.Image = null;
            if (old != null) old.Dispose();
        }

        // ---------- GRID CLICK: fill fields AND show picture ----------

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Vehicle v = dataGridView1.Rows[e.RowIndex].DataBoundItem as Vehicle;
            if (v == null) return;

            ClearFields();
            selectedVehicle = v;

            txtCarName.Text = v.CarName;
            txtModel.Text = v.CarModel;
            txtNumber.Text = v.CarNumber;
            txtPrice.Text = v.RentPrice.ToString();
            cmbStatus.Text = v.CarStatus;
            txtColor.Text = v.CarColor;
            txtVin.Text = v.VIN;
            cmbCategory.Text = v.Category;
            cmbFuelType.Text = v.FuelType;
            cmbTransmission.Text = v.Transmission;
            txtCapacity.Text = v.SeatingCapacity.ToString();
            txtMileage.Text = v.Mileage.ToString();
            txtCargoCapacity.Text = v.CargoCapacity.ToString();

            chkAirCondition.Checked = v.AirConditioning;
            chkGps.Checked = v.GPS;
            chkBluetooth.Checked = v.Bluetooth;
            chkChildSeat.Checked = v.ChildSeat;
            chkInsurance.Checked = v.Insurance;
            chkFuelEffiency.Checked = v.FuelEfficiency;

            // Show the vehicle's picture in the box on the right
            ShowVehiclePicture(v);

            btnSave.Enabled = true;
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
            v.CarStatus = cmbStatus.SelectedIndex < 0 ? "Available" : cmbStatus.Text;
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
            v.Picture = CloneImage(picVehicle.Image);   // independent copy
            return true;
        }

        private void RefreshTable()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = GetFilteredVehicles();

            if (dataGridView1.Columns.Contains("Picture"))
                dataGridView1.Columns["Picture"].Visible = false;

            ConfigureVehicleTableColumns();
        }

        private void ConfigureVehicleTableColumns()
        {
            var headers = new Dictionary<string, string>
            {
                { "CarID", "Vehicle ID" },
                { "CarName", "Vehicle Name" },
                { "CarModel", "Model" },
                { "CarNumber", "Registration Number" },
                { "RentPrice", "Rental Price" },
                { "CarStatus", "Vehicle Status" },
                { "CarColor", "Vehicle Color" },
                { "VIN", "Vehicle Identification Number (VIN)" },
                { "Category", "Vehicle Category" },
                { "FuelType", "Fuel Type" },
                { "Transmission", "Transmission Type" },
                { "SeatingCapacity", "Seating Capacity" },
                { "Mileage", "Mileage" },
                { "Rate", "Rate" },
                { "CargoCapacity", "Cargo Capacity" },
                { "AirConditioning", "Air Conditioning" },
                { "GPS", "GPS" },
                { "Bluetooth", "Bluetooth" },
                { "ChildSeat", "Child Seat" },
                { "Insurance", "Insurance" },
                { "FuelEfficiency", "Fuel Efficiency" }
            };

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.ColumnHeadersHeight = 58;
            dataGridView1.ScrollBars = ScrollBars.Both;
            Font headerFont = dataGridView1.ColumnHeadersDefaultCellStyle.Font ?? dataGridView1.Font;

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                string header;
                if (headers.TryGetValue(column.DataPropertyName, out header))
                    column.HeaderText = header;

                if (column.Visible)
                {
                    int headerWidth = TextRenderer.MeasureText(column.HeaderText, headerFont).Width + 28;
                    column.Width = Math.Max(105, Math.Min(190, headerWidth));
                    column.MinimumWidth = 90;
                }
            }
        }

        private void ClearFields()
        {
            foreach (TextBox box in new[] { txtCarName, txtModel, txtNumber,
                txtPrice, txtColor, txtVin, txtCapacity, txtMileage, txtCargoCapacity })
            {
                box.Clear();
            }

            cmbStatus.SelectedIndex = -1;
            cmbCategory.SelectedIndex = -1;
            cmbFuelType.SelectedIndex = -1;
            cmbTransmission.SelectedIndex = -1;

            chkAirCondition.Checked = false;
            chkGps.Checked = false;
            chkBluetooth.Checked = false;
            chkChildSeat.Checked = false;
            chkInsurance.Checked = false;
            chkFuelEffiency.Checked = false;

            Image old = picVehicle.Image;
            picVehicle.Image = null;
            if (old != null) old.Dispose();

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
        private void button3_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void picVehicle_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void checkBox5_CheckedChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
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