namespace rental
{
    partial class frmLoginAgent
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbAgentUser = new System.Windows.Forms.TextBox();
            this.tbAgentPass = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnloginAgent = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 342);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Password:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 293);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Username:";
            this.label2.Click += new System.EventHandler(this.label3_Click);
            // 
            // tbAgentUser
            // 
            this.tbAgentUser.Location = new System.Drawing.Point(100, 297);
            this.tbAgentUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbAgentUser.Name = "tbAgentUser";
            this.tbAgentUser.Size = new System.Drawing.Size(122, 20);
            this.tbAgentUser.TabIndex = 3;
            // 
            // tbAgentPass
            // 
            this.tbAgentPass.Location = new System.Drawing.Point(99, 342);
            this.tbAgentPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbAgentPass.Name = "tbAgentPass";
            this.tbAgentPass.Size = new System.Drawing.Size(122, 20);
            this.tbAgentPass.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 245);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(171, 26);
            this.label4.TabIndex = 2;
            this.label4.Text = "Login as Agent";
            this.label4.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnloginAgent
            // 
            this.btnloginAgent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloginAgent.Location = new System.Drawing.Point(126, 390);
            this.btnloginAgent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnloginAgent.Name = "btnloginAgent";
            this.btnloginAgent.Size = new System.Drawing.Size(92, 24);
            this.btnloginAgent.TabIndex = 5;
            this.btnloginAgent.Text = "Log in";
            this.btnloginAgent.UseVisualStyleBackColor = true;
            this.btnloginAgent.Click += new System.EventHandler(this.btnloginAgent_Click);
            // 
            // frmLoginAgent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::rental.Properties.Resources.outlander_phev_01;
            this.ClientSize = new System.Drawing.Size(771, 518);
            this.Controls.Add(this.btnloginAgent);
            this.Controls.Add(this.tbAgentPass);
            this.Controls.Add(this.tbAgentUser);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmLoginAgent";
            this.Text = "Login Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbAgentUser;
        private System.Windows.Forms.TextBox tbAgentPass;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnloginAgent;
    }
}

