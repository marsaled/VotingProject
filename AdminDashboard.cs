using System;
using System.Windows.Forms;
using Npgsql;

namespace VotingSystem
{
    public partial class AdminDashboard : Form
    {
        // Connection string
        private string connectionString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Database=fingerprintvoting;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;SSL Mode=Require;Trust Server Certificate=true;";

        public AdminDashboard()
        {
            InitializeComponent();
            LoadCounts(); // Load data immediately when form is created

            this.Load += new EventHandler(AdminDashboard_Load);

            LoadCounts(); // Load data immediately when form is crea

        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy hh:mm tt";

        }

        private void LoadCounts()
        {
            try
            {
                // Update the labels with counts from database
                // CORRECTED TABLE NAMES:
                votesCountLabel.Text = GetCountFromDB("SELECT COUNT(*) FROM vote;").ToString();
                votersCountLabel.Text = GetCountFromDB("SELECT COUNT(*) FROM voter;").ToString();
                candidatesCountLabel.Text = GetCountFromDB("SELECT COUNT(*) FROM candidate;").ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading counts: " + ex.Message);
            }
        }

        private int GetCountFromDB(string query)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // All your existing event handlers below (unchanged)
        private void label1_Click(object sender, EventArgs e) { }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void panel4_Paint(object sender, PaintEventArgs e) { }

        private void activityListView_SelectedIndexChanged(object sender, EventArgs e) { }

        private void dashboardButton_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show();
            this.Hide();
        }

        private void manageButton_Click(object sender, EventArgs e)
        {
            Manage manageForm = new Manage();
            manageForm.Show();
            this.Hide();
        }

        private void candidateRegButton_Click(object sender, EventArgs e)
        {
            Candidate candidateForm = new Candidate();
            candidateForm.Show();
            this.Hide();
        }

        private void voterRegButton_Click(object sender, EventArgs e)
        {
            Voter voterForm = new Voter();
            voterForm.Show();
            this.Hide();
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void votesCountLabel_Click(object sender, EventArgs e) { }

        private void votesCard_Paint(object sender, PaintEventArgs e) { }

        private void votesIconPicture_Click(object sender, EventArgs e) { }

        private void dashboardPanel_Paint(object sender, PaintEventArgs e) { }

        private void profilePicture_Click(object sender, EventArgs e) { }

        private void votersLabel_Click(object sender, EventArgs e) { }

        private void candidatesLabel_Click(object sender, EventArgs e) { }

        private void votingButton_Click(object sender, EventArgs e)
        {
            Voting votingForm = new Voting();
            votingForm.Show();
            this.Hide();
        }

        private void fingerPrintButton_Click(object sender, EventArgs e)
        {
            fingerPrint fingerPrintForm = new fingerPrint();
            fingerPrintForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime votingEndTime = new DateTime(2025, 7, 31, 17, 0, 0);
            VoterDashboard VoterDashboardForm = new VoterDashboard(votingEndTime);
            VoterDashboardForm.Show();
            this.Hide();
        }

        private void votesLabel_Click(object sender, EventArgs e) { }

        private void votersCountLabel_Click(object sender, EventArgs e) { }

        private void candidatesCountLabel_Click(object sender, EventArgs e) { }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void setTimeButton_Click(object sender, EventArgs e)
        {

            DateTime endTime = dateTimePicker1.Value;

            // Fungua form ya voter dashboard na tuma muda huu
            VoterDashboard voterForm = new VoterDashboard(endTime);
            voterForm.Show();
            this.Hide(); // Ficha form ya admin kama unataka
        }

      

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}