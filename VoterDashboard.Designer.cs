namespace VotingSystem
{
    partial class VoterDashboard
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
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.welcomePanel = new System.Windows.Forms.Panel();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.fingerVerificationPanel = new System.Windows.Forms.Panel();
            this.fingerprintIcon = new System.Windows.Forms.PictureBox();
            this.verificationLabel = new System.Windows.Forms.Label();
            this.votingStatusPanel = new System.Windows.Forms.Panel();
            this.votingIcon = new System.Windows.Forms.PictureBox();
            this.votingStatusLabel = new System.Windows.Forms.Label();
            this.timePanel = new System.Windows.Forms.Panel();
            this.clockIcon = new System.Windows.Forms.PictureBox();
            this.timeRemainingLabel = new System.Windows.Forms.Label();
            this.welcomeMessagePanel = new System.Windows.Forms.Panel();
            this.welcomeMessageLabel = new System.Windows.Forms.Label();
            this.userPictureBox = new System.Windows.Forms.PictureBox();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.dateTimeLabel = new System.Windows.Forms.Label();
            this.headerLabel = new System.Windows.Forms.Label();
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.fingerPrintButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.dashboardButton = new System.Windows.Forms.Button();
            this.logoPanel = new System.Windows.Forms.Panel();
            this.logoLabel = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.welcomePanel.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.fingerVerificationPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fingerprintIcon)).BeginInit();
            this.votingStatusPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.votingIcon)).BeginInit();
            this.timePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clockIcon)).BeginInit();
            this.welcomeMessagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userPictureBox)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.sidebarPanel.SuspendLayout();
            this.logoPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Controls.Add(this.sidebarPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1356, 700);
            this.mainPanel.TabIndex = 0;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.welcomePanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(250, 80);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(20);
            this.contentPanel.Size = new System.Drawing.Size(1106, 620);
            this.contentPanel.TabIndex = 2;
            this.contentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.contentPanel_Paint);
            // 
            // welcomePanel
            // 
            this.welcomePanel.BackColor = System.Drawing.Color.Silver;
            this.welcomePanel.Controls.Add(this.statusPanel);
            this.welcomePanel.Controls.Add(this.welcomeMessagePanel);
            this.welcomePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.welcomePanel.Location = new System.Drawing.Point(20, 20);
            this.welcomePanel.Name = "welcomePanel";
            this.welcomePanel.Size = new System.Drawing.Size(1066, 580);
            this.welcomePanel.TabIndex = 0;
            this.welcomePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.welcomePanel_Paint);
            // 
            // statusPanel
            // 
            this.statusPanel.Controls.Add(this.fingerVerificationPanel);
            this.statusPanel.Controls.Add(this.votingStatusPanel);
            this.statusPanel.Controls.Add(this.timePanel);
            this.statusPanel.Location = new System.Drawing.Point(30, 250);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(985, 200);
            this.statusPanel.TabIndex = 1;
            this.statusPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.statusPanel_Paint);
            // 
            // fingerVerificationPanel
            // 
            this.fingerVerificationPanel.BackColor = System.Drawing.Color.White;
            this.fingerVerificationPanel.Controls.Add(this.fingerprintIcon);
            this.fingerVerificationPanel.Controls.Add(this.verificationLabel);
            this.fingerVerificationPanel.Location = new System.Drawing.Point(15, 15);
            this.fingerVerificationPanel.Name = "fingerVerificationPanel";
            this.fingerVerificationPanel.Size = new System.Drawing.Size(260, 170);
            this.fingerVerificationPanel.TabIndex = 0;
            this.fingerVerificationPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.fingerVerificationPanel_Paint);
            // 
            // fingerprintIcon
            // 
            this.fingerprintIcon.Image = global::VotingSystem.Properties.Resources.ff;
            this.fingerprintIcon.Location = new System.Drawing.Point(38, 3);
            this.fingerprintIcon.Name = "fingerprintIcon";
            this.fingerprintIcon.Size = new System.Drawing.Size(172, 117);
            this.fingerprintIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fingerprintIcon.TabIndex = 1;
            this.fingerprintIcon.TabStop = false;
            this.fingerprintIcon.Click += new System.EventHandler(this.fingerprintIcon_Click);
            // 
            // verificationLabel
            // 
            this.verificationLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.verificationLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.verificationLabel.Location = new System.Drawing.Point(10, 110);
            this.verificationLabel.Name = "verificationLabel";
            this.verificationLabel.Size = new System.Drawing.Size(240, 50);
            this.verificationLabel.TabIndex = 0;
            this.verificationLabel.Text = "Fingerprint Verified";
            this.verificationLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.verificationLabel.Click += new System.EventHandler(this.verificationLabel_Click);
            // 
            // votingStatusPanel
            // 
            this.votingStatusPanel.BackColor = System.Drawing.Color.White;
            this.votingStatusPanel.Controls.Add(this.votingIcon);
            this.votingStatusPanel.Controls.Add(this.votingStatusLabel);
            this.votingStatusPanel.Location = new System.Drawing.Point(295, 15);
            this.votingStatusPanel.Name = "votingStatusPanel";
            this.votingStatusPanel.Size = new System.Drawing.Size(261, 170);
            this.votingStatusPanel.TabIndex = 1;
            this.votingStatusPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.votingStatusPanel_Paint);
            // 
            // votingIcon
            // 
            this.votingIcon.Image = global::VotingSystem.Properties.Resources.team_16399425;
            this.votingIcon.Location = new System.Drawing.Point(35, 3);
            this.votingIcon.Name = "votingIcon";
            this.votingIcon.Size = new System.Drawing.Size(182, 117);
            this.votingIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.votingIcon.TabIndex = 1;
            this.votingIcon.TabStop = false;
            this.votingIcon.Click += new System.EventHandler(this.votingIcon_Click);
            // 
            // votingStatusLabel
            // 
            this.votingStatusLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.votingStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.votingStatusLabel.Location = new System.Drawing.Point(20, 110);
            this.votingStatusLabel.Name = "votingStatusLabel";
            this.votingStatusLabel.Size = new System.Drawing.Size(240, 50);
            this.votingStatusLabel.TabIndex = 0;
            this.votingStatusLabel.Text = "Ready to Vote";
            this.votingStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.votingStatusLabel.Click += new System.EventHandler(this.votingStatusLabel_Click);
            // 
            // timePanel
            // 
            this.timePanel.BackColor = System.Drawing.Color.White;
            this.timePanel.Controls.Add(this.clockIcon);
            this.timePanel.Controls.Add(this.timeRemainingLabel);
            this.timePanel.Location = new System.Drawing.Point(575, 15);
            this.timePanel.Name = "timePanel";
            this.timePanel.Size = new System.Drawing.Size(392, 170);
            this.timePanel.TabIndex = 2;
            this.timePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.timePanel_Paint);
            // 
            // clockIcon
            // 
            this.clockIcon.Image = global::VotingSystem.Properties.Resources.deadline_text_written_chalkboard_with_alarm_clock;
            this.clockIcon.Location = new System.Drawing.Point(33, 3);
            this.clockIcon.Name = "clockIcon";
            this.clockIcon.Size = new System.Drawing.Size(193, 123);
            this.clockIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.clockIcon.TabIndex = 1;
            this.clockIcon.TabStop = false;
            this.clockIcon.Click += new System.EventHandler(this.clockIcon_Click);
            // 
            // timeRemainingLabel
            // 
            this.timeRemainingLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.timeRemainingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.timeRemainingLabel.Location = new System.Drawing.Point(10, 123);
            this.timeRemainingLabel.Name = "timeRemainingLabel";
            this.timeRemainingLabel.Size = new System.Drawing.Size(379, 37);
            this.timeRemainingLabel.TabIndex = 0;
            this.timeRemainingLabel.Text = " Hours Remaining";
            this.timeRemainingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.timeRemainingLabel.Click += new System.EventHandler(this.timeRemainingLabel_Click);
            // 
            // welcomeMessagePanel
            // 
            this.welcomeMessagePanel.Controls.Add(this.welcomeMessageLabel);
            this.welcomeMessagePanel.Controls.Add(this.userPictureBox);
            this.welcomeMessagePanel.Location = new System.Drawing.Point(30, 30);
            this.welcomeMessagePanel.Name = "welcomeMessagePanel";
            this.welcomeMessagePanel.Size = new System.Drawing.Size(850, 180);
            this.welcomeMessagePanel.TabIndex = 0;
            this.welcomeMessagePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.welcomeMessagePanel_Paint);
            // 
            // welcomeMessageLabel
            // 
            this.welcomeMessageLabel.AutoSize = true;
            this.welcomeMessageLabel.Font = new System.Drawing.Font("Harlow Solid Italic", 26F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeMessageLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.welcomeMessageLabel.Location = new System.Drawing.Point(413, 63);
            this.welcomeMessageLabel.Name = "welcomeMessageLabel";
            this.welcomeMessageLabel.Size = new System.Drawing.Size(388, 65);
            this.welcomeMessageLabel.TabIndex = 1;
            this.welcomeMessageLabel.Text = "Welcome, Voter";
            this.welcomeMessageLabel.Click += new System.EventHandler(this.welcomeMessageLabel_Click);
            // 
            // userPictureBox
            // 
            this.userPictureBox.Image = global::VotingSystem.Properties.Resources.images__2_;
            this.userPictureBox.Location = new System.Drawing.Point(15, 3);
            this.userPictureBox.Name = "userPictureBox";
            this.userPictureBox.Size = new System.Drawing.Size(332, 174);
            this.userPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.userPictureBox.TabIndex = 0;
            this.userPictureBox.TabStop = false;
            this.userPictureBox.Click += new System.EventHandler(this.userPictureBox_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.dateTimeLabel);
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(250, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1106, 80);
            this.headerPanel.TabIndex = 1;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.headerPanel_Paint);
            // 
            // dateTimeLabel
            // 
            this.dateTimeLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimeLabel.AutoSize = true;
            this.dateTimeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dateTimeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dateTimeLabel.Location = new System.Drawing.Point(865, 35);
            this.dateTimeLabel.Name = "dateTimeLabel";
            this.dateTimeLabel.Size = new System.Drawing.Size(221, 28);
            this.dateTimeLabel.TabIndex = 1;
            this.dateTimeLabel.Text = "May 3, 2025 - 10:30 AM";
            this.dateTimeLabel.Click += new System.EventHandler(this.dateTimeLabel_Click);
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.headerLabel.Location = new System.Drawing.Point(25, 22);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(274, 45);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Voter Dashboard";
            this.headerLabel.Click += new System.EventHandler(this.headerLabel_Click);
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.sidebarPanel.Controls.Add(this.fingerPrintButton);
            this.sidebarPanel.Controls.Add(this.logoutButton);
            this.sidebarPanel.Controls.Add(this.dashboardButton);
            this.sidebarPanel.Controls.Add(this.logoPanel);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(250, 700);
            this.sidebarPanel.TabIndex = 0;
            this.sidebarPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.sidebarPanel_Paint);
            // 
            // fingerPrintButton
            // 
            this.fingerPrintButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fingerPrintButton.FlatAppearance.BorderSize = 0;
            this.fingerPrintButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fingerPrintButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.fingerPrintButton.ForeColor = System.Drawing.Color.White;
            this.fingerPrintButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fingerPrintButton.Location = new System.Drawing.Point(3, 236);
            this.fingerPrintButton.Name = "fingerPrintButton";
            this.fingerPrintButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.fingerPrintButton.Size = new System.Drawing.Size(250, 55);
            this.fingerPrintButton.TabIndex = 5;
            this.fingerPrintButton.Text = "FINGERPRINT";
            this.fingerPrintButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fingerPrintButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.fingerPrintButton.UseVisualStyleBackColor = true;
            this.fingerPrintButton.Click += new System.EventHandler(this.button1_Click);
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
            this.logoutButton.Location = new System.Drawing.Point(0, 645);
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
            // dashboardButton
            // 
            this.dashboardButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dashboardButton.FlatAppearance.BorderSize = 0;
            this.dashboardButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dashboardButton.ForeColor = System.Drawing.Color.White;
            this.dashboardButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashboardButton.Location = new System.Drawing.Point(3, 151);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.dashboardButton.Size = new System.Drawing.Size(244, 55);
            this.dashboardButton.TabIndex = 1;
            this.dashboardButton.Text = "   DASHBOARD";
            this.dashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashboardButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.dashboardButton.UseVisualStyleBackColor = true;
            this.dashboardButton.Click += new System.EventHandler(this.dashboardButton_Click);
            // 
            // logoPanel
            // 
            this.logoPanel.Controls.Add(this.logoLabel);
            this.logoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.logoPanel.Location = new System.Drawing.Point(0, 0);
            this.logoPanel.Name = "logoPanel";
            this.logoPanel.Size = new System.Drawing.Size(250, 120);
            this.logoPanel.TabIndex = 0;
            this.logoPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.logoPanel_Paint);
            // 
            // logoLabel
            // 
            this.logoLabel.AutoSize = true;
            this.logoLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.logoLabel.ForeColor = System.Drawing.Color.White;
            this.logoLabel.Location = new System.Drawing.Point(81, 40);
            this.logoLabel.Name = "logoLabel";
            this.logoLabel.Size = new System.Drawing.Size(83, 48);
            this.logoLabel.TabIndex = 0;
            this.logoLabel.Text = "FVS";
            this.logoLabel.Click += new System.EventHandler(this.logoLabel_Click);
            // 
            // VoterDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1356, 700);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VoterDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fingerprint Voting System - Voter Dashboard";
            this.Load += new System.EventHandler(this.VoterDashboard_Load);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.welcomePanel.ResumeLayout(false);
            this.statusPanel.ResumeLayout(false);
            this.fingerVerificationPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fingerprintIcon)).EndInit();
            this.votingStatusPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.votingIcon)).EndInit();
            this.timePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.clockIcon)).EndInit();
            this.welcomeMessagePanel.ResumeLayout(false);
            this.welcomeMessagePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userPictureBox)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.sidebarPanel.ResumeLayout(false);
            this.logoPanel.ResumeLayout(false);
            this.logoPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Panel logoPanel;
        private System.Windows.Forms.Label logoLabel;
        private System.Windows.Forms.Button dashboardButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Label dateTimeLabel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel welcomePanel;
        private System.Windows.Forms.Panel welcomeMessagePanel;
        private System.Windows.Forms.PictureBox userPictureBox;
        private System.Windows.Forms.Label welcomeMessageLabel;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Panel fingerVerificationPanel;
        private System.Windows.Forms.PictureBox fingerprintIcon;
        private System.Windows.Forms.Label verificationLabel;
        private System.Windows.Forms.Panel votingStatusPanel;
        private System.Windows.Forms.PictureBox votingIcon;
        private System.Windows.Forms.Label votingStatusLabel;
        private System.Windows.Forms.Panel timePanel;
        private System.Windows.Forms.PictureBox clockIcon;
        private System.Windows.Forms.Label timeRemainingLabel;
        private System.Windows.Forms.Button fingerPrintButton;
    }
}