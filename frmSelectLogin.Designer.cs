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
            this.button1 = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnloginadmin
            // 
            this.btnloginadmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloginadmin.ForeColor = System.Drawing.Color.Black;
            this.btnloginadmin.Location = new System.Drawing.Point(278, 202);
            this.btnloginadmin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnloginadmin.Name = "btnloginadmin";
            this.btnloginadmin.Size = new System.Drawing.Size(109, 46);
            this.btnloginadmin.TabIndex = 12;
            this.btnloginadmin.Text = "Login as Admin";
            this.btnloginadmin.UseVisualStyleBackColor = true;
            this.btnloginadmin.Click += new System.EventHandler(this.btnloginadmin_Click);
            // 
            // btnloginagent
            // 
            this.btnloginagent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloginagent.ForeColor = System.Drawing.Color.Black;
            this.btnloginagent.Location = new System.Drawing.Point(426, 202);
            this.btnloginagent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnloginagent.Name = "btnloginagent";
            this.btnloginagent.Size = new System.Drawing.Size(109, 46);
            this.btnloginagent.TabIndex = 13;
            this.btnloginagent.Text = "Login as Agent";
            this.btnloginagent.UseVisualStyleBackColor = true;
            this.btnloginagent.Click += new System.EventHandler(this.btnloginagent_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(219, 594);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 39);
            this.button1.TabIndex = 14;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddUser.ForeColor = System.Drawing.Color.Black;
            this.btnAddUser.Location = new System.Drawing.Point(350, 363);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(109, 47);
            this.btnAddUser.TabIndex = 15;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // frmSelectLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 467);
            this.Controls.Add(this.btnAddUser);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnloginagent);
            this.Controls.Add(this.btnloginadmin);
            this.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ForeColor = System.Drawing.Color.DimGray;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmSelectLogin";
            this.Text = "LogInAsAgent";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnloginadmin;
        private System.Windows.Forms.Button btnloginagent;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnAddUser;
    }
}