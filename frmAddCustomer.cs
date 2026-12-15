using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class frmAddCustomer : Form
    {
        private int? selectedId;   // null = new customer

        private const string ConnStr =
            "server=localhost;database=vehiclerentaldb;uid=root;pwd=;";

        public frmAddCustomer()
        {
            InitializeComponent();

            cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClass.Items.Clear();
            cmbClass.Items.AddRange(new object[] { "Individual", "Loyal", "Blacklisted" });
            picLicense.SizeMode = PictureBoxSizeMode.Zoom;

            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            btnSave.Click += (s, e) => SaveCustomer();
            btnDelete.Click += (s, e) => DeleteCustomer();
            btnUpload.Click += (s, e) => UploadPicture();
            btnRemove.Click += (s, e) => picLicense.Image = null;
            dataGridView1.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    ShowCustomer((DataRowView)dataGridView1.Rows[e.RowIndex].DataBoundItem);
            };

            Load += (s, e) => LoadCustomers();
        }

        private void SaveCustomer()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtLicenseNo.Text))
            {
                MessageBox.Show("Name, phone and license number are required.");
                return;
            }

            DateTime dob = dtpBirth.Value.Date;
            int age = DateTime.Today.Year - dob.Year;
            if (dob > DateTime.Today.AddYears(-age)) age--;
            chkAge.Checked = age >= 18;

            string sql = selectedId == null
                ? @"INSERT INTO customers
                      (FullName, Address, Email, Phone, DateOfBirth, CustomerType,
                       EmergencyPhone, AgeEligible, DriverLicense, IssueDate,
                       ExpiryDate, State, International, LicenseValid)
                    VALUES
                      (@name, @address, @email, @phone, @dob, @type,
                       @emergency, @age, @license, @issue,
                       @expiry, @state, @intl, @valid)"
                : @"UPDATE customers SET
                      FullName=@name, Address=@address, Email=@email,
                      Phone=@phone, DateOfBirth=@dob, CustomerType=@type,
                      EmergencyPhone=@emergency, AgeEligible=@age,
                      DriverLicense=@license, IssueDate=@issue,
                      ExpiryDate=@expiry, State=@state,
                      International=@intl, LicenseValid=@valid
                    WHERE CustomerId=@id";

            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    var p = cmd.Parameters;
                    p.AddWithValue("@name", txtName.Text.Trim());
                    p.AddWithValue("@address", txtAddress.Text.Trim());
                    p.AddWithValue("@email", txtEmail.Text.Trim());
                    p.AddWithValue("@phone", txtPhone.Text.Trim());
                    p.AddWithValue("@dob", dob);
                    p.AddWithValue("@type", cmbClass.Text == "" ? "Individual" : cmbClass.Text);
                    p.AddWithValue("@emergency", txtEmergency.Text.Trim());
                    p.AddWithValue("@age", chkAge.Checked);
                    p.AddWithValue("@license", txtLicenseNo.Text.Trim());
                    p.AddWithValue("@issue", dtpIssue.Value.Date);
                    p.AddWithValue("@expiry", dtpExpiry.Value.Date);
                    p.AddWithValue("@state", txtState.Text.Trim());
                    p.AddWithValue("@intl", chkInternational.Checked);
                    p.AddWithValue("@valid", chkValid.Checked);
                    if (selectedId != null) p.AddWithValue("@id", selectedId.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer saved!");
                LoadCustomers();
                ClearFields();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void LoadCustomers()
        {
            const string sql = @"SELECT
                    CustomerId, FullName, Email, Address, Phone, EmergencyPhone,
                    DateOfBirth, AgeEligible, DriverLicense, IssueDate, ExpiryDate,
                    State, International, LicenseValid, CustomerType
                FROM customers ORDER BY CustomerId DESC";

            try
            {
                var table = new DataTable();
                using (var adapter = new MySqlDataAdapter(sql, ConnStr))
                    adapter.Fill(table);

                dataGridView1.DataSource = table;
                dataGridView1.Columns["CustomerId"].Visible = false;
                dataGridView1.ClearSelection();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void ShowCustomer(DataRowView row)
        {
            selectedId = Convert.ToInt32(row["CustomerId"]);

            txtName.Text = row["FullName"].ToString();
            txtEmail.Text = row["Email"].ToString();
            txtAddress.Text = row["Address"].ToString();
            txtPhone.Text = row["Phone"].ToString();
            txtEmergency.Text = row["EmergencyPhone"].ToString();
            txtLicenseNo.Text = row["DriverLicense"].ToString();
            txtState.Text = row["State"].ToString();

            SetDate(dtpBirth, row["DateOfBirth"]);
            SetDate(dtpIssue, row["IssueDate"]);
            SetDate(dtpExpiry, row["ExpiryDate"]);

            chkAge.Checked = Convert.ToBoolean(row["AgeEligible"]);
            chkInternational.Checked = Convert.ToBoolean(row["International"]);
            chkValid.Checked = Convert.ToBoolean(row["LicenseValid"]);
            cmbClass.SelectedIndex = cmbClass.FindStringExact(row["CustomerType"].ToString());
            picLicense.Image = null;
        }

        private void SetDate(DateTimePicker picker, object value)
        {
            picker.Value = value == DBNull.Value ? DateTime.Today : Convert.ToDateTime(value);
        }

        private void DeleteCustomer()
        {
            if (selectedId == null)
            {
                MessageBox.Show("Click a customer in the table first.");
                return;
            }

            if (MessageBox.Show("Delete this customer?", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                using (var cmd = new MySqlCommand(
                    "DELETE FROM customers WHERE CustomerId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCustomers();
                ClearFields();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void UploadPicture()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp";
                if (dialog.ShowDialog() == DialogResult.OK)
                    picLicense.Image = Image.FromFile(dialog.FileName);
            }
        }

        private void ClearFields()
        {
            foreach (TextBox box in new[] { txtName, txtEmail, txtAddress, txtPhone,
                txtEmergency, txtLicenseNo, txtState })
                box.Clear();

            dtpBirth.Value = dtpIssue.Value = dtpExpiry.Value = DateTime.Today;
            chkAge.Checked = chkInternational.Checked = chkValid.Checked = false;
            cmbClass.SelectedIndex = -1;
            picLicense.Image = null;
            selectedId = null;
            dataGridView1.ClearSelection();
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