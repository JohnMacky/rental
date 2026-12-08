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
        private void ShowPage(UserControl page)
        {
            rentalpanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            rentalpanel.Controls.Add(page);
        }
        private void frmAdmin_Load(object sender, EventArgs e)
        {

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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
