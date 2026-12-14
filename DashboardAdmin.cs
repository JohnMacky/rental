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
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
            BackColor = Color.FromArgb(240, 244, 249);
            panel1.Dock = DockStyle.Fill;
            panel1.Margin = new Padding(0);
            panel1.BackColor = Color.FromArgb(240, 244, 249);

            panel2.Height = 56;
            panel2.BackColor = Color.MidnightBlue;
            label20.Location = new Point(22, 8);
            label20.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label20.ForeColor = Color.White;
            label21.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label21.Location = new Point(panel2.Width - label21.Width - 22, 20);
            label21.ForeColor = Color.FromArgb(220, 230, 242);

            StyleDashboardCards();
            label19.Text = "Overdue returns";
            label19.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label19.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox10.BackColor = Color.White;
            groupBox10.ForeColor = Color.FromArgb(25, 55, 109);
            groupBox10.Padding = new Padding(12, 34, 12, 12);
            dataGridView1.Dock = DockStyle.None;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            Resize += (s, e) => LayoutDashboard();
            LayoutDashboard();
        }

        private void StyleDashboardCards()
        {
            GroupBox[] cards = { groupBox1, groupBox2, groupBox3, groupBox4, groupBox5,
                groupBox6, groupBox7, groupBox8, groupBox9 };
            Label[] titles = { label1, label12, label4, label5, label6,
                label7, label8, label9, label10 };
            Label[] values = { label2, label3, label11, label13, label14,
                label15, label16, label17, label18 };
            Color[] accents =
            {
                Color.FromArgb(37, 74, 128), Color.FromArgb(38, 125, 92),
                Color.FromArgb(55, 117, 173), Color.FromArgb(91, 103, 163),
                Color.FromArgb(190, 133, 38), Color.FromArgb(125, 91, 153),
                Color.FromArgb(176, 66, 66), Color.FromArgb(38, 125, 92),
                Color.FromArgb(37, 74, 128)
            };

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].BackColor = Color.White;
                cards[i].ForeColor = Color.FromArgb(25, 55, 109);
                cards[i].Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                cards[i].Padding = new Padding(10);

                titles[i].AutoSize = false;
                titles[i].Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                titles[i].ForeColor = Color.FromArgb(91, 103, 120);
                titles[i].TextAlign = ContentAlignment.MiddleLeft;

                values[i].AutoSize = false;
                values[i].Font = new Font("Segoe UI", 20F, FontStyle.Bold);
                values[i].ForeColor = accents[i];
                values[i].TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void LayoutDashboard()
        {
            int margin = 24;
            int gap = 16;
            int availableWidth = Math.Max(300, panel1.ClientSize.Width - margin * 2);
            int cardWidth = Math.Max(150, (availableWidth - gap * 4) / 5);
            int cardHeight = 94;
            int firstRowY = panel2.Bottom + 18;
            int secondRowY = firstRowY + cardHeight + 14;

            GroupBox[] firstRow = { groupBox1, groupBox2, groupBox3, groupBox4, groupBox5 };
            for (int i = 0; i < firstRow.Length; i++)
                LayoutMetricCard(firstRow[i], i, margin + i * (cardWidth + gap), firstRowY, cardWidth, cardHeight);

            GroupBox[] secondRow = { groupBox6, groupBox7, groupBox8, groupBox9 };
            int secondRowWidth = secondRow.Length * cardWidth + (secondRow.Length - 1) * gap;
            int secondRowX = Math.Max(margin, (panel1.ClientSize.Width - secondRowWidth) / 2);
            for (int i = 0; i < secondRow.Length; i++)
                LayoutMetricCard(secondRow[i], i + 5, secondRowX + i * (cardWidth + gap), secondRowY, cardWidth, cardHeight);

            int sectionY = secondRowY + cardHeight + 18;
            int sectionHeight = Math.Max(150, panel1.ClientSize.Height - sectionY - margin);
            groupBox10.Location = new Point(margin, sectionY);
            groupBox10.Size = new Size(availableWidth, sectionHeight);
            label19.Location = new Point(12, 8);
            dataGridView1.Location = new Point(12, 38);
            dataGridView1.Size = new Size(Math.Max(250, groupBox10.ClientSize.Width - 24),
                Math.Max(90, groupBox10.ClientSize.Height - 50));
            label21.Location = new Point(panel2.ClientSize.Width - label21.Width - 22, 20);
        }

        private void LayoutMetricCard(GroupBox card, int index, int x, int y, int width, int height)
        {
            Label[] titles = { label1, label12, label4, label5, label6,
                label7, label8, label9, label10 };
            Label[] values = { label2, label3, label11, label13, label14,
                label15, label16, label17, label18 };

            card.Location = new Point(x, y);
            card.Size = new Size(width, height);
            titles[index].Location = new Point(12, 12);
            titles[index].Size = new Size(width - 28, 22);
            values[index].Location = new Point(12, 38);
            values[index].Size = new Size(width - 28, 40);
        }

    }
}
