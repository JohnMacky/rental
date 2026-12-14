using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rental
{
    public partial class ReturnForm : Form
    {
        private readonly RentalRecord rental;     // the rental being returned

        // keeps the Designer happy
        public ReturnForm()
        {
            InitializeComponent();
        }

        // used by the Rental Overview screen
        public ReturnForm(RentalRecord r) : this()
        {
            rental = r;

            // the long box at the top shows which rental is being returned
            txtRentalInfo.Text = $"{r.RentalID}  |  {r.Customer}  |  {r.Vehicle}";
            txtRentalInfo.ReadOnly = true;

            // fill the dropdowns if they are empty
            if (cboFuel.Items.Count == 0)
                cboFuel.Items.AddRange(new object[] { "Empty", "1/4", "1/2", "3/4", "Full" });
            if (cboDamage.Items.Count == 0)
                cboDamage.Items.AddRange(new object[] { "None", "Scratch", "Dent", "Broken glass", "Interior damage", "Other" });

            dtpReturned.Value = DateTime.Today;   // date returned starts as today

            btnSubmitReport.Click += (s, e) => SubmitReport();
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

            rental.Status = "Returned";                   // the rental is finished

            Invoice inv = Invoice.MarkReturned(rental, dtpReturned.Value);   // final charges for the invoice

            // extra charges typed in the Return Form
            decimal.TryParse(txtExtraCharges.Text.Replace(",", "").Trim(), out decimal extra);
            if (extra > 0)
                inv.AddExtra(extra, txtExtraDescription.Text.Trim());

            // damage found at inspection is noted on the invoice; the charge is added later with Damage Billing
            string damage = cboDamage.SelectedItem?.ToString();
            bool damaged = !string.IsNullOrEmpty(damage) && damage != "None";
            if (damaged)
            {
                inv.Notes += (inv.Notes == "" ? "" : "; ") + "Inspection: " + damage + " " + txtDamageDescription.Text.Trim();

                // send the damage to the Maintenance screen
                MaintenanceRecord job = new MaintenanceRecord();
                job.ID = "M" + (MaintenanceRecord.All.Count + 1);
                job.RentalID = rental.RentalID;        // who caused it, for billing
                job.VehicleID = rental.VehicleID;
                job.Vehicle = rental.Vehicle;
                job.Work = (damage + " " + txtDamageDescription.Text).Trim();
                job.StartDate = dtpReturned.Value.ToShortDateString();
                job.Status = "Pending";
                MaintenanceRecord.All.Add(job);
            }

            Vehicle car = Car.vehicleList.FirstOrDefault(c => $"{c.CarID}" == rental.VehicleID);
            if (car != null)
            {
                // damaged cars go to Maintenance, others can be rented again
                car.CarStatus = damaged ? "Maintenance" : "Available";
                car.Mileage = mileageNow;                 // if Mileage is a string, use mileageNow.ToString()
            }

            MessageBox.Show("Return saved.");
            this.DialogResult = DialogResult.OK;          // tells the other screen it worked
            this.Close();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }
    }
}