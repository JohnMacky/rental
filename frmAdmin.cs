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
            StyleTables(page);
            page.BringToFront();
        }

        private void StyleTables(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                DataGridView grid = control as DataGridView;
                if (grid != null)
                {
                    grid.BackgroundColor = Color.White;
                    grid.BorderStyle = BorderStyle.None;
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    grid.GridColor = Color.FromArgb(229, 234, 241);
                    grid.EnableHeadersVisualStyles = false;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
                    grid.ColumnHeadersHeight = 38;
                    grid.DefaultCellStyle.BackColor = Color.White;
                    grid.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 70);
                    grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                    grid.DefaultCellStyle.Padding = new Padding(8, 3, 8, 3);
                    grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
                    grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 55, 109);
                    grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
                    grid.RowTemplate.Height = 34;
                    grid.RowHeadersVisible = false;
                    grid.MultiSelect = false;
                    grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    grid.AutoSizeColumnsMode = grid.Parent is Car
                        ? DataGridViewAutoSizeColumnsMode.None
                        : DataGridViewAutoSizeColumnsMode.Fill;
                    grid.AllowUserToResizeRows = false;
                }

                if (control.HasChildren)
                    StyleTables(control);
            }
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
            using (FRMAddUser adduser = new FRMAddUser())
            {
                adduser.ShowDialog(this);
            }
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
