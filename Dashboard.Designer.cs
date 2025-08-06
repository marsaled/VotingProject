namespace VotingSystem
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.statsPanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.voteSummaryPanel = new System.Windows.Forms.Panel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.totalVotersLabel = new System.Windows.Forms.Label();
            this.totalVotesLabel = new System.Windows.Forms.Label();
            this.progressLabel = new System.Windows.Forms.Label();
            this.electionStatsLabel = new System.Windows.Forms.Label();
            this.candidateStatsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.statsHeaderLabel = new System.Windows.Forms.Label();
            this.resultsPanel = new System.Windows.Forms.Panel();
            this.winnerInfoPanel = new System.Windows.Forms.Panel();
            this.winnerPhotoBox = new System.Windows.Forms.PictureBox();
            this.winnerDetailsPanel = new System.Windows.Forms.Panel();
            this.winnerCourseLabel = new System.Windows.Forms.Label();
            this.winnerVotesLabel = new System.Windows.Forms.Label();
            this.winnerNameLabel = new System.Windows.Forms.Label();
            this.winnerHeaderLabel = new System.Windows.Forms.Label();
            this.resultsDataGridView = new System.Windows.Forms.DataGridView();
            this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.courseColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.photoColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.votesColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.percentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.resultsLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.dateLabel = new System.Windows.Forms.Label();
            this.refreshButton = new System.Windows.Forms.Button();
            this.headerLabel = new System.Windows.Forms.Label();
            this.backButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.statsPanel.SuspendLayout();
            this.voteSummaryPanel.SuspendLayout();
            this.candidateStatsPanel.SuspendLayout();
            this.resultsPanel.SuspendLayout();
            this.winnerInfoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.winnerPhotoBox)).BeginInit();
            this.winnerDetailsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultsDataGridView)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1522, 852);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.statsPanel);
            this.contentPanel.Controls.Add(this.resultsPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 94);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(20);
            this.contentPanel.Size = new System.Drawing.Size(1522, 758);
            this.contentPanel.TabIndex = 1;
            // 
            // statsPanel
            // 
            this.statsPanel.BackColor = System.Drawing.Color.White;
            this.statsPanel.Controls.Add(this.voteSummaryPanel);
            this.statsPanel.Controls.Add(this.candidateStatsPanel);
            this.statsPanel.Controls.Add(this.statsHeaderLabel);
            this.statsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statsPanel.Location = new System.Drawing.Point(729, 20);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Padding = new System.Windows.Forms.Padding(20);
            this.statsPanel.Size = new System.Drawing.Size(773, 718);
            this.statsPanel.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(13, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 53);
            this.button1.TabIndex = 3;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // voteSummaryPanel
            // 
            this.voteSummaryPanel.BackColor = System.Drawing.Color.White;
            this.voteSummaryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.voteSummaryPanel.Controls.Add(this.progressBar);
            this.voteSummaryPanel.Controls.Add(this.totalVotersLabel);
            this.voteSummaryPanel.Controls.Add(this.totalVotesLabel);
            this.voteSummaryPanel.Controls.Add(this.progressLabel);
            this.voteSummaryPanel.Controls.Add(this.electionStatsLabel);
            this.voteSummaryPanel.Location = new System.Drawing.Point(52, 68);
            this.voteSummaryPanel.Name = "voteSummaryPanel";
            this.voteSummaryPanel.Size = new System.Drawing.Size(470, 180);
            this.voteSummaryPanel.TabIndex = 2;
            this.voteSummaryPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.voteSummaryPanel_Paint);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(261, 139);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(194, 19);
            this.progressBar.TabIndex = 4;
            this.progressBar.Value = 70;
            this.progressBar.Click += new System.EventHandler(this.progressBar_Click);
            // 
            // totalVotersLabel
            // 
            this.totalVotersLabel.AutoSize = true;
            this.totalVotersLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.totalVotersLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.totalVotersLabel.Location = new System.Drawing.Point(20, 100);
            this.totalVotersLabel.Name = "totalVotersLabel";
            this.totalVotersLabel.Size = new System.Drawing.Size(225, 28);
            this.totalVotersLabel.TabIndex = 3;
            this.totalVotersLabel.Text = "Total Eligible Voters: 500";
            this.totalVotersLabel.Click += new System.EventHandler(this.totalVotersLabel_Click);
            // 
            // totalVotesLabel
            // 
            this.totalVotesLabel.AutoSize = true;
            this.totalVotesLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.totalVotesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.totalVotesLabel.Location = new System.Drawing.Point(20, 70);
            this.totalVotesLabel.Name = "totalVotesLabel";
            this.totalVotesLabel.Size = new System.Drawing.Size(191, 28);
            this.totalVotesLabel.TabIndex = 2;
            this.totalVotesLabel.Text = "Total Votes Cast: 350";
            this.totalVotesLabel.Click += new System.EventHandler(this.totalVotesLabel_Click);
            // 
            // progressLabel
            // 
            this.progressLabel.AutoSize = true;
            this.progressLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.progressLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.progressLabel.Location = new System.Drawing.Point(20, 130);
            this.progressLabel.Name = "progressLabel";
            this.progressLabel.Size = new System.Drawing.Size(180, 28);
            this.progressLabel.TabIndex = 1;
            this.progressLabel.Text = "Voter Turnout: 70%";
            this.progressLabel.Click += new System.EventHandler(this.progressLabel_Click);
            // 
            // electionStatsLabel
            // 
            this.electionStatsLabel.AutoSize = true;
            this.electionStatsLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.electionStatsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.electionStatsLabel.Location = new System.Drawing.Point(20, 20);
            this.electionStatsLabel.Name = "electionStatsLabel";
            this.electionStatsLabel.Size = new System.Drawing.Size(217, 32);
            this.electionStatsLabel.TabIndex = 0;
            this.electionStatsLabel.Text = "ELECTION STATUS";
            // 
            // candidateStatsPanel
            // 
            this.candidateStatsPanel.AutoScroll = true;
            this.candidateStatsPanel.BackColor = System.Drawing.Color.White;
            this.candidateStatsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.candidateStatsPanel.Controls.Add(this.button1);
            this.candidateStatsPanel.Controls.Add(this.button2);
            this.candidateStatsPanel.Location = new System.Drawing.Point(52, 254);
            this.candidateStatsPanel.Name = "candidateStatsPanel";
            this.candidateStatsPanel.Padding = new System.Windows.Forms.Padding(10);
            this.candidateStatsPanel.Size = new System.Drawing.Size(438, 406);
            this.candidateStatsPanel.TabIndex = 1;
            this.candidateStatsPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.candidateStatsPanel_Paint);
            // 
            // statsHeaderLabel
            // 
            this.statsHeaderLabel.AutoSize = true;
            this.statsHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.statsHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.statsHeaderLabel.Location = new System.Drawing.Point(134, 20);
            this.statsHeaderLabel.Name = "statsHeaderLabel";
            this.statsHeaderLabel.Size = new System.Drawing.Size(270, 45);
            this.statsHeaderLabel.TabIndex = 0;
            this.statsHeaderLabel.Text = "ELECTION STATS";
            // 
            // resultsPanel
            // 
            this.resultsPanel.Controls.Add(this.winnerInfoPanel);
            this.resultsPanel.Controls.Add(this.resultsDataGridView);
            this.resultsPanel.Controls.Add(this.resultsLabel);
            this.resultsPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.resultsPanel.Location = new System.Drawing.Point(20, 20);
            this.resultsPanel.Name = "resultsPanel";
            this.resultsPanel.Size = new System.Drawing.Size(709, 718);
            this.resultsPanel.TabIndex = 0;
            // 
            // winnerInfoPanel
            // 
            this.winnerInfoPanel.BackColor = System.Drawing.Color.White;
            this.winnerInfoPanel.Controls.Add(this.winnerPhotoBox);
            this.winnerInfoPanel.Controls.Add(this.winnerDetailsPanel);
            this.winnerInfoPanel.Controls.Add(this.winnerHeaderLabel);
            this.winnerInfoPanel.Location = new System.Drawing.Point(0, 480);
            this.winnerInfoPanel.Name = "winnerInfoPanel";
            this.winnerInfoPanel.Size = new System.Drawing.Size(650, 200);
            this.winnerInfoPanel.TabIndex = 2;
            // 
            // winnerPhotoBox
            // 
            this.winnerPhotoBox.BackColor = System.Drawing.Color.White;
            this.winnerPhotoBox.Location = new System.Drawing.Point(40, 60);
            this.winnerPhotoBox.Name = "winnerPhotoBox";
            this.winnerPhotoBox.Size = new System.Drawing.Size(120, 120);
            this.winnerPhotoBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.winnerPhotoBox.TabIndex = 2;
            this.winnerPhotoBox.TabStop = false;
            this.winnerPhotoBox.Click += new System.EventHandler(this.winnerPhotoBox_Click);
            // 
            // winnerDetailsPanel
            // 
            this.winnerDetailsPanel.Controls.Add(this.winnerCourseLabel);
            this.winnerDetailsPanel.Controls.Add(this.winnerVotesLabel);
            this.winnerDetailsPanel.Controls.Add(this.winnerNameLabel);
            this.winnerDetailsPanel.Location = new System.Drawing.Point(180, 60);
            this.winnerDetailsPanel.Name = "winnerDetailsPanel";
            this.winnerDetailsPanel.Size = new System.Drawing.Size(450, 120);
            this.winnerDetailsPanel.TabIndex = 1;
            // 
            // winnerCourseLabel
            // 
            this.winnerCourseLabel.AutoSize = true;
            this.winnerCourseLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.winnerCourseLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.winnerCourseLabel.Location = new System.Drawing.Point(3, 45);
            this.winnerCourseLabel.Name = "winnerCourseLabel";
            this.winnerCourseLabel.Size = new System.Drawing.Size(194, 28);
            this.winnerCourseLabel.TabIndex = 2;
            this.winnerCourseLabel.Text = "Course: [CourseHere]";
            this.winnerCourseLabel.Click += new System.EventHandler(this.winnerCourseLabel_Click);
            // 
            // winnerVotesLabel
            // 
            this.winnerVotesLabel.AutoSize = true;
            this.winnerVotesLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.winnerVotesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.winnerVotesLabel.Location = new System.Drawing.Point(3, 75);
            this.winnerVotesLabel.Name = "winnerVotesLabel";
            this.winnerVotesLabel.Size = new System.Drawing.Size(206, 32);
            this.winnerVotesLabel.TabIndex = 1;
            this.winnerVotesLabel.Text = "Votes: 999 (90%)";
            this.winnerVotesLabel.Click += new System.EventHandler(this.winnerVotesLabel_Click);
            // 
            // winnerNameLabel
            // 
            this.winnerNameLabel.AutoSize = true;
            this.winnerNameLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.winnerNameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.winnerNameLabel.Location = new System.Drawing.Point(3, 5);
            this.winnerNameLabel.Name = "winnerNameLabel";
            this.winnerNameLabel.Size = new System.Drawing.Size(289, 38);
            this.winnerNameLabel.TabIndex = 0;
            this.winnerNameLabel.Text = "[Winner Name Here]";
            this.winnerNameLabel.Click += new System.EventHandler(this.winnerNameLabel_Click);
            // 
            // winnerHeaderLabel
            // 
            this.winnerHeaderLabel.AutoSize = true;
            this.winnerHeaderLabel.Font = new System.Drawing.Font("Showcard Gothic", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.winnerHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.winnerHeaderLabel.Location = new System.Drawing.Point(20, 10);
            this.winnerHeaderLabel.Name = "winnerHeaderLabel";
            this.winnerHeaderLabel.Size = new System.Drawing.Size(313, 40);
            this.winnerHeaderLabel.TabIndex = 0;
            this.winnerHeaderLabel.Text = "ELECTION WINNER";
            // 
            // resultsDataGridView
            // 
            this.resultsDataGridView.AllowUserToAddRows = false;
            this.resultsDataGridView.AllowUserToDeleteRows = false;
            this.resultsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.resultsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.resultsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.resultsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.resultsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.resultsDataGridView.ColumnHeadersHeight = 50;
            this.resultsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.resultsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameColumn,
            this.courseColumn,
            this.photoColumn,
            this.votesColumn,
            this.percentColumn});
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(123)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.resultsDataGridView.DefaultCellStyle = dataGridViewCellStyle14;
            this.resultsDataGridView.EnableHeadersVisualStyles = false;
            this.resultsDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.resultsDataGridView.Location = new System.Drawing.Point(3, 58);
            this.resultsDataGridView.MultiSelect = false;
            this.resultsDataGridView.Name = "resultsDataGridView";
            this.resultsDataGridView.ReadOnly = true;
            this.resultsDataGridView.RowHeadersVisible = false;
            this.resultsDataGridView.RowHeadersWidth = 62;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            this.resultsDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.resultsDataGridView.RowTemplate.Height = 80;
            this.resultsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.resultsDataGridView.Size = new System.Drawing.Size(700, 400);
            this.resultsDataGridView.TabIndex = 1;
            this.resultsDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.resultsDataGridView_CellContentClick);
            // 
            // nameColumn
            // 
            this.nameColumn.HeaderText = "NAME";
            this.nameColumn.MinimumWidth = 8;
            this.nameColumn.Name = "nameColumn";
            this.nameColumn.ReadOnly = true;
            this.nameColumn.Width = 180;
            // 
            // courseColumn
            // 
            this.courseColumn.HeaderText = "COURSE";
            this.courseColumn.MinimumWidth = 8;
            this.courseColumn.Name = "courseColumn";
            this.courseColumn.ReadOnly = true;
            this.courseColumn.Width = 120;
            // 
            // photoColumn
            // 
            this.photoColumn.HeaderText = "PHOTO";
            this.photoColumn.MinimumWidth = 8;
            this.photoColumn.Name = "photoColumn";
            this.photoColumn.ReadOnly = true;
            this.photoColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.photoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.photoColumn.Width = 120;
            // 
            // votesColumn
            // 
            this.votesColumn.HeaderText = "VOTES";
            this.votesColumn.MinimumWidth = 8;
            this.votesColumn.Name = "votesColumn";
            this.votesColumn.ReadOnly = true;
            this.votesColumn.Width = 150;
            // 
            // percentColumn
            // 
            this.percentColumn.HeaderText = "PERCENTAGE";
            this.percentColumn.MinimumWidth = 8;
            this.percentColumn.Name = "percentColumn";
            this.percentColumn.ReadOnly = true;
            this.percentColumn.Width = 130;
            // 
            // resultsLabel
            // 
            this.resultsLabel.AutoSize = true;
            this.resultsLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.resultsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.resultsLabel.Location = new System.Drawing.Point(235, 10);
            this.resultsLabel.Name = "resultsLabel";
            this.resultsLabel.Size = new System.Drawing.Size(198, 45);
            this.resultsLabel.TabIndex = 0;
            this.resultsLabel.Text = "VOTE TALLY";
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.headerPanel.Controls.Add(this.dateLabel);
            this.headerPanel.Controls.Add(this.refreshButton);
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Controls.Add(this.backButton);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1522, 94);
            this.headerPanel.TabIndex = 0;
            // 
            // dateLabel
            // 
            this.dateLabel.AutoSize = true;
            this.dateLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dateLabel.ForeColor = System.Drawing.Color.White;
            this.dateLabel.Location = new System.Drawing.Point(540, 60);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(130, 28);
            this.dateLabel.TabIndex = 3;
            this.dateLabel.Text = "May 03, 2025";
            this.dateLabel.Click += new System.EventHandler(this.dateLabel_Click);
            // 
            // refreshButton
            // 
            this.refreshButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.refreshButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.refreshButton.FlatAppearance.BorderSize = 0;
            this.refreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.refreshButton.ForeColor = System.Drawing.Color.White;
            this.refreshButton.Location = new System.Drawing.Point(1452, 15);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(50, 50);
            this.refreshButton.TabIndex = 2;
            this.refreshButton.UseVisualStyleBackColor = false;
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Times New Roman", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(420, 15);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(523, 41);
            this.headerLabel.TabIndex = 1;
            this.headerLabel.Text = "ELECTION RESULTS DISPLAY";
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.backButton.FlatAppearance.BorderSize = 0;
            this.backButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.Color.White;
            this.backButton.Location = new System.Drawing.Point(20, 15);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(50, 50);
            this.backButton.TabIndex = 0;
            this.backButton.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LimeGreen;
            this.button2.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(151, 13);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(116, 53);
            this.button2.TabIndex = 4;
            this.button2.Text = "BACK";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1522, 852);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Election Results Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.statsPanel.ResumeLayout(false);
            this.statsPanel.PerformLayout();
            this.voteSummaryPanel.ResumeLayout(false);
            this.voteSummaryPanel.PerformLayout();
            this.candidateStatsPanel.ResumeLayout(false);
            this.resultsPanel.ResumeLayout(false);
            this.resultsPanel.PerformLayout();
            this.winnerInfoPanel.ResumeLayout(false);
            this.winnerInfoPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.winnerPhotoBox)).EndInit();
            this.winnerDetailsPanel.ResumeLayout(false);
            this.winnerDetailsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultsDataGridView)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Panel resultsPanel;
        private System.Windows.Forms.Label resultsLabel;
        private System.Windows.Forms.DataGridView resultsDataGridView;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Label statsHeaderLabel;
        private System.Windows.Forms.FlowLayoutPanel candidateStatsPanel;
        private System.Windows.Forms.Label electionStatsLabel;
        private System.Windows.Forms.Label progressLabel;
        private System.Windows.Forms.Label totalVotesLabel;
        private System.Windows.Forms.Label totalVotersLabel;
        private System.Windows.Forms.Panel winnerInfoPanel;
        private System.Windows.Forms.Label winnerHeaderLabel;
        private System.Windows.Forms.Panel winnerDetailsPanel;
        private System.Windows.Forms.Label winnerNameLabel;
        private System.Windows.Forms.Label winnerVotesLabel;
        private System.Windows.Forms.Label winnerCourseLabel;
        private System.Windows.Forms.PictureBox winnerPhotoBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn courseColumn;
        private System.Windows.Forms.DataGridViewImageColumn photoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn votesColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn percentColumn;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button button1;
        protected System.Windows.Forms.Panel voteSummaryPanel;
        private System.Windows.Forms.Button button2;
    }
}