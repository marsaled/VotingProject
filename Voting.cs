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
    public partial class Voting : Form
    {
        private string connectionString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;Database=fingerprintvoting;Username=neondb_owner;Password=npg_cAYaLME9ip3Q;SSL Mode=Require;Trust Server Certificate=true;";

        private string selectedCandidateRefNo = "";
        // MODIFIED: Enhanced voter information storage
        private string currentVoterRegNo = "";
        private string currentVoterName = "";
        private string currentVoterEmail = "";
        private string currentVoterPhone = "";

        // REMOVED DUPLICATE CONTROL DECLARATIONS
        // All controls are now declared in the Designer.cs file only
        private DataGridView candidatesDataGridView;
        private Label voterInfoLabel; // NEW: Label to display voter information

        // NEW: Hover preview panel and controls
        private Panel hoverPreviewPanel;
        private PictureBox hoverPhotoPictureBox;
        private Label hoverNameLabel;
        private Label hoverCourseLabel;
        private Label hoverRefNoLabel;
        private Timer hoverTimer;
        private Point lastMousePosition;
        private bool isHoverPanelVisible = false;

        public Voting()
        {
            InitializeComponent();
            SetupAdditionalControls();
            SetupHoverPreview(); // NEW: Setup hover preview
            LoadCandidates();
        }

        // MODIFIED: Enhanced constructor to accept all voter details
        public Voting(string voterRegNo, string voterName, string voterEmail, string voterPhone)
        {
            InitializeComponent();
            currentVoterRegNo = voterRegNo;
            currentVoterName = voterName;
            currentVoterEmail = voterEmail;
            currentVoterPhone = voterPhone;
            SetupAdditionalControls();
            SetupHoverPreview(); // NEW: Setup hover preview
            LoadCandidates();
            UpdateVoterInfoDisplay(); // NEW: Display voter information
        }

        // Legacy constructor for backward compatibility
        public Voting(string voterRegNo)
        {
            InitializeComponent();
            currentVoterRegNo = voterRegNo;
            SetupAdditionalControls();
            SetupHoverPreview(); // NEW: Setup hover preview
            LoadCandidates();
        }

        // NEW: Setup hover preview panel
        private void SetupHoverPreview()
        {
            // Create hover preview panel
            hoverPreviewPanel = new Panel();
            hoverPreviewPanel.Size = new Size(350, 280);
            hoverPreviewPanel.BackColor = Color.White;
            hoverPreviewPanel.BorderStyle = BorderStyle.FixedSingle;
            hoverPreviewPanel.Visible = false;
            hoverPreviewPanel.BringToFront();

            // Create shadow effect
            hoverPreviewPanel.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, hoverPreviewPanel.ClientRectangle,
                    Color.Gray, 2, ButtonBorderStyle.Solid,
                    Color.Gray, 2, ButtonBorderStyle.Solid,
                    Color.Gray, 2, ButtonBorderStyle.Solid,
                    Color.Gray, 2, ButtonBorderStyle.Solid);
            };

            // Photo display
            hoverPhotoPictureBox = new PictureBox();
            hoverPhotoPictureBox.Location = new Point(10, 10);
            hoverPhotoPictureBox.Size = new Size(120, 120);
            hoverPhotoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            hoverPhotoPictureBox.BorderStyle = BorderStyle.FixedSingle;
            hoverPhotoPictureBox.BackColor = Color.LightGray;
            hoverPreviewPanel.Controls.Add(hoverPhotoPictureBox);

            // Name label
            hoverNameLabel = new Label();
            hoverNameLabel.Location = new Point(140, 15);
            hoverNameLabel.Size = new Size(200, 30);
            hoverNameLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            hoverNameLabel.ForeColor = Color.DarkBlue;
            hoverNameLabel.Text = "Candidate Name";
            hoverPreviewPanel.Controls.Add(hoverNameLabel);

            // Course label
            hoverCourseLabel = new Label();
            hoverCourseLabel.Location = new Point(140, 50);
            hoverCourseLabel.Size = new Size(200, 25);
            hoverCourseLabel.Font = new Font("Arial", 11, FontStyle.Regular);
            hoverCourseLabel.ForeColor = Color.DarkGreen;
            hoverCourseLabel.Text = "Course";
            hoverPreviewPanel.Controls.Add(hoverCourseLabel);

            // Reference number label
            hoverRefNoLabel = new Label();
            hoverRefNoLabel.Location = new Point(140, 80);
            hoverRefNoLabel.Size = new Size(200, 25);
            hoverRefNoLabel.Font = new Font("Arial", 10, FontStyle.Regular);
            hoverRefNoLabel.ForeColor = Color.Gray;
            hoverRefNoLabel.Text = "Ref No: ";
            hoverPreviewPanel.Controls.Add(hoverRefNoLabel);

            // Additional info label
            Label infoLabel = new Label();
            infoLabel.Location = new Point(10, 140);
            infoLabel.Size = new Size(330, 60);
            infoLabel.Font = new Font("Arial", 9, FontStyle.Italic);
            infoLabel.ForeColor = Color.DarkSlateBlue;
            infoLabel.Text = "📍 Hover over candidates to see enlarged details\n🖱️ Click 'Select' to choose this candidate\n✅ Then click 'VOTE NOW' to cast your vote";
            infoLabel.TextAlign = ContentAlignment.TopLeft;
            hoverPreviewPanel.Controls.Add(infoLabel);

            // Close button
            Button closeButton = new Button();
            closeButton.Location = new Point(290, 210);
            closeButton.Size = new Size(50, 25);
            closeButton.Text = "Close";
            closeButton.Font = new Font("Arial", 8);
            closeButton.Click += (s, e) => HideHoverPreview();
            hoverPreviewPanel.Controls.Add(closeButton);

            // Add to main form
            this.Controls.Add(hoverPreviewPanel);

            // Setup hover timer
            hoverTimer = new Timer();
            hoverTimer.Interval = 500; // 500ms delay before showing
            hoverTimer.Tick += HoverTimer_Tick;
        }

        private void SetupAdditionalControls()
        {
            // NEW: Create voter information display label
            voterInfoLabel = new Label();
            voterInfoLabel.Location = new Point(50, 30);
            voterInfoLabel.Size = new Size(800, 40);
            voterInfoLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            voterInfoLabel.ForeColor = Color.DarkGreen;
            voterInfoLabel.BackColor = Color.LightGreen;
            voterInfoLabel.BorderStyle = BorderStyle.FixedSingle;
            voterInfoLabel.TextAlign = ContentAlignment.MiddleLeft;
            voterInfoLabel.Padding = new Padding(10);
            voterInfoLabel.Text = "Select the candidate of your choice by clicking the SELECT button, then confirm your vote.";



            // Add to content panel
            contentPanel.Controls.Add(voterInfoLabel);

            // Create the candidates DataGridView (not in designer)
            candidatesDataGridView = new DataGridView();
            candidatesDataGridView.Location = new Point(50, 80); // Adjusted to accommodate voter info label
            candidatesDataGridView.Size = new Size(1000, 600); // Kuongeza width na height
            candidatesDataGridView.BackgroundColor = Color.White;
            candidatesDataGridView.BorderStyle = BorderStyle.None;
            candidatesDataGridView.AllowUserToAddRows = false;
            candidatesDataGridView.AllowUserToDeleteRows = false;
            candidatesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            candidatesDataGridView.MultiSelect = false;
            candidatesDataGridView.ReadOnly = true;
            candidatesDataGridView.CellContentClick += candidatesDataGridView_CellContentClick;
            candidatesDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            candidatesDataGridView.DefaultCellStyle.ForeColor = Color.Black;
            candidatesDataGridView.DefaultCellStyle.BackColor = Color.White;

            // NEW: Add hover events to DataGridView
            candidatesDataGridView.CellMouseEnter += CandidatesDataGridView_CellMouseEnter;
            candidatesDataGridView.CellMouseLeave += CandidatesDataGridView_CellMouseLeave;
            candidatesDataGridView.MouseMove += CandidatesDataGridView_MouseMove;
            candidatesDataGridView.MouseLeave += CandidatesDataGridView_MouseLeave;

            // Add to content panel
            contentPanel.Controls.Add(candidatesDataGridView);

            // Configure existing controls from designer
            this.Text = "Voting System";
            this.Size = new Size(1459, 835);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Hide the usersDataGridView initially (it's for admin use)
            usersDataGridView.Visible = false;
        }

        // NEW: Hover event handlers
        private void CandidatesDataGridView_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                hoverTimer.Stop();
                lastMousePosition = Cursor.Position;
                hoverTimer.Start();
            }
        }

        private void CandidatesDataGridView_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            hoverTimer.Stop();
        }

        private void CandidatesDataGridView_MouseMove(object sender, MouseEventArgs e)
        {
            lastMousePosition = this.PointToScreen(e.Location);
        }

        private void CandidatesDataGridView_MouseLeave(object sender, EventArgs e)
        {
            hoverTimer.Stop();
            HideHoverPreview();
        }

        private void HoverTimer_Tick(object sender, EventArgs e)
        {
            hoverTimer.Stop();
            ShowHoverPreview();
        }

        private void ShowHoverPreview()
        {
            // Get the row under mouse cursor
            Point mousePos = candidatesDataGridView.PointToClient(Cursor.Position);
            DataGridView.HitTestInfo hitTest = candidatesDataGridView.HitTest(mousePos.X, mousePos.Y);

            if (hitTest.RowIndex >= 0 && hitTest.RowIndex < candidatesDataGridView.Rows.Count)
            {
                DataGridViewRow row = candidatesDataGridView.Rows[hitTest.RowIndex];

                // Update hover preview content
                string name = row.Cells["name"].Value?.ToString() ?? "Unknown";
                string course = row.Cells["course"].Value?.ToString() ?? "Unknown";
                string refNo = row.Cells["ReferenceNo"].Value?.ToString() ?? "Unknown";

                hoverNameLabel.Text = name;
                hoverCourseLabel.Text = $"Course: {course}";
                hoverRefNoLabel.Text = $"Ref No: {refNo}";

                // Handle photo display
                if (row.Cells["photo"].Value != null && row.Cells["photo"].Value != DBNull.Value)
                {
                    try
                    {
                        byte[] photoData = (byte[])row.Cells["photo"].Value;
                        using (MemoryStream ms = new MemoryStream(photoData))
                        {
                            hoverPhotoPictureBox.Image = Image.FromStream(ms);
                        }
                    }
                    catch
                    {
                        hoverPhotoPictureBox.Image = CreatePlaceholderImage();
                    }
                }
                else
                {
                    hoverPhotoPictureBox.Image = CreatePlaceholderImage();
                }

                // Position the hover panel near the cursor but keep it on screen
                Point screenPos = lastMousePosition;
                int x = screenPos.X + 20;
                int y = screenPos.Y - 100;

                // Keep panel within screen bounds
                if (x + hoverPreviewPanel.Width > Screen.PrimaryScreen.Bounds.Width)
                    x = screenPos.X - hoverPreviewPanel.Width - 20;
                if (y < 0)
                    y = screenPos.Y + 20;
                if (y + hoverPreviewPanel.Height > Screen.PrimaryScreen.Bounds.Height)
                    y = Screen.PrimaryScreen.Bounds.Height - hoverPreviewPanel.Height - 20;

                hoverPreviewPanel.Location = this.PointToClient(new Point(x, y));
                hoverPreviewPanel.Visible = true;
                hoverPreviewPanel.BringToFront();
                isHoverPanelVisible = true;
            }
        }

        private void HideHoverPreview()
        {
            if (isHoverPanelVisible)
            {
                hoverPreviewPanel.Visible = false;
                isHoverPanelVisible = false;
            }
        }

        // NEW: Method to update voter information display
        private void UpdateVoterInfoDisplay()
        {
            if (!string.IsNullOrEmpty(currentVoterName))
            {
                voterInfoLabel.Text = $"👤 Voter: {currentVoterName} | 📧 Email: {currentVoterEmail} | 📞 Simu: {currentVoterPhone} | 🆔 Reg No: {currentVoterRegNo}";
            }
            else
            {
                voterInfoLabel.Text = $"👤 Voter: {currentVoterRegNo} | Select a candidate to vote";
            }
        }

        private void LoadCandidates()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    // MODIFIED: Include photo in the initial query
                    string query = "SELECT ReferenceNo, name, course, photo FROM candidate ORDER BY name";

                    using (var adapter = new NpgsqlDataAdapter(query, connection))
                    {
                        DataTable candidatesTable = new DataTable();
                        adapter.Fill(candidatesTable);

                        // Add SELECT column
                        DataColumn selectColumn = new DataColumn("SELECT", typeof(string));
                        selectColumn.DefaultValue = "Select";
                        candidatesTable.Columns.Add(selectColumn);
                        selectColumn.SetOrdinal(0);  // Move to first position

                        // Bind to DataGridView
                        candidatesDataGridView.DataSource = candidatesTable;

                        // Configure columns
                        candidatesDataGridView.Columns["SELECT"].HeaderText = "SELECT";
                        candidatesDataGridView.Columns["ReferenceNo"].HeaderText = "REFERENCE NO";
                        candidatesDataGridView.Columns["name"].HeaderText = "NAME";
                        candidatesDataGridView.Columns["course"].HeaderText = "COURSE";

                        // NEW: Hide the raw photo data column
                        candidatesDataGridView.Columns["photo"].Visible = false;

                        // Set column widths
                        candidatesDataGridView.Columns["SELECT"].Width = 60;
                        candidatesDataGridView.Columns["ReferenceNo"].Width = 130;
                        candidatesDataGridView.Columns["name"].Width = 230;
                        candidatesDataGridView.Columns["course"].Width = 230;

                        // NEW: Create and configure photo display column
                        DataGridViewImageColumn imgColumn = new DataGridViewImageColumn();
                        imgColumn.Name = "photo_display";
                        imgColumn.HeaderText = "PHOTO";
                        imgColumn.DataPropertyName = "photo";  // Bind to photo data
                        imgColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                        imgColumn.Width = 220;  // Increased width for better visibility
                        imgColumn.DefaultCellStyle.NullValue = CreatePlaceholderImage();
                        candidatesDataGridView.Columns.Add(imgColumn);

                        // NEW: Auto-size rows to fit photos
                        candidatesDataGridView.AutoResizeRows(
                            DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading candidates: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NEW: Create placeholder for missing photos
        private Image CreatePlaceholderImage()
        {
            Bitmap bmp = new Bitmap(180, 150);  // Match display dimensions
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                g.DrawString("No Image", new Font("Arial", 10), Brushes.Black, 40, 60);
            }
            return bmp;
        }

        private void candidatesDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Check if SELECT column was clicked
                if (candidatesDataGridView.Columns[e.ColumnIndex].Name == "SELECT")
                {
                    // Hide hover preview when selecting
                    HideHoverPreview();

                    // Get selected candidate details
                    DataGridViewRow selectedRow = candidatesDataGridView.Rows[e.RowIndex];
                    selectedCandidateRefNo = selectedRow.Cells["ReferenceNo"].Value?.ToString() ?? "";
                    string candidateName = selectedRow.Cells["name"].Value?.ToString() ?? "";
                    string candidateCourse = selectedRow.Cells["course"].Value?.ToString() ?? "";

                    // Update selected candidate text box
                    selectedCandidateTextBox.Text = $"{candidateName} - {candidateCourse} ({selectedCandidateRefNo})";

                    // Highlight selected row
                    candidatesDataGridView.ClearSelection();
                    selectedRow.Selected = true;

                    MessageBox.Show($"Selected candidate: {candidateName}", "Candidate Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void voteButton_Click(object sender, EventArgs e)
        {
            // Hide hover preview when voting
            HideHoverPreview();

            if (string.IsNullOrEmpty(selectedCandidateRefNo))
            {
                MessageBox.Show("Please select a candidate first!", "No Candidate Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(currentVoterRegNo))
            {
                MessageBox.Show("Voter registration number is missing!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // MODIFIED: Enhanced confirmation message with voter info
            string voterInfo = !string.IsNullOrEmpty(currentVoterName) ?
                $"Voter: {currentVoterName} ({currentVoterRegNo})" :
                $"Voter: {currentVoterRegNo}";

            DialogResult result = MessageBox.Show($"Are you sure you want to vote:\n\n{selectedCandidateTextBox.Text}\n\n{voterInfo}\n\nThis step cannot be undone!",
                                                "Confirm Vote", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SubmitVote();
            }
        }

        private void SubmitVote()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    // Check if voter has already voted
                    string checkQuery = "SELECT COUNT(*) FROM vote WHERE voterRegNo = @voterRegNo";
                    using (var checkCommand = new NpgsqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@voterRegNo", currentVoterRegNo);
                        int voteCount = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (voteCount > 0)
                        {
                            MessageBox.Show("You have already voted! Each voter can only vote once.", "Already Voted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // CORRECTED: Insert query matches table schema
                    string insertQuery = @"INSERT INTO vote (voterRegNo, candidateReferenceNo, voter_name) 
                                         VALUES (@voterRegNo, @candidateRefNo, @voterName)";

                    using (var insertCommand = new NpgsqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@voterRegNo", currentVoterRegNo);
                        insertCommand.Parameters.AddWithValue("@candidateRefNo", selectedCandidateRefNo);
                        insertCommand.Parameters.AddWithValue("@voterName", currentVoterName ?? "");

                        int rowsAffected = insertCommand.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            string successMessage = !string.IsNullOrEmpty(currentVoterName) ?
                                $"Thanks {currentVoterName} for vote!\n\nYour vote has been successfully saved." :
                                "Your vote has been successfully saved!\n\nThank you for participating in the election.";

                            MessageBox.Show(successMessage, "Vote Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear selection
                            selectedCandidateRefNo = "";
                            selectedCandidateTextBox.Clear();
                            candidatesDataGridView.ClearSelection();

                            // Close form after successful vote
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Failed to submit vote. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting vote: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Hide hover preview when going back
            HideHoverPreview();

            // Back button - return to AdminDashboard
            DialogResult result = MessageBox.Show("Are you sure you want to go back? Any unsaved selection will be lost.",
                                                "Confirm Back", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    AdminDashboard adminDashboard = new AdminDashboard();
                    adminDashboard.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error navigating back: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
        }

        private void usersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // This can be used if you want to display users/voters in another grid
        }

        private void selectedCandidateTextBox_TextChanged(object sender, EventArgs e)
        {
            // Handle text changes if needed
        }

        private void selectedCandidateLabel_Click(object sender, EventArgs e)
        {
            // Handle label click if needed
        }

        private void contentPanel_Paint(object sender, PaintEventArgs e)
        {
            // Handle panel paint if needed
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {
            // Handle panel paint if needed
        }

        // Method to set voter registration number from calling form
        public void SetVoterRegNo(string regNo)
        {
            currentVoterRegNo = regNo;
            UpdateVoterInfoDisplay();
        }

        // NEW: Method to set all voter information
        public void SetVoterInfo(string regNo, string name, string email, string phone)
        {
            currentVoterRegNo = regNo;
            currentVoterName = name;
            currentVoterEmail = email;
            currentVoterPhone = phone;
            UpdateVoterInfoDisplay();
        }

        private void Voting_Load(object sender, EventArgs e)
        {
            // Form load event - refresh candidates if needed
            if (candidatesDataGridView.Rows.Count == 0)
            {
                LoadCandidates();
            }
            UpdateVoterInfoDisplay();
        }

        private void Voting_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Clean up resources
            hoverTimer?.Dispose();
            HideHoverPreview();
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {
            // Handle panel paint if needed
        }

        private void Voting_Load_1(object sender, EventArgs e)
        {

        }

        private void backButton_Click(object sender, EventArgs e)
        {

        }

        private void headerLabel_Click(object sender, EventArgs e)
        {

        }

        private void selectedCandidatePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void instructionsLabel_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}