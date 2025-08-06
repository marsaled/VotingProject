using System;
using System.IO.Ports;
using System.Threading;
using System.Windows.Forms;
using Npgsql;
using System.Text;
using System.Text.RegularExpressions;

namespace VotingSystem
{
    public partial class Voter : Form
    {
        private int capturedFingerprintId = -1;
        private const string CONNECTION_STRING = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Port=5432;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;Database=fingerprintvoting;SSL Mode=Require;Trust Server Certificate=true;";
        private const string PORT_NAME = "COM3";
        private const int BAUD_RATE = 57600;

        // Persistent SerialPort instance
        private SerialPort _serialPort;
        private bool _isOperationInProgress = false;

        public Voter()
        {
            InitializeComponent();
            InitializeSerialPort();
        }

        private void InitializeSerialPort()
        {
            try
            {
                _serialPort = new SerialPort(PORT_NAME, BAUD_RATE)
                {
                    Encoding = Encoding.UTF8,
                    DataBits = 8,
                    Parity = Parity.None,
                    StopBits = StopBits.One,
                    Handshake = Handshake.None,
                    ReadTimeout = 5000,
                    WriteTimeout = 5000,
                    NewLine = "\n",
                    DtrEnable = true
                };

                UpdateFingerprintLabel("✅The fingerprint system is ready. Click 'Capture Print' to start.");
            }
            catch (Exception ex)
            {
                UpdateFingerprintLabel($"❌ Save error port: {ex.Message}");
            }
        }

        private void registrationButton_Click(object sender, EventArgs e)
        {
            RegisterVoter();
        }

        private void RegisterVoter()
        {
            if (!ValidateInputs())
                return;

            string regNo = regNoTextBox.Text.Trim();
            string name = nameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string phone = phoneTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            using (var connection = new NpgsqlConnection(CONNECTION_STRING))
            {
                try
                {
                    connection.Open();

                    if (CheckDuplicates(connection, email, regNo))
                        return;

                    InsertVoter(connection, regNo, name, email, phone, password);
                }
                catch (NpgsqlException ex)
                {
                    MessageBox.Show($"❌ Database error: {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Unexpected error: {ex.Message}", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInputs()
        {
            if (regNoTextBox == null || nameTextBox == null || emailTextBox == null ||
                phoneTextBox == null || passwordTextBox == null || confirmpassTextBox == null)
            {
                MessageBox.Show("❌Initial form error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string regNo = regNoTextBox.Text?.Trim() ?? "";
            string name = nameTextBox.Text?.Trim() ?? "";
            string email = emailTextBox.Text?.Trim() ?? "";
            string phone = phoneTextBox.Text?.Trim() ?? "";
            string password = passwordTextBox.Text ?? "";
            string confirmPassword = confirmpassTextBox.Text ?? "";

            if (string.IsNullOrEmpty(regNo) || string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("❌ Please fill in all required fields", "Verification error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("❌ Password does not match", "Verification error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (capturedFingerprintId == -1)
            {
                MessageBox.Show("⚠️Please capture the fingerprint before registering", "Fingerprint has not been captured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool CheckDuplicates(NpgsqlConnection connection, string email, string regNo)
        {
            try
            {
                // Check email
                string checkEmailQuery = "SELECT COUNT(*) FROM voter WHERE email = @Email";
                using (var checkCmd = new NpgsqlCommand(checkEmailQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@Email", email);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("❌ This email is already registered", "Email is already in use", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return true;
                    }
                }

                // Check registration number
                string checkRegNoQuery = "SELECT COUNT(*) FROM voter WHERE regno = @RegNo";
                using (var checkCmd = new NpgsqlCommand(checkRegNoQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@RegNo", regNo);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("❌ This registration number has already been used", "The registration number has already been used", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return true;
                    }
                }

                // Check fingerprint ID
                string checkFingerprintQuery = "SELECT COUNT(*) FROM voter WHERE fingerprint_id = @FingerprintId";
                using (var checkCmd = new NpgsqlCommand(checkFingerprintQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@FingerprintId", capturedFingerprintId);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("❌ This fingerprint has already been registered", "Fingerprint already registered", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error while checking the copy: {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
        }

        private void InsertVoter(NpgsqlConnection connection, string regNo, string name, string email, string phone, string password)
        {
            string insertQuery = @"INSERT INTO voter (RegNo, name, email, phone, fingerprint_id, password) 
                                   VALUES (@RegNo, @Name, @Email, @Phone, @FingerprintId, @Password)";

            using (var insertCmd = new NpgsqlCommand(insertQuery, connection))
            {
                insertCmd.Parameters.AddWithValue("@RegNo", regNo);
                insertCmd.Parameters.AddWithValue("@Name", name);
                insertCmd.Parameters.AddWithValue("@Email", email);
                insertCmd.Parameters.AddWithValue("@Phone", phone);
                insertCmd.Parameters.AddWithValue("@FingerprintId", capturedFingerprintId);
                insertCmd.Parameters.AddWithValue("@Password", password);

                if (insertCmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show($"✅ Registration completed! Voter Number: {regNo}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("❌ Registration failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void captureFingerprintButton_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress)
            {
                MessageBox.Show("⚠️ Another operation is in progress. Please wait a moment...", "Operation in progress", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _isOperationInProgress = true;
                CaptureFingerprint();
            }
            catch (Exception ex)
            {
                UpdateFingerprintLabel($"❌ Error: {ex.Message}");
                MessageBox.Show($"❌ Please select either Enroll or Verify option: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _isOperationInProgress = false;
            }
        }

        private void CaptureFingerprint()
        {
            if (!enrollRadioButton.Checked && !verifyRadioButton.Checked)
            {
                MessageBox.Show("⚠️ Please choose the option to Register or Verify", "Option Not Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _isOperationInProgress = false;
                return;
            }

            // Try to open port if not open
            if (!_serialPort.IsOpen)
            {
                try
                {
                    _serialPort.Open();
                    UpdateFingerprintLabel("⏳  Connecting to fingerprint device...");
                    Thread.Sleep(2000); // Allow ESP32 to initialize
                }
                catch (UnauthorizedAccessException)
                {
                    UpdateFingerprintLabel("❌  Port is blocked. Close other programs that have opened COM3");
                    MessageBox.Show("❌ Cannot open COM3. Close Arduino IDE or other programs using the port", "Port Closed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _isOperationInProgress = false;
                    return;
                }
                catch (Exception ex)
                {
                    UpdateFingerprintLabel($"❌ Error opening port: {ex.Message}");
                    MessageBox.Show($"❌ Error opening port: {ex.Message}", "Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _isOperationInProgress = false;
                    return;
                }
            }

            // Clear buffers
            _serialPort.DiscardInBuffer();
            _serialPort.DiscardOutBuffer();

            if (enrollRadioButton.Checked)
            {
                PerformEnrollment();
            }
            else if (verifyRadioButton.Checked)
            {
                PerformVerification();
            }
        }

        private void PerformEnrollment()
        {
            if (!int.TryParse(FingerPrintTextBox.Text.Trim(), out int idToEnroll))
            {
                MessageBox.Show("❌Please enter a valid registration number", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _isOperationInProgress = false;
                return;
            }

            UpdateFingerprintLabel("📷 Place your finger on the sensor...");

            try
            {
                _serialPort.WriteLine($"ENROLL {idToEnroll}");
                string response = ReadSerialResponse(30000);
                ProcessEnrollmentResponse(response, idToEnroll);
            }
            finally
            {
                _isOperationInProgress = false;
            }
        }

        private void PerformVerification()
        {
            UpdateFingerprintLabel("📷 Place your finger on the sensor for verification...");

            try
            {
                _serialPort.WriteLine("VERIFY");
                string response = ReadSerialResponse(20000);
                ProcessVerificationResponse(response);
            }
            finally
            {
                _isOperationInProgress = false;
            }
        }

        private string ReadSerialResponse(int timeoutMs)
        {
            StringBuilder response = new StringBuilder();
            DateTime startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                try
                {
                    if (_serialPort.BytesToRead > 0)
                    {
                        string chunk = _serialPort.ReadExisting();
                        response.Append(chunk);
                        UpdateFingerprintLabel($"📡 Receiving: {CleanResponse(chunk)}");

                        // Check if we have complete response
                        if (IsCompleteResponse(response.ToString()))
                            break;
                    }
                    else
                    {
                        Thread.Sleep(100);
                    }
                }
                catch (TimeoutException)
                {
                    // Continue waiting
                    Thread.Sleep(100);
                }
            }

            return CleanResponse(response.ToString());
        }

        private bool IsCompleteResponse(string response)
        {
            if (string.IsNullOrEmpty(response))
                return false;

            string upperResponse = response.ToUpper();
            return upperResponse.Contains("ENROLLED") ||
                   upperResponse.Contains("MATCHED") ||
                   upperResponse.Contains("ERROR") ||
                   upperResponse.Contains("FAILED") ||
                   upperResponse.Contains("FOUND");
        }

        private string CleanResponse(string response)
        {
            if (string.IsNullOrEmpty(response))
                return "";

            try
            {
                // Remove non-printable characters
                return Regex.Replace(response, @"[^\x20-\x7E]", " ").Trim();
            }
            catch
            {
                return response.Trim();
            }
        }

        private void ProcessEnrollmentResponse(string response, int idToEnroll)
        {
            if (string.IsNullOrEmpty(response))
            {
                UpdateFingerprintLabel("❌ No response from the device. Check the connection.");
                return;
            }

            string upperResponse = response.ToUpper();

            if (upperResponse.Contains("ENROLLED") || upperResponse.Contains("SUCCESS"))
            {
                capturedFingerprintId = idToEnroll;
                UpdateFingerprintLabel($"✅ Fingerprint has been fully registered! ID: {idToEnroll}");
            }
            else if (upperResponse.Contains("ALREADY") || upperResponse.Contains("EXISTS"))
            {
                UpdateFingerprintLabel("⚠️ This fingerprint is already registered!");
            }
            else if (upperResponse.Contains("ERROR") || upperResponse.Contains("FAILED"))
            {
                UpdateFingerprintLabel($"❌ Error in registration: {response}");
            }
            else
            {
                UpdateFingerprintLabel($"⚠️ Unexpected answer: {response}");
            }
        }

        private void ProcessVerificationResponse(string response)
        {
            if (string.IsNullOrEmpty(response))
            {
                UpdateFingerprintLabel("❌ No response from the device. Check the connection");
                return;
            }

            string upperResponse = response.ToUpper();

            if (upperResponse.Contains("MATCHED") && response.Contains(":"))
            {
                string[] parts = response.Split(':');
                if (parts.Length > 1 && int.TryParse(parts[1].Trim(), out int fingerprintId))
                {
                    capturedFingerprintId = fingerprintId;
                    FingerPrintTextBox.Text = fingerprintId.ToString();
                    UpdateFingerprintLabel($"✅ Fingerprint recognized! ID: {fingerprintId}");
                }
                else
                {
                    UpdateFingerprintLabel($"✅ Fingerprint recognized! Respond: {response}");
                }
            }
            else if (upperResponse.Contains("NO MATCH") || upperResponse.Contains("NOT FOUND"))
            {
                UpdateFingerprintLabel("❌ No matching fingerprint found");
            }
            else if (upperResponse.Contains("ERROR") || upperResponse.Contains("FAILED"))
            {
                UpdateFingerprintLabel($"❌ Verification error: {response}");
            }
            else
            {
                UpdateFingerprintLabel($"⚠️ Unexpected answer: {response}");
            }
        }

        private void UpdateFingerprintLabel(string text)
        {
            if (fingerprintLabel.InvokeRequired)
            {
                fingerprintLabel.Invoke(new Action(() => fingerprintLabel.Text = text));
            }
            else
            {
                fingerprintLabel.Text = text;
            }
        }

        private void ClearFields()
        {
            regNoTextBox.Clear();
            nameTextBox.Clear();
            emailTextBox.Clear();
            phoneTextBox.Clear();
            passwordTextBox.Clear();
            confirmpassTextBox.Clear();
            FingerPrintTextBox.Clear();
            capturedFingerprintId = -1;
            UpdateFingerprintLabel("✅ Ready for use");
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime votingEndTime = new DateTime(2025, 7, 31, 17, 0, 0);
            VoterDashboard voterDashboard = new VoterDashboard(votingEndTime);
            voterDashboard.Show();
            this.Hide();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            base.OnFormClosing(e);
        }

        // Auto-generated event handlers
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void passwordTextBox_TextChanged(object sender, EventArgs e) { }
        private void regNoTextBox_TextChanged(object sender, EventArgs e) { }
        private void Voter_Load(object sender, EventArgs e) { }
        private void Voter_Load_1(object sender, EventArgs e) { }
        private void securityGroupBox_Enter(object sender, EventArgs e) { }
        private void personalInfoGroupBox_Enter(object sender, EventArgs e) { }
        private void verifyRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void enrollRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void emailTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void statusLabel_Click(object sender, EventArgs e)
        {

        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }

        private void confirmpassTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void fingerprintLabel_Click(object sender, EventArgs e)
        {

        }
    }
}