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
    public partial class frmRecordPayment : Form
    {
        public decimal Amount { get; private set; }
        public string Method { get; private set; }

        public frmRecordPayment()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterParent;

            cbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMethod.Items.Clear();
            cbMethod.Items.AddRange(new object[] { "Cash", "GCash", "Card", "Bank Transfer" });

            btnRecord.Click += btnRecord_Click;
            btnCancel.Click += btnCancel_Click_1;
        }
        private void frmRecordPayment_Load(object sender, EventArgs e)
        {

        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(tbAmount.Text, out decimal value) || value <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                tbAmount.Focus();
                return;
            }

            if (cbMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payment method.");
                cbMethod.Focus();
                return;
            }

            Amount = value;
            Method = cbMethod.Text;
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
    
}
