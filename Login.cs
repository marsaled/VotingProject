using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace VotingSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            string connectionString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;Database=fingerprintvoting;SslMode=Require";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // Connection successful (you can display a green tick icon or silently pass)
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Connection failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void loginButton_Click_1(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("❌ Please enter both username/regno and password.", "Input Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!radioButton1.Checked && !voterRadioButton.Checked)
            {
                MessageBox.Show("⚠️ Please select your user type (Admin or Voter) before logging in.", "User Type Not Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Port=5432;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;Database=fingerprintvoting;SSL Mode=Require;Trust Server Certificate=true";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    if (radioButton1.Checked)
                    {
                        // Admin login
                        string adminQuery = "SELECT * FROM admin WHERE username = @username AND password = @password";
                        using (var adminCmd = new NpgsqlCommand(adminQuery, conn))
                        {
                            adminCmd.Parameters.AddWithValue("@username", username);
                            adminCmd.Parameters.AddWithValue("@password", password);

                            using (var reader = adminCmd.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    reader.Close();
                                    AdminDashboard adminDashboard = new AdminDashboard();
                                    adminDashboard.Show();
                                    this.Hide();
                                    return;
                                }
                            }
                        }

                        MessageBox.Show("❌ Invalid Admin username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (voterRadioButton.Checked)
                    {
                        // Voter login
                        string voterQuery = "SELECT * FROM voter WHERE regno = @regno AND password = @password";
                        using (var voterCmd = new NpgsqlCommand(voterQuery, conn))
                        {
                            voterCmd.Parameters.AddWithValue("@regno", username);
                            voterCmd.Parameters.AddWithValue("@password", password);

                            using (var reader = voterCmd.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    reader.Close();
                                    DateTime votingEndTime = new DateTime(2025, 7, 31, 17, 0, 0);
                                    VoterDashboard voterDashboard = new VoterDashboard(votingEndTime);
                                    voterDashboard.Show();
                                    this.Hide();
                                    return;
                                }
                            }
                        }

                        MessageBox.Show("❌ Invalid Voter regno or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Database connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void registrationLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Voter voterForm = new Voter();
            voterForm.Show();
            this.Hide();
        }

        private void usernameTextBox_TextChanged(object sender, EventArgs e)
        {
            // Optional: live validation or hints
        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {
            // Optional: hide/show password
        }

        private void usernameTextBox_TextChanged_1(object sender, EventArgs e) { }
        private void mainPanel_Paint(object sender, PaintEventArgs e) { }
        private void mainPanel_Paint_1(object sender, PaintEventArgs e) { }
        private void Admin_CheckedChanged(object sender, EventArgs e) { }
        private void voterRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
    }
}
