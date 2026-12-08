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
    public partial class Rent : UserControl
    {
        public Rent()
        {
            InitializeComponent();
        }
        private void btnrented_Click(object sender, EventArgs e)
        {
            if (this.Parent is Panel mainPanel)
            {
                ReservedCarsUc reservedCars = new ReservedCarsUc();
                reservedCars.Dock = DockStyle.Fill;

                mainPanel.Controls.Clear();
                mainPanel.Controls.Add(reservedCars);
                reservedCars.BringToFront();
            }
        }
    }
}
