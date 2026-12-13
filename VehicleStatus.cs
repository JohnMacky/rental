using System;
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

            btnRent.Click -= btnRent_Click;
            btnRent.Click += btnRent_Click;
            btnSearch.Click += (s, e) => ShowCars();
            txtSearch.TextChanged += (s, e) => ShowCars();
            dataGridView1.CellClick += dataGridView1_CellClick;
            this.Load += (s, e) => { SelectedCar = null; ShowCars(); };
        }

        private void ShowCars()
        {
            string word = txtSearch.Text.Trim().ToLower();

            dataGridView1.DataSource = Car.vehicleList
                .Where(v => $"{v.CarID} {v.CarName} {v.CarModel} {v.CarNumber} {v.Category} {v.CarStatus}"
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
            txtPrice.Text = v.RentPrice.ToString();
            txtCategory.Text = v.Category;
            txtCapacity.Text = v.SeatingCapacity.ToString();
            txtMileage.Text = v.Mileage.ToString();
            txtStatus.Text = v.CarStatus;
            picVehicle.Image = v.Picture;
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (SelectedCar == null || SelectedCar.CarStatus != "Available")
            {
                MessageBox.Show("Select an available car first.");
                return;
            }

            Control container = this.Parent;
            if (container == null) return;

            Rent rent = new Rent();
            rent.Dock = DockStyle.Fill;

            container.Controls.Add(rent);
            rent.BringToFront();
            container.Controls.Remove(this);
        }
    }
}