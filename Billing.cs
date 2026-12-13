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
            panel1.Dock = DockStyle.Top;
            panel1.Height = 56;
            label10.Text = "Billing";
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnrecord.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnprint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btndamage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutBilling();
            LayoutBilling();
        }

        private void LayoutBilling()
        {
            int margin = 24;
            int contentWidth = Math.Max(300, ClientSize.Width - margin * 2);
            int firstGridHeight = Math.Max(160, (ClientSize.Height - 220) / 2);
            int secondGridTop = 142 + firstGridHeight + 16;

            btnrecord.Location = new Point(margin, 76);
            btnprint.Location = new Point(margin + btnrecord.Width + 12, 76);
            btndamage.Location = new Point(Math.Max(margin, ClientSize.Width - margin - btndamage.Width), 76);

            dataGridView1.Location = new Point(margin, 136);
            dataGridView1.Size = new Size(contentWidth, firstGridHeight);
            dataGridView2.Location = new Point(margin, secondGridTop);
            dataGridView2.Size = new Size(contentWidth,
                Math.Max(120, ClientSize.Height - secondGridTop - margin));

            label9.Location = new Point(Math.Max(12, panel1.ClientSize.Width - label9.Width - 20), 19);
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
