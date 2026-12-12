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
    public partial class ReservedCarsUc : UserControl
    {
        public ReservedCarsUc()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            var returnfrm = new ReturnForm();
            returnfrm.Show();
            this.Hide();
        }
    }
}
