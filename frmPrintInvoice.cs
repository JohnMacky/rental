using System;                        // basic tools
using System.Drawing;                // pictures, positions, sizes
using System.Drawing.Printing;       // printing
using System.Linq;                   // lets us search a list
using System.Windows.Forms;          // windows, labels, buttons

namespace rental
{
    public partial class frmPrintInvoice : Form
    {
        private Bitmap snapshot;      // picture of the invoice used for printing

        public frmPrintInvoice()
        {
            InitializeComponent();    // draws the window
        }

        // used by the Billing screen
        public frmPrintInvoice(Invoice inv) : this()
        {
            lblInvoiceId.Text = inv.InvoiceID;
            lblCustomer.Text = inv.Customer;

            // find the rental that belongs to this invoice (same ID, like R1)
            RentalRecord r = RentalRecord.All.FirstOrDefault(x => x.RentalID == inv.Rental);
            if (r != null)                          // only if we found it
            {
                lblVehicle.Text = r.Vehicle;        // car name
                lblPickup.Text = r.PickUpDate;      // pick up date
            }

            // if there is a return date, show it. If not, say so.
            lblReturned.Text = inv.ReturnedOn.HasValue
                ? inv.ReturnedOn.Value.ToShortDateString()
                : "Not yet returned";

            lblDaysRate.Text = inv.PlannedDays + " day/s x " + Money(inv.Rate);

            lblCharges.Text = Money(inv.RentalCharges);
            lblLateFee.Text = Money(inv.LateFee);
            lblSubtotal.Text = Money(inv.Subtotal);
            lblDeposit.Text = "- " + Money(inv.Deposit);
            label27.Text = "Paid";                   // was "Partial"
            lblPaid.Text = "- " + Money(inv.Paid);
            lblOutstanding.Text = Money(inv.Outstanding);

            AddChargeLines(inv);                     // Extra and Damage lines

            btnClose.Click += (s, e) => Close();
            btnPrint.Click += (s, e) => PrintInvoice();
        }

        private void AddChargeLines(Invoice inv)     // makes room, then adds 2 lines
        {
            int gap = label8.Top - label7.Top;       // space between two lines
            int lineTop = label6.Top;                // the dashed line under Late fee

            // push the dashed line and everything under it down by 2 lines
            foreach (Control c in Controls)
            {
                if (c.Top >= lineTop) c.Top += gap * 2;
            }
            Height += gap * 2;                       // make the window taller

            AddLine("Extra charges", inv.ExtraCharges, label8.Top + gap);
            AddLine("Damage charges", inv.DamageCharges, label8.Top + gap * 2);
        }

        private void AddLine(string title, decimal amount, int top)
        {
            Label name = new Label();                // the words on the left
            name.Text = title;
            name.Font = label8.Font;                 // same letters as Late fee
            name.Location = new Point(label8.Left, top);
            name.Size = label8.Size;
            name.TextAlign = label8.TextAlign;

            Label value = new Label();               // the number on the right
            value.Text = Money(amount);
            value.Font = lblLateFee.Font;
            value.Location = new Point(lblLateFee.Left, top);
            value.AutoSize = true;

            Controls.Add(name);                      // put both on the window
            Controls.Add(value);
        }

        private string Money(decimal value)
        {
            return value.ToString("N2");     // 4500 becomes 4,500.00
        }

        private void PrintInvoice()
        {
            // hide the buttons so they don't appear on paper
            btnClose.Visible = false;
            btnPrint.Visible = false;
            Refresh();

            // take a picture of the form's inside area
            Rectangle area = RectangleToScreen(ClientRectangle);
            snapshot = new Bitmap(area.Width, area.Height);
            using (Graphics g = Graphics.FromImage(snapshot))
                g.CopyFromScreen(area.Location, Point.Empty, area.Size);

            btnClose.Visible = true;
            btnPrint.Visible = true;

            var doc = new PrintDocument();
            doc.PrintPage += (s, e) =>
            {
                e.Graphics.DrawImage(snapshot, e.MarginBounds.Left, e.MarginBounds.Top);
                e.HasMorePages = false;
            };

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 800;
                preview.Height = 900;
                preview.ShowDialog();        // Print button inside the preview sends it to the printer
            }
        }
    }
}