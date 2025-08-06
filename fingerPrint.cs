using System;
using System.Data;
using System.IO.Ports;
using System.Windows.Forms;
using Npgsql;

namespace VotingSystem
{
    public partial class fingerPrint : Form
    {
        SerialPort serialPort;
        private bool isScanning = false;

        public fingerPrint()
        {
            InitializeComponent();

            // Initialize SerialPort
            serialPort = new SerialPort("COM3", 57600);
            serialPort.DataReceived += SerialPort_DataReceived;
            serialPort.ReadTimeout = 10000;

            try
            {
                if (!serialPort.IsOpen)
                    serialPort.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening serial port: " + ex.Message, "Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void fingerPrint_Load(object sender, EventArgs e)
        {
            UpdateStatusLabel("📱 Welcome to the voting system. Click 'Scan Finger' to begin.");
        }

        private void scanButton_Click(object sender, EventArgs e)
        {
            if (!serialPort.IsOpen)
            {
                MessageBox.Show("❌ Serial port is not connected, Please try again.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isScanning)
            {
                MessageBox.Show("⏳ The polling status is in progress. Please wait...", "Scanning in Progress", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                isScanning = true;
                UpdateStatusLabel("📷 Please wait... Scanning your fingerprint...");
                scanButton.Enabled = false;

                // Send verify command to ESP32
                serialPort.WriteLine("VERIFY");
            }
            catch (Exception ex)
            {
                isScanning = false;
                scanButton.Enabled = true;
                MessageBox.Show("❌ Problem communicating with the device: " + ex.Message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatusLabel("❌ An error has occurred, Please try again");
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string response = serialPort.ReadLine().Trim();

                // Use Invoke to update UI from background thread
                Invoke(new Action(() =>
                {
                    ProcessFingerprintResponse(response);
                }));
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    isScanning = false;
                    scanButton.Enabled = true;
                    MessageBox.Show("❌ Error reading from fingerprint scanner: " + ex.Message, "Scanner Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateStatusLabel("❌ Read error, Please try again.");
                }));
            }
        }

        private void ProcessFingerprintResponse(string response)
        {
            isScanning = false;
            scanButton.Enabled = true;

            if (response.StartsWith("MATCHED:"))
            {
                string fullResponse = response.Substring(8).Trim();
                // FIX: Extract only the numeric ID from the response
                string fingerprintId = ExtractNumericId(fullResponse);

                UpdateStatusLabel("✅ Fingerprint recognized, Verifying registration...");
                CheckVoterRegistration(fingerprintId);
            }
            else if (response.Contains("NO MATCH") || response.Contains("NOT FOUND"))
            {
                UpdateStatusLabel("❌ Fingerprint not recognized, Please try again.");
                MessageBox.Show("❌ Your fingerprint is not recognized by the device.\n\nPlease:\n1. Please try again by placing your finger properly.\n2.Make sure your finger is clean.\n3. Contact the administrator",
                    "Fingerprint not recognized.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                UpdateStatusLabel("⚠️Unrecognized response from the device.");
                MessageBox.Show("⚠️ Unrecognized response from the ESP32.: " + response, "Communication Issue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // NEW METHOD: Extract only the numeric ID from scanner response
        private string ExtractNumericId(string input)
        {
            // Split the input by space and take first part
            string[] parts = input.Split(' ');
            if (parts.Length > 0)
            {
                // Extract numbers from the first part
                string numericPart = string.Empty;
                foreach (char c in parts[0])
                {
                    if (char.IsDigit(c))
                    {
                        numericPart += c;
                    }
                }
                return numericPart;
            }
            return input;
        }

        private void CheckVoterRegistration(string fingerprintId)
        {
            string connString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Port=5432;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;Database=fingerprintvoting;SSL Mode=Require;Trust Server Certificate=true;";

            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Try to parse fingerprintId as integer
                    int fingerprintIdInt;
                    if (!int.TryParse(fingerprintId, out fingerprintIdInt))
                    {
                        // Try as string in case your database stores it as text
                        CheckVoterByStringId(conn, fingerprintId);
                        return;
                    }

                    // Check if voter has already voted first
                    string voteCheckQuery = "SELECT COUNT(*) FROM vote WHERE voterRegNo = (SELECT RegNo FROM voter WHERE fingerprint_id = @fingerprintId)";
                    using (var voteCheckCmd = new NpgsqlCommand(voteCheckQuery, conn))
                    {
                        voteCheckCmd.Parameters.AddWithValue("fingerprintId", fingerprintIdInt);
                        int voteCount = Convert.ToInt32(voteCheckCmd.ExecuteScalar());

                        if (voteCount > 0)
                        {
                            UpdateStatusLabel("⚠️ You have already voted.!");
                            MessageBox.Show("⚠️You have already voted! Each voter is allowed to vote only once.",
                                "You have already voted.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Check using integer ID
                    string query = "SELECT RegNo, name, email, phone FROM voter WHERE fingerprint_id = @fingerprintId";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("fingerprintId", fingerprintIdInt);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string regNo = reader["RegNo"].ToString();
                                string name = reader["name"].ToString();
                                string email = reader["email"].ToString();
                                string phone = reader["phone"].ToString();

                                UpdateStatusLabel("✅ Identified. Opening the voting page...");

                                MessageBox.Show($"Welcome {name}!\nReg No: {regNo}\nEmail: {email}\nPhone: {phone}",
                                    "Identified.!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // MODIFIED: Pass voter details to voting form
                                OpenVotingForm(regNo, name, email, phone);
                            }
                            else
                            {
                                UpdateStatusLabel("❌ Fingerprint not registered.");
                                MessageBox.Show($"❌ Fingerprint with ID {fingerprintIdInt} is not registered in the election system.\n\nPlease register first before voting.",
                                    "You are not registered.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    UpdateStatusLabel("❌Database error.");
                    MessageBox.Show("❌ Database error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CheckVoterByStringId(NpgsqlConnection conn, string fingerprintId)
        {
            try
            {
                // Check if voter has already voted first
                string voteCheckQuery = "SELECT COUNT(*) FROM vote WHERE voterRegNo = (SELECT RegNo FROM voter WHERE CAST(fingerprint_id AS TEXT) = @fingerprintId)";
                using (var voteCheckCmd = new NpgsqlCommand(voteCheckQuery, conn))
                {
                    voteCheckCmd.Parameters.AddWithValue("fingerprintId", fingerprintId);
                    int voteCount = Convert.ToInt32(voteCheckCmd.ExecuteScalar());

                    if (voteCount > 0)
                    {
                        UpdateStatusLabel("⚠️ You have already voted!");
                        MessageBox.Show("⚠️ You have already voted!\n\nEach voter can vote only once.",
                            "You have already voted.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // In case fingerprint_id is stored as text/varchar
                string query = "SELECT RegNo, name, email, phone FROM voter WHERE CAST(fingerprint_id AS TEXT) = @fingerprintId";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("fingerprintId", fingerprintId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string regNo = reader["RegNo"].ToString();
                            string name = reader["name"].ToString();
                            string email = reader["email"].ToString();
                            string phone = reader["phone"].ToString();

                            UpdateStatusLabel("✅ Identified. Opening the voting page....");

                            MessageBox.Show($"Welcome {name}!\nReg No: {regNo}\nEmail: {email}\nPhone: {phone}",
                                "Identified.!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // MODIFIED: Pass voter details to voting form
                            OpenVotingForm(regNo, name, email, phone);
                        }
                        else
                        {
                            UpdateStatusLabel("❌ Fingerprint not registered..");
                            MessageBox.Show($"❌ Fingerprint with ID '{fingerprintId}' is not registered in the election system.\n\nPlease register first before voting.",
                                "You are not registered.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateStatusLabel("❌ Database error..");
                MessageBox.Show("❌ Database error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // MODIFIED: Updated to pass all voter details
        private void OpenVotingForm(string voterRegNo, string voterName, string voterEmail, string voterPhone)
        {
            try
            {
                // Create and show the Voting form with voter details
                Voting votingForm = new Voting(voterRegNo, voterName, voterEmail, voterPhone);

                // Hide current form and show voting form
                this.Hide();
                votingForm.ShowDialog();

                // When voting form closes, show this form again
                this.Show();
                UpdateStatusLabel("📱The election has ended. Click 'Scan Finger' for the next voter.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error opening voting form: " + ex.Message, "Form Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatusLabel("❌ Error opening the voting page.");
            }
        }

        private void UpdateStatusLabel(string message)
        {
            if (this.Controls.ContainsKey("statusLabel"))
            {
                ((Label)this.Controls["statusLabel"]).Text = message;
            }
        }

        // Event handlers
        private void headerLabel_Click(object sender, EventArgs e) { }
        private void mainPanel_Paint(object sender, PaintEventArgs e) { }
        private void fingerprintIconPictureBox_Click(object sender, EventArgs e) { scanButton_Click(sender, e); }
        private void fingerprintPictureBox_Click(object sender, EventArgs e) { scanButton_Click(sender, e); }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error closing serial port: " + ex.Message);
            }
            base.OnFormClosing(e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime votingEndTime = new DateTime(2025, 7, 31, 17, 0, 0);
            VoterDashboard voterDashboard = new VoterDashboard(votingEndTime);
            voterDashboard.Show();
            this.Hide();
        }
    }
}