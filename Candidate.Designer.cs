namespace VotingSystem
{
    partial class Candidate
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
            this.button1 = new System.Windows.Forms.Button();
            this.candidatePanel = new System.Windows.Forms.Panel();
            this.pictureButton = new System.Windows.Forms.Button();
            this.registerButton = new System.Windows.Forms.Button();
            this.photoPictureBox = new System.Windows.Forms.PictureBox();
            this.photoLabel = new System.Windows.Forms.Label();
            this.coursePanel = new System.Windows.Forms.Panel();
            this.courseTextBox = new System.Windows.Forms.TextBox();
            this.courseLabel = new System.Windows.Forms.Label();
            this.namePanel = new System.Windows.Forms.Panel();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.refNoPanel = new System.Windows.Forms.Panel();
            this.refNoTextBox = new System.Windows.Forms.TextBox();
            this.refNoLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerLabel = new System.Windows.Forms.Label();
            this.backButton = new System.Windows.Forms.Button();
            this.mainPanel.SuspendLayout();
            this.candidatePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.photoPictureBox)).BeginInit();
            this.coursePanel.SuspendLayout();
            this.namePanel.SuspendLayout();
            this.refNoPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.mainPanel.Controls.Add(this.button1);
            this.mainPanel.Controls.Add(this.candidatePanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1055, 789);
            this.mainPanel.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Blue;
            this.button1.Location = new System.Drawing.Point(77, 712);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 48);
            this.button1.TabIndex = 2;
            this.button1.Text = "BACK";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // candidatePanel
            // 
            this.candidatePanel.BackColor = System.Drawing.Color.Gainsboro;
            this.candidatePanel.Controls.Add(this.pictureButton);
            this.candidatePanel.Controls.Add(this.registerButton);
            this.candidatePanel.Controls.Add(this.photoPictureBox);
            this.candidatePanel.Controls.Add(this.photoLabel);
            this.candidatePanel.Controls.Add(this.coursePanel);
            this.candidatePanel.Controls.Add(this.namePanel);
            this.candidatePanel.Controls.Add(this.refNoPanel);
            this.candidatePanel.Location = new System.Drawing.Point(150, 120);
            this.candidatePanel.Name = "candidatePanel";
            this.candidatePanel.Size = new System.Drawing.Size(600, 550);
            this.candidatePanel.TabIndex = 1;
            // 
            // pictureButton
            // 
            this.pictureButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.pictureButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureButton.FlatAppearance.BorderSize = 0;
            this.pictureButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pictureButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.pictureButton.ForeColor = System.Drawing.Color.White;
            this.pictureButton.Location = new System.Drawing.Point(420, 352);
            this.pictureButton.Name = "pictureButton";
            this.pictureButton.Size = new System.Drawing.Size(120, 40);
            this.pictureButton.TabIndex = 7;
            this.pictureButton.Text = "BROWSE";
            this.pictureButton.UseVisualStyleBackColor = false;
            this.pictureButton.Click += new System.EventHandler(this.pictureButton_Click);
            // 
            // registerButton
            // 
            this.registerButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.registerButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registerButton.FlatAppearance.BorderSize = 0;
            this.registerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registerButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.registerButton.ForeColor = System.Drawing.Color.White;
            this.registerButton.Location = new System.Drawing.Point(175, 450);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(250, 50);
            this.registerButton.TabIndex = 6;
            this.registerButton.Text = "REGISTER";
            this.registerButton.UseVisualStyleBackColor = false;
            this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            // 
            // photoPictureBox
            // 
            this.photoPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.photoPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.photoPictureBox.Location = new System.Drawing.Point(253, 313);
            this.photoPictureBox.Name = "photoPictureBox";
            this.photoPictureBox.Size = new System.Drawing.Size(122, 107);
            this.photoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.photoPictureBox.TabIndex = 5;
            this.photoPictureBox.TabStop = false;
            this.photoPictureBox.Click += new System.EventHandler(this.photoPictureBox_Click);
            // 
            // photoLabel
            // 
            this.photoLabel.AutoSize = true;
            this.photoLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.photoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.photoLabel.Location = new System.Drawing.Point(145, 352);
            this.photoLabel.Name = "photoLabel";
            this.photoLabel.Size = new System.Drawing.Size(69, 28);
            this.photoLabel.TabIndex = 4;
            this.photoLabel.Text = "Photo:";
            // 
            // coursePanel
            // 
            this.coursePanel.Controls.Add(this.courseTextBox);
            this.coursePanel.Controls.Add(this.courseLabel);
            this.coursePanel.Location = new System.Drawing.Point(100, 220);
            this.coursePanel.Name = "coursePanel";
            this.coursePanel.Size = new System.Drawing.Size(460, 70);
            this.coursePanel.TabIndex = 2;
            // 
            // courseTextBox
            // 
            this.courseTextBox.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.courseTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.courseTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.courseTextBox.Location = new System.Drawing.Point(175, 20);
            this.courseTextBox.Name = "courseTextBox";
            this.courseTextBox.Size = new System.Drawing.Size(265, 30);
            this.courseTextBox.TabIndex = 1;
            this.courseTextBox.TextChanged += new System.EventHandler(this.courseTextBox_TextChanged);
            // 
            // courseLabel
            // 
            this.courseLabel.AutoSize = true;
            this.courseLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.courseLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.courseLabel.Location = new System.Drawing.Point(23, 20);
            this.courseLabel.Name = "courseLabel";
            this.courseLabel.Size = new System.Drawing.Size(76, 28);
            this.courseLabel.TabIndex = 0;
            this.courseLabel.Text = "Course:";
            // 
            // namePanel
            // 
            this.namePanel.Controls.Add(this.nameTextBox);
            this.namePanel.Controls.Add(this.nameLabel);
            this.namePanel.Location = new System.Drawing.Point(100, 150);
            this.namePanel.Name = "namePanel";
            this.namePanel.Size = new System.Drawing.Size(460, 70);
            this.namePanel.TabIndex = 1;
            // 
            // nameTextBox
            // 
            this.nameTextBox.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.nameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nameTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nameTextBox.Location = new System.Drawing.Point(175, 20);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(265, 30);
            this.nameTextBox.TabIndex = 1;
            this.nameTextBox.TextChanged += new System.EventHandler(this.nameTextBox_TextChanged);
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nameLabel.Location = new System.Drawing.Point(31, 22);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(68, 28);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Name:";
            // 
            // refNoPanel
            // 
            this.refNoPanel.Controls.Add(this.refNoTextBox);
            this.refNoPanel.Controls.Add(this.refNoLabel);
            this.refNoPanel.Location = new System.Drawing.Point(100, 80);
            this.refNoPanel.Name = "refNoPanel";
            this.refNoPanel.Size = new System.Drawing.Size(460, 70);
            this.refNoPanel.TabIndex = 0;
            // 
            // refNoTextBox
            // 
            this.refNoTextBox.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.refNoTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.refNoTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.refNoTextBox.Location = new System.Drawing.Point(206, 22);
            this.refNoTextBox.Name = "refNoTextBox";
            this.refNoTextBox.Size = new System.Drawing.Size(234, 30);
            this.refNoTextBox.TabIndex = 1;
            this.refNoTextBox.TextChanged += new System.EventHandler(this.refNoTextBox_TextChanged);
            // 
            // refNoLabel
            // 
            this.refNoLabel.AutoSize = true;
            this.refNoLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.refNoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.refNoLabel.Location = new System.Drawing.Point(23, 22);
            this.refNoLabel.Name = "refNoLabel";
            this.refNoLabel.Size = new System.Drawing.Size(177, 28);
            this.refNoLabel.TabIndex = 0;
            this.refNoLabel.Text = "Reference Number:";
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Controls.Add(this.backButton);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1055, 80);
            this.headerPanel.TabIndex = 0;
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(270, 22);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(440, 45);
            this.headerLabel.TabIndex = 1;
            this.headerLabel.Text = "CANDIDATE REGISTRATION";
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
            // Candidate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 789);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Candidate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Candidate Registration";
            this.mainPanel.ResumeLayout(false);
            this.candidatePanel.ResumeLayout(false);
            this.candidatePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.photoPictureBox)).EndInit();
            this.coursePanel.ResumeLayout(false);
            this.coursePanel.PerformLayout();
            this.namePanel.ResumeLayout(false);
            this.namePanel.PerformLayout();
            this.refNoPanel.ResumeLayout(false);
            this.refNoPanel.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Panel candidatePanel;
        private System.Windows.Forms.Panel refNoPanel;
        private System.Windows.Forms.Label refNoLabel;
        private System.Windows.Forms.TextBox refNoTextBox;
        private System.Windows.Forms.Panel namePanel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Panel coursePanel;
        private System.Windows.Forms.TextBox courseTextBox;
        private System.Windows.Forms.Label courseLabel;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.PictureBox photoPictureBox;
        private System.Windows.Forms.Label photoLabel;
        private System.Windows.Forms.Button pictureButton;
        private System.Windows.Forms.Button button1;
    }
}