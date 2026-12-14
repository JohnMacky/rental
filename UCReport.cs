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
    public partial class UCReport : UserControl
    {
        public UCReport()
        {
            InitializeComponent();
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, panel1.Height);
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            dataGridView1.Location = new Point(24, 122);
            btnPrint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRun.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Resize += (s, e) => LayoutReport();
            LayoutReport();
        }

        private void LayoutReport()
        {
            panel2.Location = new Point(0, panel1.Height);
            panel2.Size = new Size(Width, Math.Max(300, Height - panel1.Height));
            dataGridView1.Location = new Point(24, 122);
            dataGridView1.Size = new Size(Math.Max(300, Width - 48),
                Math.Max(120, panel2.Height - 146));
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
