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
    public partial class frmAdmin : Form
    {
        public frmAdmin()
        {
            InitializeComponent();
        }
        public void ShowPage(UserControl page)
        {
            rentalpanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            rentalpanel.Controls.Add(page);
            page.BringToFront();
        }
        private void frmAdmin_Load(object sender, EventArgs e)
        {
            ShowPage(new UserControl1());

        }

        private void rentalpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void dahboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new UserControl1());

        }

        private void billingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new Billing());
        }

        private void maintenanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new UCReport());
        }

        private void reservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new UCReservation());
        }


        private void vehiclesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new Car());

        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new Maintenance());
        }
        
        private void rentalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowPage(new VehicleStatus());
        }

        private void rentedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new ReservedCarsUc());
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var adduser = new FRMAddUser();
            adduser.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to logout?", "Logout",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                Application.Restart();   
            }
        }
    }
}
