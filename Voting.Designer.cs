namespace VotingSystem
{
    partial class Voting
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.backButton = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerLabel = new System.Windows.Forms.Label();
            this.voteButton = new System.Windows.Forms.Button();
            this.selectedCandidateTextBox = new System.Windows.Forms.TextBox();
            this.selectedCandidatePanel = new System.Windows.Forms.Panel();
            this.selectedCandidateLabel = new System.Windows.Forms.Label();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.usersDataGridView = new System.Windows.Forms.DataGridView();
            this.REFERENCE_NO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NAME = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COURSE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PHOTO = new System.Windows.Forms.DataGridViewImageColumn();
            this.SELECT = new System.Windows.Forms.DataGridViewButtonColumn();
            this.headerPanel.SuspendLayout();
            this.selectedCandidatePanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.usersDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.backButton.FlatAppearance.BorderSize = 0;
            this.backButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.backButton.ForeColor = System.Drawing.Color.White;
            this.backButton.Location = new System.Drawing.Point(25, 12);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(55, 50);
            this.backButton.TabIndex = 0;
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.MediumBlue;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(25, 757);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(144, 68);
            this.button1.TabIndex = 4;
            this.button1.Text = "BACK";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Controls.Add(this.backButton);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1430, 80);
            this.headerPanel.TabIndex = 0;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.headerPanel_Paint);
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Jokerman", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(322, 19);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(849, 58);
            this.headerLabel.TabIndex = 1;
            this.headerLabel.Text = "YOUR DECISION, YOUR POWER - VOTE!";
            this.headerLabel.Click += new System.EventHandler(this.headerLabel_Click);
            // 
            // voteButton
            // 
            this.voteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.voteButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.voteButton.FlatAppearance.BorderSize = 0;
            this.voteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.voteButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.voteButton.ForeColor = System.Drawing.Color.White;
            this.voteButton.Location = new System.Drawing.Point(1158, 752);
            this.voteButton.Name = "voteButton";
            this.voteButton.Size = new System.Drawing.Size(165, 50);
            this.voteButton.TabIndex = 3;
            this.voteButton.Text = "VOTE NOW";
            this.voteButton.UseVisualStyleBackColor = false;
            this.voteButton.Click += new System.EventHandler(this.voteButton_Click);
            // 
            // selectedCandidateTextBox
            // 
            this.selectedCandidateTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.selectedCandidateTextBox.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.selectedCandidateTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.selectedCandidateTextBox.Location = new System.Drawing.Point(180, 12);
            this.selectedCandidateTextBox.Name = "selectedCandidateTextBox";
            this.selectedCandidateTextBox.ReadOnly = true;
            this.selectedCandidateTextBox.Size = new System.Drawing.Size(485, 30);
            this.selectedCandidateTextBox.TabIndex = 1;
            this.selectedCandidateTextBox.TextChanged += new System.EventHandler(this.selectedCandidateTextBox_TextChanged);
            // 
            // selectedCandidatePanel
            // 
            this.selectedCandidatePanel.Controls.Add(this.selectedCandidateTextBox);
            this.selectedCandidatePanel.Controls.Add(this.selectedCandidateLabel);
            this.selectedCandidatePanel.Location = new System.Drawing.Point(460, 760);
            this.selectedCandidatePanel.Name = "selectedCandidatePanel";
            this.selectedCandidatePanel.Size = new System.Drawing.Size(668, 50);
            this.selectedCandidatePanel.TabIndex = 2;
            this.selectedCandidatePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.selectedCandidatePanel_Paint);
            // 
            // selectedCandidateLabel
            // 
            this.selectedCandidateLabel.AutoSize = true;
            this.selectedCandidateLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.selectedCandidateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.selectedCandidateLabel.Location = new System.Drawing.Point(19, 12);
            this.selectedCandidateLabel.Name = "selectedCandidateLabel";
            this.selectedCandidateLabel.Size = new System.Drawing.Size(155, 30);
            this.selectedCandidateLabel.TabIndex = 0;
            this.selectedCandidateLabel.Text = "Your Selection:";
            this.selectedCandidateLabel.Click += new System.EventHandler(this.selectedCandidateLabel_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.Silver;
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.voteButton);
            this.mainPanel.Controls.Add(this.button1);
            this.mainPanel.Controls.Add(this.selectedCandidatePanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainPanel.ForeColor = System.Drawing.Color.White;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1430, 837);
            this.mainPanel.TabIndex = 1;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.Silver;
            this.contentPanel.Controls.Add(this.usersDataGridView);
            this.contentPanel.Location = new System.Drawing.Point(70, 123);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1348, 529);
            this.contentPanel.TabIndex = 1;
            this.contentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.contentPanel_Paint);
            // 
            // usersDataGridView
            // 
            this.usersDataGridView.AllowUserToAddRows = false;
            this.usersDataGridView.AllowUserToDeleteRows = false;
            this.usersDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.usersDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.usersDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.usersDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.usersDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.usersDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.usersDataGridView.ColumnHeadersHeight = 50;
            this.usersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.usersDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.REFERENCE_NO,
            this.NAME,
            this.COURSE,
            this.PHOTO,
            this.SELECT});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(123)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.usersDataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            this.usersDataGridView.EnableHeadersVisualStyles = false;
            this.usersDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.usersDataGridView.Location = new System.Drawing.Point(94, 133);
            this.usersDataGridView.MultiSelect = false;
            this.usersDataGridView.Name = "usersDataGridView";
            this.usersDataGridView.ReadOnly = true;
            this.usersDataGridView.RowHeadersVisible = false;
            this.usersDataGridView.RowHeadersWidth = 62;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            this.usersDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.usersDataGridView.RowTemplate.Height = 40;
            this.usersDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.usersDataGridView.Size = new System.Drawing.Size(1083, 366);
            this.usersDataGridView.TabIndex = 5;
            this.usersDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.usersDataGridView_CellContentClick);
            // 
            // REFERENCE_NO
            // 
            this.REFERENCE_NO.HeaderText = "REFERENCE_NO";
            this.REFERENCE_NO.MinimumWidth = 8;
            this.REFERENCE_NO.Name = "REFERENCE_NO";
            this.REFERENCE_NO.ReadOnly = true;
            this.REFERENCE_NO.Width = 150;
            // 
            // NAME
            // 
            this.NAME.HeaderText = "NAME";
            this.NAME.MinimumWidth = 8;
            this.NAME.Name = "NAME";
            this.NAME.ReadOnly = true;
            this.NAME.Width = 150;
            // 
            // COURSE
            // 
            this.COURSE.HeaderText = "COURSE";
            this.COURSE.MinimumWidth = 8;
            this.COURSE.Name = "COURSE";
            this.COURSE.ReadOnly = true;
            this.COURSE.Width = 150;
            // 
            // PHOTO
            // 
            this.PHOTO.HeaderText = "PHOTO";
            this.PHOTO.MinimumWidth = 8;
            this.PHOTO.Name = "PHOTO";
            this.PHOTO.ReadOnly = true;
            this.PHOTO.Width = 150;
            // 
            // SELECT
            // 
            this.SELECT.HeaderText = "SELECT";
            this.SELECT.MinimumWidth = 8;
            this.SELECT.Name = "SELECT";
            this.SELECT.ReadOnly = true;
            this.SELECT.Width = 150;
            // 
            // Voting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1430, 837);
            this.Controls.Add(this.mainPanel);
            this.Name = "Voting";
            this.Text = "Voting";
            this.Load += new System.EventHandler(this.Voting_Load_1);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.selectedCandidatePanel.ResumeLayout(false);
            this.selectedCandidatePanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.usersDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Button voteButton;
        private System.Windows.Forms.TextBox selectedCandidateTextBox;
        private System.Windows.Forms.Panel selectedCandidatePanel;
        private System.Windows.Forms.Label selectedCandidateLabel;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.DataGridView usersDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn REFERENCE_NO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NAME;
        private System.Windows.Forms.DataGridViewTextBoxColumn COURSE;
        private System.Windows.Forms.DataGridViewImageColumn PHOTO;
        private System.Windows.Forms.DataGridViewButtonColumn SELECT;
    }
}