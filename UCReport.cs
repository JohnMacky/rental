using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class UCReport : UserControl
    {
        private const string RevenueReport = "Revenue by date";
        private const string DetailReport = "Detailed (per rental)";
        private string shownReport = RevenueReport;

        private ComboBox cboReport;
        private DateTimePicker dtpFrom, dtpTo;
        private DataGridView dgvReport;
        private DateTime shownFrom, shownTo;
        private int cardsBottom = 110;

        public UCReport()
        {
            InitializeComponent();
            SetUpReports();
            Resize += (s, e) => LayoutReport();
            LayoutReport();
            ApplyReportDesign();

            // run when the screen is shown, not at app startup
            VisibleChanged += (s, e) => { if (Visible) RunReport(); };
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        // ---------- setup ----------

        private IEnumerable<Control> AllControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (Control inner in AllControls(c))
                    yield return inner;
            }
        }

        private void SetUpReports()
        {
            // hide the leftover designer controls; we build our own below
            foreach (Control c in AllControls(this).ToList())
            {
                if (c is ComboBox || c is DateTimePicker || c == dataGridView1 ||
                    (c is Button b && b.Text.Trim().Equals("Run", StringComparison.OrdinalIgnoreCase)))
                    c.Visible = false;
            }

            // hide the old "Report", "From", "To" labels  <-- NEW, paste here
            foreach (Label l in AllControls(this).OfType<Label>().ToList())
            {
                string t = l.Text.Trim();
                if (t == "Report" || t == "From" || t == "To")
                    l.Visible = false;
            }

            panel2.Dock = DockStyle.None;

            // hide the Overdue card
            Label overdue = FindLabel("Overdue");
            if (overdue?.Parent != null && overdue.Parent.Parent == panel2)
                overdue.Parent.Visible = false;

            // work out where the summary cards end...  

            // work out where the summary cards end so the grid sits below them
            foreach (string title in new[] { "Total billed", "Paid", "Outstanding", "Rentals" })
            {
                Label t = FindLabel(title);
                if (t?.Parent != null && t.Parent.Parent == panel2)
                    cardsBottom = Math.Max(cardsBottom, t.Parent.Bottom);
            }

            // toolbar
            int y = 114;
            var lblReport = new Label { Text = "Report", AutoSize = true, Location = new Point(60, y + 5) };
            cboReport = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(115, y), Width = 160 };
            cboReport.Items.Add(RevenueReport);
            cboReport.Items.Add(DetailReport);   // NEW
            cboReport.SelectedIndex = 0;

            var lblFrom = new Label { Text = "From", AutoSize = true, Location = new Point(295, y + 5) };
            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(335, y), Width = 110 };
            var lblTo = new Label { Text = "To", AutoSize = true, Location = new Point(460, y + 5) };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(485, y), Width = 110 };

            dtpFrom.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpTo.Value = new DateTime(DateTime.Today.Year, 12, 31);

            var btnRunNew = new Button
            {
                Text = "View Report",
                Location = new Point(615, y - 1),
                Size = new Size(80, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(25, 55, 109),
                ForeColor = Color.White
            };


            btnRunNew.Click += (s, e) => RunReport();

            foreach (Control c in new Control[] { lblReport, cboReport, lblFrom, dtpFrom, lblTo, dtpTo, btnRunNew })
            {
                Controls.Add(c);
                c.BringToFront();
            }

            cboReport.SelectedIndexChanged += (s, e) => RunReport();
            // grid
            dgvReport = new DataGridView();
            panel2.Controls.Add(dgvReport);
            StyleReportGrid();

            foreach (Control c in Controls.Cast<Control>().ToList())
                if (c != panel1 && c != panel2) c.BringToFront();


            WireButton("Export Excel", ExportExcel);
            WireButton("Print / PDF", PrintReport);
        }
        private void ExportExcel()
        {
            if (dgvReport == null || dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Run a report first.");
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Export Excel";
                dialog.Filter = "Excel workbook (*.xlsx)|*.xlsx";
                dialog.FileName = shownReport + " " + shownFrom.ToString("yyyy-MM-dd") + " to " + shownTo.ToString("yyyy-MM-dd");
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    using (var wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Report");

                        // title
                        ws.Cell(1, 1).Value = shownReport;
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 14;
                        ws.Cell(2, 1).Value = "From " + shownFrom.ToString("MMM dd, yyyy") + " to " + shownTo.ToString("MMM dd, yyyy");

                        int headerRow = 4;
                        int columns = dgvReport.Columns.Count;

                        // header
                        for (int c = 0; c < columns; c++)
                        {
                            var cell = ws.Cell(headerRow, c + 1);
                            cell.Value = dgvReport.Columns[c].HeaderText;
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                            cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(25, 55, 109);
                        }

                        // rows
                        int r = headerRow;
                        foreach (DataGridViewRow row in dgvReport.Rows)
                        {
                            r++;
                            bool isTotal = row.Tag as string == "total";

                            for (int c = 0; c < columns; c++)
                            {
                                var cell = ws.Cell(r, c + 1);
                                object v = row.Cells[c].Value;

                                if (v is DateTime d)
                                {
                                    cell.Value = d;
                                    cell.Style.DateFormat.Format = "mmm dd, yyyy";
                                    cell.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Left;
                                }
                                else if (v is decimal m)
                                {
                                    cell.Value = m;
                                    cell.Style.NumberFormat.Format = "#,##0.00";
                                }
                                else if (v is int i)
                                {
                                    cell.Value = i;
                                }
                                else
                                {
                                    cell.Value = Convert.ToString(v) ?? "";
                                }

                                if (isTotal)
                                {
                                    cell.Style.Font.Bold = true;
                                    cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(219, 234, 254);
                                }
                            }
                        }

                        // fit the columns to the table (not the title)
                        ws.Columns(1, columns).AdjustToContents(headerRow, r);

                        wb.SaveAs(dialog.FileName);
                    }

                    MessageBox.Show("Saved.");
                }
                catch (IOException ex)
                {
                    MessageBox.Show("Could not save the file. Is it open in Excel?\n\n" + ex.Message);
                }
            }
        }


        private void LayoutReport()
        {
            panel2.SetBounds(30, 156, Math.Max(300, Width - 54), Math.Max(200, Height - 156 - 24));
            dgvReport.SetBounds(12, cardsBottom + 12,
                Math.Max(300, panel2.Width - 24),
                Math.Max(100, panel2.Height - cardsBottom - 36));
        }

        private void WireButton(string text, Action action)
        {
            Button b = AllControls(this).OfType<Button>()
                .FirstOrDefault(x => x.Text.Trim().Equals(text, StringComparison.OrdinalIgnoreCase));
            if (b != null) b.Click += (s, e) => action();
        }

        private Label FindLabel(string title)
        {
            return AllControls(this).OfType<Label>()
                .FirstOrDefault(l => l.Text.Trim().Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        // the card's number is the other label inside the same box as its title
        private void SetCard(string title, string value)
        {
            Label t = FindLabel(title);
            if (t?.Parent == null) return;
            Label v = t.Parent.Controls.OfType<Label>().FirstOrDefault(l => l != t);
            if (v != null) v.Text = value;
        }

        private void StyleReportGrid()
        {
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.MultiSelect = false;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvReport.ColumnHeadersHeight = 36;
            dgvReport.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvReport.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 55, 109);
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
            dgvReport.RowTemplate.Height = 30;
        }

        // ---------- reports ----------
        // Billing loads the invoices from the database when it is created
        private void LoadInvoices()
        {
            using (var loader = new Billing()) { }
        }
        private void RunReport()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The From date cannot be after the To date.");
                return;
            }

            LoadInvoices();

            if (cboReport.SelectedItem?.ToString() == DetailReport)
                ShowDetailed(dtpFrom.Value.Date, dtpTo.Value.Date);
            else
                ShowRevenueByDate(dtpFrom.Value.Date, dtpTo.Value.Date);
        }
        // One row per day, newest first. Uses the same invoices the Billing screen shows.
        private void ShowRevenueByDate(DateTime from, DateTime to)
        {
            List<Invoice> invoices = Invoice.All ?? new List<Invoice>();
            List<RentalRecord> rentals = RentalRecord.All ?? new List<RentalRecord>();

            var items = new List<Tuple<DateTime, Invoice>>();
            foreach (Invoice inv in invoices)
            {
                RentalRecord r = rentals.FirstOrDefault(x =>
                    string.Equals(x.RentalID, inv.Rental, StringComparison.OrdinalIgnoreCase));
                if (r == null) continue;

                string dateText = r.Status == "Returned" ? r.ReturnDate : r.PickUpDate;
                if (!DateTime.TryParse(dateText, out DateTime d)) continue;
                if (d.Date < from || d.Date > to) continue;

                items.Add(Tuple.Create(d.Date, inv));
            }

            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("ReportDate", "Date");
            dgvReport.Columns.Add("Rentals", "Rentals");
            dgvReport.Columns.Add("Billed", "Billed");
            dgvReport.Columns.Add("Paid", "Paid");
            dgvReport.Columns.Add("Outstanding", "Outstanding");

            dgvReport.Columns["ReportDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
            foreach (string name in new[] { "Billed", "Paid", "Outstanding" })
                dgvReport.Columns[name].DefaultCellStyle.Format = "N2";
            foreach (string name in new[] { "Rentals", "Billed", "Paid", "Outstanding" })
            {
                dgvReport.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvReport.Columns[name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            int totalRentals = 0;
            decimal totalBilled = 0m, totalPaid = 0m, totalOutstanding = 0m;

            foreach (var day in items.GroupBy(x => x.Item1).OrderByDescending(g => g.Key))
            {
                int count = day.Count();
                decimal billed = day.Sum(x => x.Item2.Subtotal);
                decimal paid = day.Sum(x => x.Item2.Deposit + x.Item2.Paid);
                decimal outstanding = day.Sum(x => Math.Max(0m, x.Item2.Outstanding));

                dgvReport.Rows.Add(day.Key, count, billed, paid, outstanding);

                totalRentals += count;
                totalBilled += billed;
                totalPaid += paid;
                totalOutstanding += outstanding;
            }

            // summary cards
            SetCard("Total billed", totalBilled.ToString("N2"));
            SetCard("Paid", totalPaid.ToString("N2"));
            SetCard("Outstanding", totalOutstanding.ToString("N2"));
            SetCard("Rentals", totalRentals.ToString());

            shownFrom = from;
            shownTo = to;
            shownReport = RevenueReport;

            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(invoices.Count == 0
                    ? "No invoices are loaded yet. Open the Billing screen once, then run the report again."
                    : "No records for this period.");
                return;
            }

            int totalRow = dgvReport.Rows.Add("Total", totalRentals, totalBilled, totalPaid, totalOutstanding);
            dgvReport.Rows[totalRow].Tag = "total";
            dgvReport.Rows[totalRow].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvReport.Rows[totalRow].DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
            dgvReport.ClearSelection();
        }

        // One row per invoice, newest first.
        private void ShowDetailed(DateTime from, DateTime to)
        {
            List<Invoice> invoices = Invoice.All ?? new List<Invoice>();
            List<RentalRecord> rentals = RentalRecord.All ?? new List<RentalRecord>();

            var rows = new List<Tuple<DateTime, Invoice, RentalRecord>>();
            foreach (Invoice inv in invoices)
            {
                RentalRecord r = rentals.FirstOrDefault(x =>
                    string.Equals(x.RentalID, inv.Rental, StringComparison.OrdinalIgnoreCase));
                if (r == null) continue;

                string dateText = r.Status == "Returned" ? r.ReturnDate : r.PickUpDate;
                if (!DateTime.TryParse(dateText, out DateTime d)) continue;
                if (d.Date < from || d.Date > to) continue;

                rows.Add(Tuple.Create(d.Date, inv, r));
            }

            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("ReportDate", "Date");
            dgvReport.Columns.Add("Invoice", "Invoice");
            dgvReport.Columns.Add("Rental", "Rental");
            dgvReport.Columns.Add("Customer", "Customer");
            dgvReport.Columns.Add("Vehicle", "Vehicle");
            dgvReport.Columns.Add("Billed", "Billed");
            dgvReport.Columns.Add("Paid", "Paid");
            dgvReport.Columns.Add("Outstanding", "Outstanding");
            dgvReport.Columns.Add("Status", "Status");

            dgvReport.Columns["ReportDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
            foreach (string name in new[] { "Billed", "Paid", "Outstanding" })
            {
                dgvReport.Columns[name].DefaultCellStyle.Format = "N2";
                dgvReport.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvReport.Columns[name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            decimal totalBilled = 0m, totalPaid = 0m, totalOutstanding = 0m;

            foreach (var row in rows
                .OrderByDescending(x => x.Item1)
                .ThenByDescending(x => int.TryParse((x.Item2.InvoiceID ?? "").Replace("INV-", ""), out int n) ? n : 0))
            {
                Invoice inv = row.Item2;
                decimal billed = inv.Subtotal;
                decimal paid = inv.Deposit + inv.Paid;
                decimal outstanding = Math.Max(0m, inv.Outstanding);

                dgvReport.Rows.Add(row.Item1, inv.InvoiceID, inv.Rental, inv.Customer, row.Item3.Vehicle,
                    billed, paid, outstanding, outstanding <= 0m ? "Fully Paid" : "Pending");

                totalBilled += billed;
                totalPaid += paid;
                totalOutstanding += outstanding;
            }

            SetCard("Total billed", totalBilled.ToString("N2"));
            SetCard("Paid", totalPaid.ToString("N2"));
            SetCard("Outstanding", totalOutstanding.ToString("N2"));
            SetCard("Rentals", rows.Count.ToString());

            shownFrom = from;
            shownTo = to;
            shownReport = DetailReport;

            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No records for this period.");
                return;
            }

            int totalRow = dgvReport.Rows.Add("Total", "", "", "", "", totalBilled, totalPaid, totalOutstanding, "");
            dgvReport.Rows[totalRow].Tag = "total";
            dgvReport.Rows[totalRow].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvReport.Rows[totalRow].DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
            dgvReport.ClearSelection();
        }

        // ---------- exports ----------


        // ---------- print / PDF ----------

        private void PrintReport()
        {
            if (dgvReport == null || dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Run a report first.");
                return;
            }

            int nextRow = 0;
            var doc = new PrintDocument();

            doc.PrintPage += (s, e) =>
            {
                Rectangle area = e.MarginBounds;
                int y = area.Top;
                int columns = dgvReport.Columns.Count;
                int colWidth = area.Width / columns;
                int rowHeight = 26;

                using (var titleFont = new Font("Segoe UI", 14F, FontStyle.Bold))
                using (var boldFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var normalFont = new Font("Segoe UI", 9F))
                {
                    if (nextRow == 0)
                    {
                        e.Graphics.DrawString(shownReport, titleFont, Brushes.Black, area.Left, y);
                        y += 30;
                        e.Graphics.DrawString(
                            "From " + shownFrom.ToString("MMM dd, yyyy") + " to " + shownTo.ToString("MMM dd, yyyy"),
                            normalFont, Brushes.Black, area.Left, y);
                        y += 34;
                    }

                    for (int c = 0; c < columns; c++)
                    {
                        var cell = new Rectangle(area.Left + c * colWidth, y, colWidth, rowHeight);
                        e.Graphics.FillRectangle(Brushes.Gainsboro, cell);
                        DrawCellText(e.Graphics, dgvReport.Columns[c].HeaderText, boldFont, cell, c > 0);
                    }
                    y += rowHeight;

                    while (nextRow < dgvReport.Rows.Count && y + rowHeight <= area.Bottom)
                    {
                        DataGridViewRow row = dgvReport.Rows[nextRow];
                        bool isTotal = row.Tag as string == "total";

                        for (int c = 0; c < columns; c++)
                        {
                            var cell = new Rectangle(area.Left + c * colWidth, y, colWidth, rowHeight);
                            e.Graphics.DrawRectangle(Pens.LightGray, cell);
                            DrawCellText(e.Graphics, row.Cells[c].FormattedValue?.ToString() ?? "",
                                isTotal ? boldFont : normalFont, cell, c > 0);
                        }
                        y += rowHeight;
                        nextRow++;
                    }
                }

                e.HasMorePages = nextRow < dgvReport.Rows.Count;
            };

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 900;
                preview.Height = 700;
                preview.ShowDialog(this);   // use the printer button here, then choose "Microsoft Print to PDF"
            }
        }

        private void DrawCellText(Graphics g, string text, Font font, Rectangle cell, bool rightAlign)
        {
            var format = new StringFormat
            {
                Alignment = rightAlign ? StringAlignment.Far : StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };
            var padded = new Rectangle(cell.Left + 6, cell.Top, cell.Width - 12, cell.Height);
            g.DrawString(text, font, Brushes.Black, padded, format);
        }

        // ---------- DESIGN ----------
        private static readonly Color Navy = Color.FromArgb(25, 55, 109);
        private static readonly Color PageColor = Color.FromArgb(240, 244, 249);

        private readonly Panel toolbar = new Panel { BackColor = Color.White };
        private Button exportButton, printButton;

        private void ApplyReportDesign()
        {
            BackColor = PageColor;

            // header
            panel1.BackColor = Navy;
            foreach (Label l in AllControls(panel1).OfType<Label>())
            {
                l.ForeColor = Color.White;
                l.BackColor = Color.Transparent;
            }

            panel2.BackColor = PageColor;
            panel2.BorderStyle = BorderStyle.None;

            // white strip behind the filters
            Controls.Add(toolbar);
            toolbar.SendToBack();

            foreach (Label l in Controls.OfType<Label>()
                .Where(x => x.Text == "Report" || x.Text == "From" || x.Text == "To"))
            {
                l.BackColor = Color.White;
                l.ForeColor = Navy;
                l.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            // buttons
            Button view = FindButton("View Report");
            if (view != null)
            {
                view.Width = 100;
                StyleButton(view, Navy);
            }

            exportButton = MoveToToolbar("Export Excel", Color.FromArgb(25, 118, 80));
            printButton = MoveToToolbar("Print / PDF", Color.FromArgb(96, 110, 128));

            StyleCard("Total billed", Navy);
            StyleCard("Paid", Color.FromArgb(25, 118, 80));
            StyleCard("Outstanding", Color.FromArgb(202, 126, 24));
            StyleCard("Rentals", Color.FromArgb(37, 99, 170));

            // table
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvReport.GridColor = Color.FromArgb(226, 232, 240);
            dgvReport.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvReport.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            Resize += (s, e) => ArrangeDesign();
            ArrangeDesign();
        }

        private void ArrangeDesign()
        {
            toolbar.SetBounds(30, 104, Math.Max(300, Width - 54), 46);

            // export and print sit on the right side
            int right = Math.Max(949, Width - 36);
            if (printButton != null) printButton.Location = new Point(right - 105, 113);
            if (exportButton != null) exportButton.Location = new Point(right - 222, 113);

            // four equal summary cards
            string[] titles = { "Total billed", "Paid", "Outstanding", "Rentals" };
            int gap = 12;
            int width = (Math.Max(300, Width - 54) - 24 - gap * 3) / 4;

            for (int i = 0; i < titles.Length; i++)
            {
                Label title = FindLabel(titles[i]);
                if (title?.Parent == null || title.Parent.Parent != panel2) continue;

                Control card = title.Parent;
                card.SetBounds(12 + i * (width + gap), 8, width, 86);
                title.SetBounds(16, 10, width - 24, 22);

                Label value = card.Controls.OfType<Label>().FirstOrDefault(l => l != title);
                if (value != null) value.SetBounds(16, 38, width - 24, 36);
            }

            cardsBottom = 94;
            LayoutReport();
        }

        private void StyleCard(string titleText, Color accent)
        {
            Label title = FindLabel(titleText);
            if (title?.Parent == null || title.Parent.Parent != panel2) return;

            Control card = title.Parent;
            card.BackColor = Color.White;

            Label value = card.Controls.OfType<Label>().FirstOrDefault(l => l != title);

            title.AutoSize = false;
            title.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(100, 116, 139);
            title.BackColor = Color.White;

            if (value != null)
            {
                value.AutoSize = false;
                value.AutoEllipsis = true;
                value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                value.ForeColor = accent;
                value.BackColor = Color.White;
            }

            // colored stripe on the left edge
            card.Controls.Add(new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 5 });
        }

        private Button FindButton(string text)
        {
            return AllControls(this).OfType<Button>()
                .FirstOrDefault(b => b.Text.Trim().Equals(text, StringComparison.OrdinalIgnoreCase));
        }

        private Button MoveToToolbar(string text, Color color)
        {
            Button b = FindButton(text);
            if (b == null) return null;

            Controls.Add(b);
            b.Dock = DockStyle.None;
            b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            b.Size = new Size(105, 28);
            StyleButton(b, color);
            b.BringToFront();
            return b;
        }

        private void StyleButton(Button b, Color color)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
        }
    }
}