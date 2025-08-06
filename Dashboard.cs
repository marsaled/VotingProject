using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using System.IO;

namespace VotingSystem
{
    public partial class Dashboard : Form
    {
        private string connectionString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Database=fingerprintvoting;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;SSL Mode=Require;Trust Server Certificate=true;";

        public Dashboard()
        {
            InitializeComponent();
            dateLabel.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadResults();
        }

        private void LoadResults()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    // Get total votes cast
                    int totalVotes = GetTotalVotes(connection);
                    totalVotesLabel.Text = $"Total Votes: {totalVotes}";

                    // Get total registered voters
                    int totalVoters = GetTotalVoters(connection);
                    totalVotersLabel.Text = $"Registered Voters: {totalVoters}";

                    // Calculate voting progress
                    double progress = totalVoters > 0 ? (double)totalVotes / totalVoters * 100 : 0;
                    progressBar.Value = (int)Math.Round(progress);
                    progressLabel.Text = $"{Math.Round(progress)}% Voters Who Have Voted";

                    // Load candidate results
                    LoadCandidateResults(connection, totalVotes);

                    // Load winner information
                    LoadWinner(connection);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading results: {ex.Message}", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetTotalVotes(NpgsqlConnection connection)
        {
            using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM vote", connection))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetTotalVoters(NpgsqlConnection connection)
        {
            using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM voter", connection))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void LoadCandidateResults(NpgsqlConnection connection, int totalVotes)
        {
            string query = @"
                SELECT 
                    c.name AS Name, 
                    c.course AS Course, 
                    c.photo AS Photo,
                    COUNT(v.voteId) AS Votes,
                    ROUND(COUNT(v.voteId) * 100.0 / @totalVotes, 1) AS Percentage
                FROM candidate c
                LEFT JOIN vote v ON c.referenceNo = v.candidateReferenceNo
                GROUP BY c.referenceNo, c.name, c.course, c.photo
                ORDER BY Votes DESC";

            using (var cmd = new NpgsqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@totalVotes", totalVotes);
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    DataTable resultsTable = new DataTable();
                    adapter.Fill(resultsTable);

                    // Configure DataGridView
                    resultsDataGridView.AutoGenerateColumns = false;
                    resultsDataGridView.DataSource = resultsTable;

                    // Clear existing columns
                    resultsDataGridView.Columns.Clear();

                    // Add photo column
                    DataGridViewImageColumn photoColumn = new DataGridViewImageColumn();
                    photoColumn.DataPropertyName = "Photo";
                    photoColumn.HeaderText = "PHOTO";
                    photoColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    photoColumn.Width = 100;
                    resultsDataGridView.Columns.Add(photoColumn);

                    // Add other columns
                    AddColumn("Name", "NAME", 200);
                    AddColumn("Course", "COURSE", 150);
                    AddColumn("Votes", "VOTE", 80);

                    // Add percentage column separately to set format
                    DataGridViewTextBoxColumn percentageColumn = new DataGridViewTextBoxColumn();
                    percentageColumn.DataPropertyName = "Percentage";
                    percentageColumn.HeaderText = "PERCENTAGE(%)";
                    percentageColumn.Width = 100;
                    percentageColumn.DefaultCellStyle.Format = "0.0'%'";
                    resultsDataGridView.Columns.Add(percentageColumn);
                }
            }
        }

        private void AddColumn(string dataProperty, string header, int width)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = dataProperty;
            column.HeaderText = header;
            column.Width = width;
            resultsDataGridView.Columns.Add(column);
        }

        private void LoadWinner(NpgsqlConnection connection)
        {
            string query = @"
                SELECT 
                    c.name, 
                    c.course, 
                    c.photo,
                    COUNT(v.voteId) AS votes
                FROM candidate c
                JOIN vote v ON c.referenceNo = v.candidateReferenceNo
                GROUP BY c.referenceNo, c.name, c.course, c.photo
                ORDER BY votes DESC
                LIMIT 1";

            using (var cmd = new NpgsqlCommand(query, connection))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        winnerNameLabel.Text = reader["name"].ToString();
                        winnerCourseLabel.Text = reader["course"].ToString();
                        winnerVotesLabel.Text = $"{reader["votes"]} Vote";

                        // Load winner photo
                        if (reader["photo"] != DBNull.Value)
                        {
                            byte[] photoData = (byte[])reader["photo"];
                            using (MemoryStream ms = new MemoryStream(photoData))
                            {
                                winnerPhotoBox.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            winnerPhotoBox.Image = CreatePlaceholderImage();
                        }
                    }
                    else
                    {
                        winnerNameLabel.Text = "No Winner Yet";
                        winnerCourseLabel.Text = "";
                        winnerVotesLabel.Text = "";
                        winnerPhotoBox.Image = CreatePlaceholderImage();
                    }
                }
            }
        }

        private Image CreatePlaceholderImage()
        {
            Bitmap bmp = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                g.DrawString("No Image", new Font("Arial", 8), Brushes.Black, 10, 40);
            }
            return bmp;
        }

        // Added dateLabel_Click event handler
        private void dateLabel_Click(object sender, EventArgs e)
        {
            // Refresh date display when clicked
            dateLabel.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        // Refresh button click handler
        private void button1_Click(object sender, EventArgs e)
        {
            LoadResults();
        }

        // Empty event handlers
        private void voteSummaryPanel_Paint(object sender, PaintEventArgs e) { }
        private void progressBar_Click(object sender, EventArgs e) { }
        private void totalVotersLabel_Click(object sender, EventArgs e) { }
        private void totalVotesLabel_Click(object sender, EventArgs e) { }
        private void progressLabel_Click(object sender, EventArgs e) { }
        private void candidateStatsPanel_Paint(object sender, PaintEventArgs e) { }
        private void winnerPhotoBox_Click(object sender, EventArgs e) { }
        private void winnerCourseLabel_Click(object sender, EventArgs e) { }
        private void winnerVotesLabel_Click(object sender, EventArgs e) { }
        private void winnerNameLabel_Click(object sender, EventArgs e) { }
        private void resultsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }
    }
}