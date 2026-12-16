using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace rental
{
    public partial class frmAddCustomer : Form
    {
        private int? selectedId;   
        private const int MinimumAge = 18;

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

            
            chkAge.AutoCheck = false;
            dtpBirth.ValueChanged += (s, e) => UpdateAgeEligibility();
            dtpBirth.Leave += (s, e) =>
            {
                if (!IsAgeEligible()) ShowMinorWarning();
            };
            UpdateAgeEligibility();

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


        

        private bool IsAgeEligible()
        {
            return dtpBirth.Value.Date <= DateTime.Today.AddYears(-MinimumAge);
        }

        private void UpdateAgeEligibility()
        {
            chkAge.Checked = IsAgeEligible();
        }

        private void ShowMinorWarning()
        {
            MessageBox.Show("This customer is not age eligible. They must be at least " +
                MinimumAge + " years old.", "Not Eligible",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            UpdateAgeEligibility();

            
            if (!IsAgeEligible())
            {
                ShowMinorWarning();
                return;
            }

            string sql = selectedId == null
                ? @"INSERT INTO customers
                      (FullName, Address, Email, Phone, DateOfBirth, CustomerType,
                       EmergencyPhone, AgeEligible, DriverLicense, IssueDate,
                       ExpiryDate, State, International, LicenseValid, LicensePicture)
                    VALUES
                      (@name, @address, @email, @phone, @dob, @type,
                       @emergency, @age, @license, @issue,
                       @expiry, @state, @intl, @valid, @picture)"
                : @"UPDATE customers SET
                      FullName=@name, Address=@address, Email=@email,
                      Phone=@phone, DateOfBirth=@dob, CustomerType=@type,
                      EmergencyPhone=@emergency, AgeEligible=@age,
                      DriverLicense=@license, IssueDate=@issue,
                      ExpiryDate=@expiry, State=@state,
                      International=@intl, LicenseValid=@valid,
                      LicensePicture=@picture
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
                    p.Add("@picture", MySqlDbType.LongBlob).Value =
                        (object)PictureToBytes() ?? DBNull.Value;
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

            UpdateAgeEligibility();
            chkInternational.Checked = Convert.ToBoolean(row["International"]);
            chkValid.Checked = Convert.ToBoolean(row["LicenseValid"]);
            cmbClass.SelectedIndex = cmbClass.FindStringExact(row["CustomerType"].ToString());
            LoadPicture(selectedId.Value);
        }

        
        private byte[] PictureToBytes()
        {
            if (picLicense.Image == null) return null;

            Image img = picLicense.Image;
            double scale = Math.Min(1.0, 800.0 / Math.Max(img.Width, img.Height));
            var size = new Size(Math.Max(1, (int)(img.Width * scale)),
                                Math.Max(1, (int)(img.Height * scale)));

            using (var copy = new Bitmap(img, size))
            using (var stream = new MemoryStream())
            {
                copy.Save(stream, ImageFormat.Jpeg);
                return stream.ToArray();
            }
        }

        private void LoadPicture(int customerId)
        {
            picLicense.Image = null;

            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                using (var cmd = new MySqlCommand(
                    "SELECT LicensePicture FROM customers WHERE CustomerId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", customerId);
                    conn.Open();

                    if (cmd.ExecuteScalar() is byte[] bytes && bytes.Length > 0)
                    {
                        using (var stream = new MemoryStream(bytes))
                        using (var temp = Image.FromStream(stream))
                            picLicense.Image = new Bitmap(temp);
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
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
                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    
                    using (var temp = Image.FromFile(dialog.FileName))
                        picLicense.Image = new Bitmap(temp);
                }
                catch (Exception ex) when (ex is OutOfMemoryException || ex is ArgumentException)
                {
                    MessageBox.Show("This picture can't be opened. Please choose a real JPG or PNG file.",
                        "Invalid picture", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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
