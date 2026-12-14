using System;                       
using System.Drawing;              
using System.Drawing.Printing;     
using System.Linq;                   
using System.Windows.Forms;          
namespace rental
{
    public partial class frmPrintInvoice : Form
    {
        private Bitmap snapshot;    

        public frmPrintInvoice()
        {
            InitializeComponent();    
        }

      
        public frmPrintInvoice(Invoice inv) : this()
        {
            lblInvoiceId.Text = inv.InvoiceID;
            lblCustomer.Text = inv.Customer;

            
            RentalRecord r = RentalRecord.All.FirstOrDefault(x => x.RentalID == inv.Rental);
            if (r != null)                         
            {
                lblVehicle.Text = r.Vehicle;       
                lblPickup.Text = r.PickUpDate;      
            }

           
            lblReturned.Text = inv.ReturnedOn.HasValue
                ? inv.ReturnedOn.Value.ToShortDateString()
                : "Not yet returned";

            lblDaysRate.Text = inv.PlannedDays + " day/s x " + Money(inv.Rate);

            lblCharges.Text = Money(inv.RentalCharges);
            lblLateFee.Text = Money(inv.LateFee);
            lblSubtotal.Text = Money(inv.Subtotal);
            lblDeposit.Text = "- " + Money(inv.Deposit);
            label27.Text = "Paid";                  
            lblPaid.Text = "- " + Money(inv.Paid);
            lblOutstanding.Text = Money(inv.Outstanding);
  
            AddChargeLines(inv);                

            btnClose.Click += (s, e) => Close();
            btnPrint.Click += (s, e) => PrintInvoice();
        }

        private void AddChargeLines(Invoice inv)    
        {
            int gap = label8.Top - label7.Top;  
            int lineTop = label6.Top;              


            foreach (Control c in Controls)
            {
                if (c.Top >= lineTop) c.Top += gap * 2;
            }
            Height += gap * 2;                      

            AddLine("Extra charges", inv.ExtraCharges, label8.Top + gap);
            AddLine("Damage charges", inv.DamageCharges, label8.Top + gap * 2);
        }

        private void AddLine(string title, decimal amount, int top)
        {
            Label name = new Label();              
            name.Text = title;
            name.Font = label8.Font;
            name.Location = new Point(label8.Left, top);
            name.Size = label8.Size;
            name.TextAlign = label8.TextAlign;

            Label value = new Label();             
            value.Text = Money(amount);
            value.Font = lblLateFee.Font;
            value.Location = new Point(lblLateFee.Left, top);
            value.AutoSize = true;

            Controls.Add(name);                     
            Controls.Add(value);
        }

        private string Money(decimal value)
        {
            return value.ToString("N2");   
        }

        private void PrintInvoice()
        {
           
            btnClose.Visible = false;
            btnPrint.Visible = false;
            Refresh();

           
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
                preview.ShowDialog();        
            }
        }
    }
}