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
    public partial class frmRentalAgent : Form
    {
        private readonly ActiveMenuRenderer menuRenderer;

        public frmRentalAgent()
        {
            InitializeComponent();
            menuRenderer = new ActiveMenuRenderer();
            menuStrip1.Renderer = menuRenderer;
            SetActiveNavigation(dahboardToolStripMenuItem);
        }

        private void SetActiveNavigation(ToolStripMenuItem item)
        {
            menuRenderer.ActiveItem = item;
            menuStrip1.Invalidate();
        }

        private sealed class ActiveMenuRenderer : ToolStripProfessionalRenderer
        {
            public ToolStripMenuItem ActiveItem { get; set; }

            public ActiveMenuRenderer() : base(new SidebarColorTable())
            {
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (e.Item != ActiveItem)
                {
                    base.OnRenderMenuItemBackground(e);
                    return;
                }

                Rectangle bounds = new Rectangle(Point.Empty, e.Item.Size);
                using (SolidBrush background = new SolidBrush(Color.FromArgb(39, 91, 148)))
                    e.Graphics.FillRectangle(background, bounds);
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(113, 190, 255)))
                    e.Graphics.FillRectangle(accent, bounds.Left, bounds.Top, 4, bounds.Height);
            }
        }

        private sealed class SidebarColorTable : ProfessionalColorTable
        {
            public override Color MenuItemSelected => Color.FromArgb(40, 65, 112);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(40, 65, 112);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(40, 65, 112);
            public override Color MenuItemBorder => Color.FromArgb(40, 65, 112);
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
                    grid.AutoSizeColumnsMode = grid.Parent is Car
                        ? DataGridViewAutoSizeColumnsMode.None
                        : DataGridViewAutoSizeColumnsMode.Fill;
                    grid.AllowUserToResizeRows = false;
                }

                if (control.HasChildren)
                    StyleTables(control);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to logout?", "Logout",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                this.FindForm().Close();
            }
        }
        private void dahboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetActiveNavigation(dahboardToolStripMenuItem);
            ShowPage(new UserControl1());
        }

        private void billingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetActiveNavigation(billingToolStripMenuItem);
            ShowPage(new Billing());
        }

        private void reservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new UCReservation());
        }

        private void vehiclesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetActiveNavigation(vehiclesToolStripMenuItem);
            ShowPage(new Car());
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetActiveNavigation(reportsToolStripMenuItem);
            ShowPage(new Maintenance());
        }

        private void rentalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SetActiveNavigation(rentalToolStripMenuItem1);
            ShowPage(new VehicleStatus());
        }

        private void rentedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetActiveNavigation(rentedToolStripMenuItem);
            ShowPage(new ReservedCarsUc());
        }

        private void frmRentalAgent_Load(object sender, EventArgs e)
        {
            SetActiveNavigation(dahboardToolStripMenuItem);
            ShowPage(new UserControl1());
        }
    }
}
