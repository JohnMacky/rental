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
            Vehicle car = Car.vehicleList.FirstOrDefault(c => $"{c.CarID}" == rental.VehicleID);
            string vehicleStatus = damaged ? "Maintenance" : "Available";
            if (car != null && !VehicleData.SetStatusAndMileage(car.CarID, vehicleStatus, mileageNow))
                return;

            if (car != null)
            {
                car.CarStatus = vehicleStatus;
                car.Mileage = mileageNow;
            }

            rental.Status = "Returned";                   
            Invoice inv = Invoice.MarkReturned(rental, dtpReturned.Value);  
            decimal.TryParse(txtExtraCharges.Text.Replace(",", "").Trim(), out decimal extra);
            if (extra > 0)
                inv.AddExtra(extra, txtExtraDescription.Text.Trim());

            if (damaged)
            {
                inv.Notes += (inv.Notes == "" ? "" : "; ") + "Inspection: " + damage + " " + txtDamageDescription.Text.Trim();

                MaintenanceRecord job = new MaintenanceRecord();
                job.ID = "M" + (MaintenanceRecord.All.Count + 1);
                job.RentalID = rental.RentalID;       
                job.VehicleID = rental.VehicleID;
                job.Vehicle = rental.Vehicle;
                job.Work = (damage + " " + txtDamageDescription.Text).Trim();
                job.StartDate = dtpReturned.Value.ToShortDateString();
                job.Status = "Pending";
                MaintenanceRecord.All.Add(job);
            }

            MessageBox.Show("Return saved.");
            this.DialogResult = DialogResult.OK;          
            this.Close();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }
    }
}