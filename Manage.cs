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
    public partial class Manage : Form
    {
        private string connectionString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Database=fingerprintvoting;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;SSL Mode=Require;Trust Server Certificate=true;";

        public Manage()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Set up the form
            this.Load += Manage_Load;

            // Update date label
            UpdateDateLabel();

            // Set up timer for auto-refresh (optional)
            Timer refreshTimer = new Timer();
            refreshTimer.Interval = 60000; // 1 minute
            refreshTimer.Tick += (s, e) => UpdateDateLabel();
            refreshTimer.Start();
        }

        private void Manage_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadVoterData();
        }

        private void SetupDataGridView()
        {
            // Clear existing columns
            usersDataGridView.Columns.Clear();
            usersDataGridView.AutoGenerateColumns = false;

            // Add columns
            usersDataGridView.Columns.Add("RegNo", "REG NO");
            usersDataGridView.Columns.Add("Name", "NAME");
            usersDataGridView.Columns.Add("Email", "EMAIL");
            usersDataGridView.Columns.Add("Phone", "PHONE");
            usersDataGridView.Columns.Add("Password", "PASSWORD");

            // Add Edit button column
            DataGridViewButtonColumn editColumn = new DataGridViewButtonColumn();
            editColumn.Name = "Edit";
            editColumn.HeaderText = "EDIT";
            editColumn.Text = "Edit";
            editColumn.UseColumnTextForButtonValue = true;
            usersDataGridView.Columns.Add(editColumn);

            // Add Delete button column
            DataGridViewButtonColumn deleteColumn = new DataGridViewButtonColumn();
            deleteColumn.Name = "Delete";
            deleteColumn.HeaderText = "DELETE";
            deleteColumn.Text = "Delete";
            deleteColumn.UseColumnTextForButtonValue = true;
            usersDataGridView.Columns.Add(deleteColumn);

            // Set column widths
            usersDataGridView.Columns["RegNo"].Width = 100;
            usersDataGridView.Columns["Name"].Width = 150;
            usersDataGridView.Columns["Email"].Width = 200;
            usersDataGridView.Columns["Phone"].Width = 120;
            usersDataGridView.Columns["Password"].Width = 100;
            usersDataGridView.Columns["Edit"].Width = 80;
            usersDataGridView.Columns["Delete"].Width = 80;

            // Set grid properties
            usersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usersDataGridView.MultiSelect = false;
            usersDataGridView.AllowUserToAddRows = false;
            usersDataGridView.ReadOnly = true;
        }

        private void LoadVoterData(string searchTerm = "")
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    string query;
                    NpgsqlCommand command;

                    if (string.IsNullOrEmpty(searchTerm))
                    {
                        // Load all data
                        query = "SELECT regno, name, email, phone, password FROM voter ORDER BY name";
                        command = new NpgsqlCommand(query, connection);
                    }
                    else
                    {
                        // Search with parameter
                        query = "SELECT regno, name, email, phone, password FROM voter WHERE " +
                               "name ILIKE @search OR regno ILIKE @search OR email ILIKE @search OR phone LIKE @search " +
                               "ORDER BY name";
                        command = new NpgsqlCommand(query, connection);
                        command.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    }

                    using (command)
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            usersDataGridView.Rows.Clear();

                            while (reader.Read())
                            {
                                string password = reader["password"].ToString();
                                string maskedPassword = new string('*', password.Length);

                                usersDataGridView.Rows.Add(
                                    reader["regno"].ToString(),
                                    reader["name"].ToString(),
                                    reader["email"].ToString(),
                                    reader["phone"].ToString(),
                                    maskedPassword
                                );
                            }
                        }
                    }
                }

                // Update status
                UpdateStatusLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading voter data: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatusLabel()
        {
            // If you have a status label, update it with record count
            if (usersDataGridView.Rows.Count > 0)
            {
                this.Text = $"Manage Voters - {usersDataGridView.Rows.Count} records";
            }
            else
            {
                this.Text = "Manage Voters - No records found";
            }
        }

        private void UpdateDateLabel()
        {
            if (dateLabel != null)
            {
                dateLabel.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy - HH:mm:ss");
            }
        }

        private void addUserButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Navigate to Voter form
                Voter voterForm = new Voter();
                voterForm.ShowDialog();

                // Refresh data after adding user
                LoadVoterData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening voter form: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string searchTerm = searchTextBox.Text.Trim();
            LoadVoterData(searchTerm);
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            // Real-time search as user types
            string searchTerm = searchTextBox.Text.Trim();
            if (searchTerm.Length >= 2 || searchTerm.Length == 0)
            {
                LoadVoterData(searchTerm);
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            // Clear search and reload all data
            searchTextBox.Clear();
            LoadVoterData();
            MessageBox.Show("Data refreshed successfully!", "Refresh",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt";
                saveFileDialog.Title = "Export Voter Data";
                saveFileDialog.FileName = $"VoterData_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToFile(saveFileDialog.FileName);
                    MessageBox.Show($"Data exported successfully to {saveFileDialog.FileName}", "Export Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToFile(string filename)
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT regno, name, email, phone, password FROM voter ORDER BY name";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            using (StreamWriter writer = new StreamWriter(filename))
                            {
                                // Write header
                                writer.WriteLine("REG NO,NAME,EMAIL,PHONE,PASSWORD");

                                // Write data with masked passwords
                                while (reader.Read())
                                {
                                    string password = reader["password"].ToString();
                                    string maskedPassword = new string('*', password.Length);

                                    string line = string.Join(",",
                                        reader["regno"].ToString(),
                                        reader["name"].ToString(),
                                        reader["email"].ToString(),
                                        reader["phone"].ToString(),
                                        maskedPassword
                                    );
                                    writer.WriteLine(line);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during export: {ex.Message}");
            }
        }

        private void usersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string regNo = usersDataGridView.Rows[e.RowIndex].Cells["RegNo"].Value?.ToString();

                if (e.ColumnIndex == usersDataGridView.Columns["Edit"].Index)
                {
                    EditVoter(regNo);
                }
                else if (e.ColumnIndex == usersDataGridView.Columns["Delete"].Index)
                {
                    DeleteVoter(regNo);
                }
            }
        }

        private void EditVoter(string regNo)
        {
            try
            {
                // You can create an EditVoter form or pass the regNo to Voter form for editing
                // For now, let's show the voter data in a message box
                var row = usersDataGridView.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(r => r.Cells["RegNo"].Value?.ToString() == regNo);

                if (row != null)
                {
                    string voterInfo = $"Registration No: {row.Cells["RegNo"].Value}\n" +
                                    $"Name: {row.Cells["Name"].Value}\n" +
                                    $"Email: {row.Cells["Email"].Value}\n" +
                                    $"Phone: {row.Cells["Phone"].Value}";

                    MessageBox.Show($"Edit Voter:\n\n{voterInfo}\n\nOpen Voter form to edit this record.",
                        "Edit Voter", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open Voter form for editing
                    Voter voterForm = new Voter();
                    // You can pass the regNo to the constructor or set a property
                    voterForm.ShowDialog();

                    // Refresh after editing
                    LoadVoterData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing voter: {ex.Message}", "Edit Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetVoterName(string regNo)
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT name FROM voter WHERE regno = @regNo";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@regNo", regNo);
                        var result = command.ExecuteScalar();
                        return result?.ToString() ?? "";
                    }
                }
            }
            catch
            {
                return "";
            }
        }

        // Also update the CellContentClick event handler to ensure proper handling


        private void DeleteVoter(string regNo)
        {
            try
            {
                // Check if regNo is valid
                if (string.IsNullOrEmpty(regNo))
                {
                    MessageBox.Show("Invalid registration number.", "Delete Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Get voter name for confirmation dialog
                string voterName = GetVoterName(regNo);
                string confirmMessage = string.IsNullOrEmpty(voterName)
                    ? $"Are you sure you want to delete voter with Registration No: {regNo}?"
                    : $"Are you sure you want to delete voter:\n\nName: {voterName}\nRegistration No: {regNo}?";

                var result = MessageBox.Show(confirmMessage, "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (var connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();

                        // Use parameterized query with @ syntax (more standard)
                        string query = "DELETE FROM voter WHERE regno = @regNo";

                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            // Add parameter properly
                            command.Parameters.AddWithValue("@regNo", regNo);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"Voter '{voterName}' deleted successfully!", "Delete Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Refresh the grid
                                LoadVoterData();

                                // Clear search if any
                                if (searchTextBox != null)
                                {
                                    searchTextBox.Clear();
                                }
                            }
                            else
                            {
                                MessageBox.Show("No voter found with that registration number.", "Delete Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Database error while deleting voter: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting voter: {ex.Message}", "Delete Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Empty event handlers for other controls
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Implementation if needed
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Implementation if needed
        }

        private void searchPanel_Paint(object sender, PaintEventArgs e)
        {
            // Implementation if needed
        }

        private void actionsPanel_Paint(object sender, PaintEventArgs e)
        {
            // Implementation if needed
        }

        private void headerLabel_Click(object sender, EventArgs e)
        {
            // Implementation if needed
        }

        private void dateLabel_Click(object sender, EventArgs e)
        {
            UpdateDateLabel();
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sdfButton_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }
    }
}