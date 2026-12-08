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

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnrecord_Click(object sender, EventArgs e)
        {
            frmRecordPayment rpayment = new frmRecordPayment();
            rpayment.Show();
            this.Hide();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            var frmprint = new frmPrintInvoice();
            frmprint.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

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
