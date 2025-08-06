namespace VotingSystem
{
    partial class AdminDashboard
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
            this.components = new System.ComponentModel.Container();
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.fingerPrintButton = new System.Windows.Forms.Button();
            this.votingButton = new System.Windows.Forms.Button();
            this.profilePicture = new System.Windows.Forms.PictureBox();
            this.logoutButton = new System.Windows.Forms.Button();
            this.voterRegButton = new System.Windows.Forms.Button();
            this.candidateRegButton = new System.Windows.Forms.Button();
            this.manageButton = new System.Windows.Forms.Button();
            this.dashboardButton = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.dateTimeLabel = new System.Windows.Forms.Label();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.dashboardPanel = new System.Windows.Forms.Panel();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.setTimeButton = new System.Windows.Forms.Button();
            this.candidatesCard = new System.Windows.Forms.Panel();
            this.candidatesCountLabel = new System.Windows.Forms.Label();
            this.candidatesLabel = new System.Windows.Forms.Label();
            this.candidatesIconPicture = new System.Windows.Forms.PictureBox();
            this.votersCard = new System.Windows.Forms.Panel();
            this.votersCountLabel = new System.Windows.Forms.Label();
            this.votersLabel = new System.Windows.Forms.Label();
            this.votersIconPicture = new System.Windows.Forms.PictureBox();
            this.votesCard = new System.Windows.Forms.Panel();
            this.votesCountLabel = new System.Windows.Forms.Label();
            this.votesLabel = new System.Windows.Forms.Label();
            this.votesIconPicture = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.sidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profilePicture)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.dashboardPanel.SuspendLayout();
            this.candidatesCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.candidatesIconPicture)).BeginInit();
            this.votersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.votersIconPicture)).BeginInit();
            this.votesCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.votesIconPicture)).BeginInit();
            this.SuspendLayout();
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.sidebarPanel.Controls.Add(this.button1);
            this.sidebarPanel.Controls.Add(this.fingerPrintButton);
            this.sidebarPanel.Controls.Add(this.votingButton);
            this.sidebarPanel.Controls.Add(this.profilePicture);
            this.sidebarPanel.Controls.Add(this.logoutButton);
            this.sidebarPanel.Controls.Add(this.voterRegButton);
            this.sidebarPanel.Controls.Add(this.candidateRegButton);
            this.sidebarPanel.Controls.Add(this.manageButton);
            this.sidebarPanel.Controls.Add(this.dashboardButton);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(250, 776);
            this.sidebarPanel.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Navy;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(3, 641);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(241, 61);
            this.button1.TabIndex = 3;
            this.button1.Text = "VOTER-DASHBOARD";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // fingerPrintButton
            // 
            this.fingerPrintButton.BackColor = System.Drawing.Color.Navy;
            this.fingerPrintButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fingerPrintButton.FlatAppearance.BorderSize = 0;
            this.fingerPrintButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fingerPrintButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.fingerPrintButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.fingerPrintButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fingerPrintButton.Location = new System.Drawing.Point(12, 568);
            this.fingerPrintButton.Name = "fingerPrintButton";
            this.fingerPrintButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.fingerPrintButton.Size = new System.Drawing.Size(197, 55);
            this.fingerPrintButton.TabIndex = 7;
            this.fingerPrintButton.Text = "FINGERPRINT";
            this.fingerPrintButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fingerPrintButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.fingerPrintButton.UseVisualStyleBackColor = false;
            this.fingerPrintButton.Click += new System.EventHandler(this.fingerPrintButton_Click);
            // 
            // votingButton
            // 
            this.votingButton.BackColor = System.Drawing.Color.Navy;
            this.votingButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.votingButton.FlatAppearance.BorderSize = 0;
            this.votingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.votingButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.votingButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.votingButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.votingButton.Location = new System.Drawing.Point(12, 485);
            this.votingButton.Name = "votingButton";
            this.votingButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.votingButton.Size = new System.Drawing.Size(206, 55);
            this.votingButton.TabIndex = 6;
            this.votingButton.Text = "   VOTING";
            this.votingButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.votingButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.votingButton.UseVisualStyleBackColor = false;
            this.votingButton.Click += new System.EventHandler(this.votingButton_Click);
            // 
            // profilePicture
            // 
            this.profilePicture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.profilePicture.Image = global::VotingSystem.Properties.Resources.placard_8487615;
            this.profilePicture.Location = new System.Drawing.Point(23, 25);
            this.profilePicture.Name = "profilePicture";
            this.profilePicture.Size = new System.Drawing.Size(182, 145);
            this.profilePicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.profilePicture.TabIndex = 5;
            this.profilePicture.TabStop = false;
            this.profilePicture.Click += new System.EventHandler(this.profilePicture_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logoutButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.logoutButton.FlatAppearance.BorderSize = 0;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.logoutButton.ForeColor = System.Drawing.Color.White;
            this.logoutButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutButton.Location = new System.Drawing.Point(0, 721);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.logoutButton.Size = new System.Drawing.Size(250, 55);
            this.logoutButton.TabIndex = 4;
            this.logoutButton.Text = "   LOGOUT";
            this.logoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.logoutButton.UseVisualStyleBackColor = true;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // voterRegButton
            // 
            this.voterRegButton.BackColor = System.Drawing.Color.Navy;
            this.voterRegButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.voterRegButton.FlatAppearance.BorderSize = 0;
            this.voterRegButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.voterRegButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.voterRegButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.voterRegButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.voterRegButton.Location = new System.Drawing.Point(12, 408);
            this.voterRegButton.Name = "voterRegButton";
            this.voterRegButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.voterRegButton.Size = new System.Drawing.Size(206, 55);
            this.voterRegButton.TabIndex = 3;
            this.voterRegButton.Text = "   VOTER REG";
            this.voterRegButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.voterRegButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.voterRegButton.UseVisualStyleBackColor = false;
            this.voterRegButton.Click += new System.EventHandler(this.voterRegButton_Click);
            // 
            // candidateRegButton
            // 
            this.candidateRegButton.BackColor = System.Drawing.Color.Navy;
            this.candidateRegButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.candidateRegButton.FlatAppearance.BorderSize = 0;
            this.candidateRegButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.candidateRegButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.candidateRegButton.ForeColor = System.Drawing.Color.White;
            this.candidateRegButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.candidateRegButton.Location = new System.Drawing.Point(12, 330);
            this.candidateRegButton.Name = "candidateRegButton";
            this.candidateRegButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.candidateRegButton.Size = new System.Drawing.Size(206, 55);
            this.candidateRegButton.TabIndex = 2;
            this.candidateRegButton.Text = "   CANDIDATE REG";
            this.candidateRegButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.candidateRegButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.candidateRegButton.UseVisualStyleBackColor = false;
            this.candidateRegButton.Click += new System.EventHandler(this.candidateRegButton_Click);
            // 
            // manageButton
            // 
            this.manageButton.BackColor = System.Drawing.Color.Navy;
            this.manageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.manageButton.FlatAppearance.BorderSize = 0;
            this.manageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.manageButton.ForeColor = System.Drawing.Color.White;
            this.manageButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageButton.Location = new System.Drawing.Point(12, 260);
            this.manageButton.Name = "manageButton";
            this.manageButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.manageButton.Size = new System.Drawing.Size(206, 55);
            this.manageButton.TabIndex = 1;
            this.manageButton.Text = "   MANAGE";
            this.manageButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.manageButton.UseVisualStyleBackColor = false;
            this.manageButton.Click += new System.EventHandler(this.manageButton_Click);
            // 
            // dashboardButton
            // 
            this.dashboardButton.BackColor = System.Drawing.Color.Navy;
            this.dashboardButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dashboardButton.FlatAppearance.BorderSize = 0;
            this.dashboardButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dashboardButton.ForeColor = System.Drawing.Color.White;
            this.dashboardButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashboardButton.Location = new System.Drawing.Point(12, 185);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.dashboardButton.Size = new System.Drawing.Size(206, 55);
            this.dashboardButton.TabIndex = 0;
            this.dashboardButton.Text = "   DASHBOARD";
            this.dashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashboardButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.dashboardButton.UseVisualStyleBackColor = false;
            this.dashboardButton.Click += new System.EventHandler(this.dashboardButton_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.AliceBlue;
            this.headerPanel.Controls.Add(this.dateTimeLabel);
            this.headerPanel.Controls.Add(this.welcomeLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(250, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1122, 80);
            this.headerPanel.TabIndex = 1;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.headerPanel_Paint);
            // 
            // dateTimeLabel
            // 
            this.dateTimeLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimeLabel.AutoSize = true;
            this.dateTimeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dateTimeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dateTimeLabel.Location = new System.Drawing.Point(889, 25);
            this.dateTimeLabel.Name = "dateTimeLabel";
            this.dateTimeLabel.Size = new System.Drawing.Size(0, 28);
            this.dateTimeLabel.TabIndex = 1;
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new System.Drawing.Font("Times New Roman", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.welcomeLabel.Location = new System.Drawing.Point(110, 25);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(609, 41);
            this.welcomeLabel.TabIndex = 0;
            this.welcomeLabel.Text = "Manage with wisdom. Welcome, Admin!";
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.contentPanel.Controls.Add(this.dashboardPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(250, 80);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(20);
            this.contentPanel.Size = new System.Drawing.Size(1122, 696);
            this.contentPanel.TabIndex = 2;
            // 
            // dashboardPanel
            // 
            this.dashboardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dashboardPanel.Controls.Add(this.dateTimePicker1);
            this.dashboardPanel.Controls.Add(this.setTimeButton);
            this.dashboardPanel.Controls.Add(this.candidatesCard);
            this.dashboardPanel.Controls.Add(this.votersCard);
            this.dashboardPanel.Controls.Add(this.votesCard);
            this.dashboardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboardPanel.Location = new System.Drawing.Point(20, 20);
            this.dashboardPanel.Name = "dashboardPanel";
            this.dashboardPanel.Size = new System.Drawing.Size(1082, 656);
            this.dashboardPanel.TabIndex = 0;
            this.dashboardPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.dashboardPanel_Paint);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(12, 257);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(367, 31);
            this.dateTimePicker1.TabIndex = 8;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // setTimeButton
            // 
            this.setTimeButton.BackColor = System.Drawing.Color.SlateBlue;
            this.setTimeButton.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.setTimeButton.ForeColor = System.Drawing.Color.White;
            this.setTimeButton.Location = new System.Drawing.Point(385, 250);
            this.setTimeButton.Name = "setTimeButton";
            this.setTimeButton.Size = new System.Drawing.Size(180, 38);
            this.setTimeButton.TabIndex = 5;
            this.setTimeButton.Text = "SetVotingTime";
            this.setTimeButton.UseVisualStyleBackColor = false;
            this.setTimeButton.Click += new System.EventHandler(this.setTimeButton_Click);
            // 
            // candidatesCard
            // 
            this.candidatesCard.BackColor = System.Drawing.Color.White;
            this.candidatesCard.Controls.Add(this.candidatesCountLabel);
            this.candidatesCard.Controls.Add(this.candidatesLabel);
            this.candidatesCard.Controls.Add(this.candidatesIconPicture);
            this.candidatesCard.Location = new System.Drawing.Point(680, 20);
            this.candidatesCard.Name = "candidatesCard";
            this.candidatesCard.Size = new System.Drawing.Size(300, 120);
            this.candidatesCard.TabIndex = 3;
            // 
            // candidatesCountLabel
            // 
            this.candidatesCountLabel.AutoSize = true;
            this.candidatesCountLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.candidatesCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.candidatesCountLabel.Location = new System.Drawing.Point(154, 50);
            this.candidatesCountLabel.Name = "candidatesCountLabel";
            this.candidatesCountLabel.Size = new System.Drawing.Size(0, 60);
            this.candidatesCountLabel.TabIndex = 2;
            this.candidatesCountLabel.Click += new System.EventHandler(this.candidatesCountLabel_Click);
            // 
            // candidatesLabel
            // 
            this.candidatesLabel.AutoSize = true;
            this.candidatesLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.candidatesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.candidatesLabel.Location = new System.Drawing.Point(159, 20);
            this.candidatesLabel.Name = "candidatesLabel";
            this.candidatesLabel.Size = new System.Drawing.Size(120, 30);
            this.candidatesLabel.TabIndex = 1;
            this.candidatesLabel.Text = "Candidates";
            this.candidatesLabel.Click += new System.EventHandler(this.candidatesLabel_Click);
            // 
            // candidatesIconPicture
            // 
            this.candidatesIconPicture.Image = global::VotingSystem.Properties.Resources.choosing_6427295;
            this.candidatesIconPicture.Location = new System.Drawing.Point(20, 3);
            this.candidatesIconPicture.Name = "candidatesIconPicture";
            this.candidatesIconPicture.Size = new System.Drawing.Size(128, 107);
            this.candidatesIconPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.candidatesIconPicture.TabIndex = 0;
            this.candidatesIconPicture.TabStop = false;
            // 
            // votersCard
            // 
            this.votersCard.BackColor = System.Drawing.Color.White;
            this.votersCard.Controls.Add(this.votersCountLabel);
            this.votersCard.Controls.Add(this.votersLabel);
            this.votersCard.Controls.Add(this.votersIconPicture);
            this.votersCard.Location = new System.Drawing.Point(355, 20);
            this.votersCard.Name = "votersCard";
            this.votersCard.Size = new System.Drawing.Size(300, 120);
            this.votersCard.TabIndex = 2;
            // 
            // votersCountLabel
            // 
            this.votersCountLabel.AutoSize = true;
            this.votersCountLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.votersCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.votersCountLabel.Location = new System.Drawing.Point(135, 50);
            this.votersCountLabel.Name = "votersCountLabel";
            this.votersCountLabel.Size = new System.Drawing.Size(0, 60);
            this.votersCountLabel.TabIndex = 2;
            this.votersCountLabel.Click += new System.EventHandler(this.votersCountLabel_Click);
            // 
            // votersLabel
            // 
            this.votersLabel.AutoSize = true;
            this.votersLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.votersLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.votersLabel.Location = new System.Drawing.Point(164, 19);
            this.votersLabel.Name = "votersLabel";
            this.votersLabel.Size = new System.Drawing.Size(75, 30);
            this.votersLabel.TabIndex = 1;
            this.votersLabel.Text = "Voters";
            this.votersLabel.Click += new System.EventHandler(this.votersLabel_Click);
            // 
            // votersIconPicture
            // 
            this.votersIconPicture.Image = global::VotingSystem.Properties.Resources.team_16399425;
            this.votersIconPicture.Location = new System.Drawing.Point(19, 3);
            this.votersIconPicture.Name = "votersIconPicture";
            this.votersIconPicture.Size = new System.Drawing.Size(139, 107);
            this.votersIconPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.votersIconPicture.TabIndex = 0;
            this.votersIconPicture.TabStop = false;
            // 
            // votesCard
            // 
            this.votesCard.BackColor = System.Drawing.Color.White;
            this.votesCard.Controls.Add(this.votesCountLabel);
            this.votesCard.Controls.Add(this.votesLabel);
            this.votesCard.Controls.Add(this.votesIconPicture);
            this.votesCard.Location = new System.Drawing.Point(21, 20);
            this.votesCard.Name = "votesCard";
            this.votesCard.Size = new System.Drawing.Size(309, 120);
            this.votesCard.TabIndex = 1;
            this.votesCard.Paint += new System.Windows.Forms.PaintEventHandler(this.votesCard_Paint);
            // 
            // votesCountLabel
            // 
            this.votesCountLabel.AutoSize = true;
            this.votesCountLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.votesCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.votesCountLabel.Location = new System.Drawing.Point(149, 50);
            this.votesCountLabel.Name = "votesCountLabel";
            this.votesCountLabel.Size = new System.Drawing.Size(0, 60);
            this.votesCountLabel.TabIndex = 2;
            this.votesCountLabel.Click += new System.EventHandler(this.votesCountLabel_Click);
            // 
            // votesLabel
            // 
            this.votesLabel.AutoSize = true;
            this.votesLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.votesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.votesLabel.Location = new System.Drawing.Point(154, 19);
            this.votesLabel.Name = "votesLabel";
            this.votesLabel.Size = new System.Drawing.Size(119, 30);
            this.votesLabel.TabIndex = 1;
            this.votesLabel.Text = "Total Votes";
            this.votesLabel.Click += new System.EventHandler(this.votesLabel_Click);
            // 
            // votesIconPicture
            // 
            this.votesIconPicture.Image = global::VotingSystem.Properties.Resources.checking_17858942;
            this.votesIconPicture.Location = new System.Drawing.Point(13, 20);
            this.votesIconPicture.Name = "votesIconPicture";
            this.votesIconPicture.Size = new System.Drawing.Size(123, 90);
            this.votesIconPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.votesIconPicture.TabIndex = 0;
            this.votesIconPicture.TabStop = false;
            this.votesIconPicture.Click += new System.EventHandler(this.votesIconPicture_Click);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1372, 776);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fingerprint Voting System - Admin Dashboard";
            this.sidebarPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.profilePicture)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.dashboardPanel.ResumeLayout(false);
            this.candidatesCard.ResumeLayout(false);
            this.candidatesCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.candidatesIconPicture)).EndInit();
            this.votersCard.ResumeLayout(false);
            this.votersCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.votersIconPicture)).EndInit();
            this.votesCard.ResumeLayout(false);
            this.votesCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.votesIconPicture)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Button dashboardButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Button voterRegButton;
        private System.Windows.Forms.Button candidateRegButton;
        private System.Windows.Forms.Button manageButton;
        private System.Windows.Forms.PictureBox profilePicture;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Panel dashboardPanel;
        private System.Windows.Forms.Panel votesCard;
        private System.Windows.Forms.Label votesCountLabel;
        private System.Windows.Forms.Label votesLabel;
        private System.Windows.Forms.PictureBox votesIconPicture;
        private System.Windows.Forms.Panel votersCard;
        private System.Windows.Forms.Label votersCountLabel;
        private System.Windows.Forms.Label votersLabel;
        private System.Windows.Forms.PictureBox votersIconPicture;
        private System.Windows.Forms.Panel candidatesCard;
        private System.Windows.Forms.Label candidatesCountLabel;
        private System.Windows.Forms.Label candidatesLabel;
        private System.Windows.Forms.PictureBox candidatesIconPicture;
        private System.Windows.Forms.Label dateTimeLabel;
        private System.Windows.Forms.Button votingButton;
        private System.Windows.Forms.Button fingerPrintButton;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button setTimeButton;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Timer timer1;
    }
}