using System;                        
using System.Collections.Generic;   
using System.Drawing;              
using System.Windows.Forms;         
namespace rental
{
    public partial class frmAddCustomer : Form   
    {
        private Customer selected;           

        public frmAddCustomer()                 
        {
            InitializeComponent();               

            cmbClass.Items.Clear();             
            cmbClass.Items.AddRange(new object[] { "Regular", "VIP", "Corporate" }); 
            picLicense.SizeMode = PictureBoxSizeMode.Zoom;  
            dataGridView1.Columns.Clear();              
            dataGridView1.AutoGenerateColumns = true;    
            dataGridView1.ReadOnly = true;              
            dataGridView1.AllowUserToAddRows = false;   
            ConfigureCustomerTable();

            btnSave.Click += (s, e) => SaveCustomer();       
            btnDelete.Click += (s, e) => DeleteCustomer();   
            btnUpload.Click += (s, e) => UploadPicture();     
            btnRemove.Click += (s, e) => picLicense.Image = null;   
            dataGridView1.CellClick += (s, e) =>              
            {
                if (e.RowIndex >= 0)                         
                    ShowCustomer((Customer)dataGridView1.Rows[e.RowIndex].DataBoundItem);
            };

            RefreshTable();                    
        }

        private void SaveCustomer()
        {
            if (txtName.Text.Trim() == "" || txtLicenseNo.Text.Trim() == "")  
            {
                MessageBox.Show("Enter the name and license number.");
                return;                        
            }

            Customer c = selected ?? new Customer();  
            c.Name = txtName.Text;                     
            c.Email = txtEmail.Text;
            c.Address = txtAddress.Text;
            c.Phone = txtPhone.Text;
            c.EmergencyContact = txtEmergency.Text;
            c.BirthDate = dtpBirth.Value;
            c.AgeEligible = chkAge.Checked;
            c.LicenseNumber = txtLicenseNo.Text;
            c.IssueDate = dtpIssue.Value.ToShortDateString();    
            c.ExpiryDate = dtpExpiry.Value.ToShortDateString();
            c.State = txtState.Text;
            c.International = chkInternational.Checked;
            c.ValidLicense = chkValid.Checked;
            c.Classification = cmbClass.Text;
            c.LicensePicture = picLicense.Image;

            if (selected == null) Customer.All.Add(c);  
            RefreshTable();                             
            ClearFields();                             
            MessageBox.Show("Customer saved.");
        }

        private void ShowCustomer(Customer c)    
        {
            selected = c;
            txtName.Text = c.Name;
            txtEmail.Text = c.Email;
            txtAddress.Text = c.Address;
            txtPhone.Text = c.Phone;
            txtEmergency.Text = c.EmergencyContact;
            dtpBirth.Value = c.BirthDate;
            chkAge.Checked = c.AgeEligible;
            txtLicenseNo.Text = c.LicenseNumber;
            dtpIssue.Value = DateTime.Parse(c.IssueDate);     
            dtpExpiry.Value = DateTime.Parse(c.ExpiryDate);   
            txtState.Text = c.State;
            chkInternational.Checked = c.International;
            chkValid.Checked = c.ValidLicense;
            cmbClass.Text = c.Classification;
            picLicense.Image = c.LicensePicture;
        }

        private void DeleteCustomer()
        {
            if (selected == null)               
            {
                MessageBox.Show("Click a customer in the table first.");
                return;
            }

            Customer.All.Remove(selected);       
            RefreshTable();
            ClearFields();
        }

        private void UploadPicture()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())   
            {
                dialog.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp";  
                if (dialog.ShowDialog() == DialogResult.OK)        
                    picLicense.Image = Image.FromFile(dialog.FileName);
            }
        }

        private void RefreshTable()
        {
            dataGridView1.DataSource = null;                              
            dataGridView1.DataSource = new List<Customer>(Customer.All);  
            if (dataGridView1.Columns.Contains("LicensePicture"))
                dataGridView1.Columns["LicensePicture"].Visible = false;  
            ConfigureCustomerTable();
        }

        private void ConfigureCustomerTable()
        {
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(229, 234, 241);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 55, 109);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 70);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.DefaultCellStyle.Padding = new Padding(8, 3, 8, 3);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 55, 109);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
            dataGridView1.RowTemplate.Height = 34;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            SetCustomerColumnHeader("Name", "Customer name");
            SetCustomerColumnHeader("Email", "Email address");
            SetCustomerColumnHeader("Phone", "Phone number");
            SetCustomerColumnHeader("LicenseNumber", "Driver license");
            SetCustomerColumnHeader("Classification", "Customer type");
            SetCustomerColumnHeader("ValidLicense", "License valid");

            foreach (DataGridViewColumn column in dataGridView1.Columns)
                column.MinimumWidth = 90;
        }

        private void SetCustomerColumnHeader(string columnName, string headerText)
        {
            if (dataGridView1.Columns.Contains(columnName))
                dataGridView1.Columns[columnName].HeaderText = headerText;
        }

        private void ClearFields()
        {
            foreach (TextBox box in new[] { txtName, txtEmail, txtAddress, txtPhone,
                txtEmergency, txtLicenseNo, txtState })
                box.Clear();                  

            dtpBirth.Value = DateTime.Today;      
            dtpIssue.Value = DateTime.Today;
            dtpExpiry.Value = DateTime.Today;
            chkAge.Checked = chkInternational.Checked = chkValid.Checked = false;  
            cmbClass.SelectedIndex = -1;         
            picLicense.Image = null;             
            selected = null;                     
        }

      
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void frmAddCustomer_Load(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}