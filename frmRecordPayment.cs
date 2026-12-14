using System;                        // basic tools
using System.Windows.Forms;          // windows, boxes, buttons

namespace rental
{
    public partial class frmRecordPayment : Form
    {
        public decimal Amount { get; private set; }   // money typed in
        public string Method { get; private set; }    // Cash, GCash, and so on

        public frmRecordPayment()            // runs when the window is made
        {
            InitializeComponent();           // draws the window

            StartPosition = FormStartPosition.CenterParent;   // open in the middle

            cbMethod.DropDownStyle = ComboBoxStyle.DropDownList;   // choose only, no typing
            cbMethod.Items.Clear();                                // empty the list
            cbMethod.Items.AddRange(new object[] { "Cash", "GCash", "Card", "Bank Transfer" });
        }

        private void frmRecordPayment_Load(object sender, EventArgs e)
        {
            // empty, but keep it: the Designer file looks for it
        }

        private void btnRecord_Click(object sender, EventArgs e)   // Record button
        {
            // is it a number, and more than 0?
            if (!decimal.TryParse(tbAmount.Text, out decimal value) || value <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                tbAmount.Focus();            // put the cursor back in the box
                return;                      // stop here
            }

            if (cbMethod.SelectedIndex == -1)   // -1 means nothing chosen
            {
                MessageBox.Show("Please select a payment method.");
                cbMethod.Focus();
                return;
            }

            Amount = value;                  // remember the money
            Method = cbMethod.Text;          // remember how they paid
            DialogResult = DialogResult.OK;  // close and say "it worked"
        }

        private void btnCancel_Click_1(object sender, EventArgs e)   // Cancel button
        {
            DialogResult = DialogResult.Cancel;   // close without saving
        }
    }
}