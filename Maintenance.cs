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
    public partial class Maintenance : UserControl
    {
        public Maintenance()
        {
            InitializeComponent();
            BackColor = Color.FromArgb(240, 244, 249);
            label1.Text = "Maintenance";
            label1.BackColor = Color.MidnightBlue;
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Padding = new Padding(22, 0, 0, 0);
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Height = 58;

            label8.BackColor = Color.MidnightBlue;
            label8.ForeColor = Color.FromArgb(220, 230, 242);
            label8.Font = new Font("Segoe UI", 9F);
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.BringToFront();

            groupBox1.Text = "Maintenance records";
            groupBox1.BackColor = Color.White;
            groupBox1.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.Padding = new Padding(12);

            groupBox2.Text = "Add maintenance record";
            groupBox2.BackColor = Color.FromArgb(247, 249, 252);
            groupBox2.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            foreach (Label fieldLabel in new[] { label2, label3, label4, label5, label6 })
            {
                fieldLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                fieldLabel.ForeColor = Color.FromArgb(71, 85, 105);
            }

            foreach (TextBox textBox in new[] { textBox1, textBox2, textBox3 })
            {
                textBox.Font = new Font("Segoe UI", 9F);
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = Color.White;
            }

            dateTimePicker1.Font = new Font("Segoe UI", 9F);
            dateTimePicker1.CalendarMonthBackground = Color.White;
            comboBox1.Font = new Font("Segoe UI", 9F);
            comboBox1.FlatStyle = FlatStyle.Standard;
            comboBox1.BackColor = Color.White;

            button1.Text = "Submit";
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.BackColor = Color.FromArgb(25, 118, 80);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(229, 234, 241);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
            dataGridView1.RowTemplate.Height = 32;

            groupBox1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            groupBox2.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutMaintenance();
            LayoutMaintenance();
        }

        private void LayoutMaintenance()
        {
            int margin = 24;
            int contentWidth = Math.Max(300, Width - margin * 2);
            groupBox1.Location = new Point(margin, 76);
            groupBox1.Size = new Size(contentWidth, Math.Max(300, Height - 100));
            groupBox2.Location = new Point(16, 24);
            groupBox2.Size = new Size(Math.Max(260, groupBox1.ClientSize.Width - 32), 150);

            int innerWidth = groupBox2.ClientSize.Width - 32;
            int gap = 12;
            int cellWidth = Math.Max(100, (innerWidth - gap * 5) / 6);
            Control[] fields = { textBox1, dateTimePicker1, textBox2, textBox3, comboBox1 };
            Label[] labels = { label2, label4, label5, label3, label6 };
            for (int i = 0; i < fields.Length; i++)
            {
                int x = 16 + i * (cellWidth + gap);
                labels[i].Location = new Point(x, 42);
                labels[i].Size = new Size(cellWidth, 20);
                fields[i].Location = new Point(x, 66);
                fields[i].Size = new Size(cellWidth, 30);
            }

            int submitX = 16 + 5 * (cellWidth + gap);
            button1.Location = new Point(submitX, 65);
            button1.Size = new Size(cellWidth, 34);

            dataGridView1.Location = new Point(16, 190);
            dataGridView1.Size = new Size(Math.Max(260, groupBox1.ClientSize.Width - 32),
                Math.Max(100, groupBox1.ClientSize.Height - 210));
            label8.Location = new Point(Math.Max(12, Width - label8.Width - 24), 22);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
