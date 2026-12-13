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
    public partial class Billing : UserControl
    {
        public Billing()
        {
            InitializeComponent();
        }


        private void btnrecord_Click(object sender, EventArgs e)
        {
            using (frmRecordPayment rpayment = new frmRecordPayment())
            {
                rpayment.ShowDialog(this);
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            using (frmPrintInvoice print = new frmPrintInvoice())
            {
                print.ShowDialog(this);
            }
        }

        private void btndamage_Click(object sender, EventArgs e)
        {
            if (this.Parent is Panel mainPanel)
            {
                UcDamageBilling damage = new UcDamageBilling();
                damage.Dock = DockStyle.Fill;

                mainPanel.Controls.Clear();
                mainPanel.Controls.Add(damage);
                damage.BringToFront();
            }
        }
    }
}
