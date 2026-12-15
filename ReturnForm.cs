using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class ReturnForm : Form
    {
        private readonly RentalRecord rental;

        public ReturnForm()
        {
            InitializeComponent();
        }

        public ReturnForm(RentalRecord r) : this()
        {
            rental = r;

            txtRentalInfo.Text = $"{r.RentalID}  |  {r.Customer}  |  {r.Vehicle}";
            txtRentalInfo.ReadOnly = true;

            if (cboFuel.Items.Count == 0)
                cboFuel.Items.AddRange(new object[] { "Empty", "1/4", "1/2", "3/4", "Full" });
            if (cboDamage.Items.Count == 0)
                cboDamage.Items.AddRange(new object[] { "None", "Scratch", "Dent", "Broken glass", "Interior damage", "Other" });

            dtpReturned.Value = DateTime.Today;

            btnSubmitReport.Click += (s, e) => SubmitReport();
        }

        private int FuelToPercent(string level)
        {
            switch (level)
            {
                case "Empty": return 0;
                case "1/4": return 25;
                case "1/2": return 50;
                case "3/4": return 75;
                default: return 100;
            }
        }

        private void SubmitReport()
        {
            if (cboFuel.SelectedItem == null)
            {
                MessageBox.Show("Choose the fuel level.");
                return;
            }
            if (!int.TryParse(txtMileage.Text.Trim(), out int mileageNow))
            {
                MessageBox.Show("Type the mileage as a number.");
                return;
            }
            if (int.TryParse(rental.MileageBefore, out int before) && mileageNow < before)
            {
                MessageBox.Show("Mileage cannot be lower than the mileage before.");
                return;
            }

            string damage = cboDamage.SelectedItem?.ToString();
            bool damaged = !string.IsNullOrEmpty(damage) && damage != "None";

            try
            {
                RentalRecord.SaveReturn(rental.RentalID, dtpReturned.Value, mileageNow,
                    FuelToPercent(cboFuel.SelectedItem.ToString()));
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not save the return: " + ex.Message);
                return;
            }

            Vehicle car = Car.vehicleList?.FirstOrDefault(c => $"{c.CarID}" == rental.VehicleID);
            string vehicleStatus = damaged ? "Maintenance" : "Available";
            if (car != null && !VehicleData.SetStatusAndMileage(car.CarID, vehicleStatus, mileageNow))
            {
                try { RentalRecord.SaveStatus(rental.RentalID, "Rented"); } catch (MySqlException) { }
                return;
            }

            if (car != null)
            {
                car.CarStatus = vehicleStatus;
                car.Mileage = mileageNow;
            }

            rental.Status = "Returned";
            Invoice inv = Invoice.MarkReturned(rental, dtpReturned.Value);

            decimal.TryParse(txtExtraCharges.Text.Replace(",", "").Trim(), out decimal extra);

            // extra fees are always billed directly
            if (extra > 0 && inv != null)
                inv.AddExtra(extra, txtExtraDescription.Text.Trim());

            try
            {
                inv?.SaveChargesToDatabase();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("The invoice charges were not saved: " + ex.Message);
            }

            // damage goes to Maintenance; no claim until a cost is entered
            if (damaged)
            {
                string desc = (damage + " " + txtDamageDescription.Text).Trim();

                if (inv != null)
                    inv.Notes += (string.IsNullOrEmpty(inv.Notes) ? "" : "; ") + "Inspection: " + desc;

                try
                {
                    var job = new MaintenanceRecord
                    {
                        ID = "M" + (MaintenanceRecord.All.Count + 1),
                        RentalID = rental.RentalID,
                        VehicleID = rental.VehicleID,
                        Vehicle = rental.Vehicle,
                        Work = desc,
                        StartDate = dtpReturned.Value.ToShortDateString(),
                        Status = "Pending"
                    };
                    job.Save();
                    MaintenanceRecord.All.Add(job);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Maintenance job not saved: " + ex.Message);
                }
            }

            MessageBox.Show("Return saved.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnSubmitReport_Click(object sender, EventArgs e)
        {
        }
    }
}