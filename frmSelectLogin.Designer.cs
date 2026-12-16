namespace rental
{
    partial class frmSelectLogin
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSelectLogin));
            this.btnloginadmin = new System.Windows.Forms.Button();
            this.btnloginagent = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnloginadmin
            // 
            this.btnloginadmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloginadmin.ForeColor = System.Drawing.Color.Black;
            this.btnloginadmin.Location = new System.Drawing.Point(371, 249);
            this.btnloginadmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnloginadmin.Name = "btnloginadmin";
            this.btnloginadmin.Size = new System.Drawing.Size(145, 57);
            this.btnloginadmin.TabIndex = 12;
            this.btnloginadmin.Text = "Login as Admin";
            this.btnloginadmin.UseVisualStyleBackColor = true;
            this.btnloginadmin.Click += new System.EventHandler(this.btnloginadmin_Click);
            // 
            // btnloginagent
            // 
            this.btnloginagent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloginagent.ForeColor = System.Drawing.Color.Black;
            this.btnloginagent.Location = new System.Drawing.Point(568, 249);
            this.btnloginagent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnloginagent.Name = "btnloginagent";
            this.btnloginagent.Size = new System.Drawing.Size(145, 57);
            this.btnloginagent.TabIndex = 13;
            this.btnloginagent.Text = "Login as Agent";
            this.btnloginagent.UseVisualStyleBackColor = true;
            this.btnloginagent.Click += new System.EventHandler(this.btnloginagent_Click);
            // 
            // frmSelectLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1067, 641);
            this.Controls.Add(this.btnloginagent);
            this.Controls.Add(this.btnloginadmin);
            this.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ForeColor = System.Drawing.Color.DimGray;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmSelectLogin";
            this.Text = "LogInAsAgent";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnloginadmin;
        private System.Windows.Forms.Button btnloginagent;
    }
}