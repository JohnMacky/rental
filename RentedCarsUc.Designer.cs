namespace rental
{
    partial class RentedCarsUcTigDisplay
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.reservedRentalsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.activeRentalsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1296, 50);
            this.label1.TabIndex = 0;
            this.label1.Text = "Rented Cars";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // reservedRentalsToolStripMenuItem
            // 
            this.reservedRentalsToolStripMenuItem.BackColor = System.Drawing.Color.LightGray;
            this.reservedRentalsToolStripMenuItem.Name = "reservedRentalsToolStripMenuItem";
            this.reservedRentalsToolStripMenuItem.Size = new System.Drawing.Size(135, 26);
            this.reservedRentalsToolStripMenuItem.Text = "Reserved Rentals";
            // 
            // activeRentalsToolStripMenuItem
            // 
            this.activeRentalsToolStripMenuItem.BackColor = System.Drawing.Color.LightGray;
            this.activeRentalsToolStripMenuItem.Name = "activeRentalsToolStripMenuItem";
            this.activeRentalsToolStripMenuItem.Size = new System.Drawing.Size(116, 26);
            this.activeRentalsToolStripMenuItem.Text = "Active Rentals";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reservedRentalsToolStripMenuItem,
            this.activeRentalsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 50);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1296, 30);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // RentedCarsUcTigDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.label1);
            this.Name = "RentedCarsUcTigDisplay";
            this.Size = new System.Drawing.Size(1296, 726);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ToolStripMenuItem reservedRentalsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem activeRentalsToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
    }
}
