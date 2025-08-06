namespace VotingSystem
{
    partial class fingerPrint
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
            this.scannerStatusLabel = new System.Windows.Forms.Label();
            this.fingerprintPanel = new System.Windows.Forms.Panel();
            this.fingerprintPictureBox = new System.Windows.Forms.PictureBox();
            this.scanButton = new System.Windows.Forms.Button();
            this.instructionsPanel = new System.Windows.Forms.Panel();
            this.instructionsLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerLabel = new System.Windows.Forms.Label();
            this.fingerprintIconPictureBox = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.mainPanel.SuspendLayout();
            this.fingerprintPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fingerprintPictureBox)).BeginInit();
            this.instructionsPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fingerprintIconPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.mainPanel.Controls.Add(this.button1);
            this.mainPanel.Controls.Add(this.scannerStatusLabel);
            this.mainPanel.Controls.Add(this.fingerprintPanel);
            this.mainPanel.Controls.Add(this.scanButton);
            this.mainPanel.Controls.Add(this.instructionsPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(20);
            this.mainPanel.Size = new System.Drawing.Size(1197, 651);
            this.mainPanel.TabIndex = 0;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // scannerStatusLabel
            // 
            this.scannerStatusLabel.AutoSize = true;
            this.scannerStatusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.scannerStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.scannerStatusLabel.Location = new System.Drawing.Point(340, 470);
            this.scannerStatusLabel.Name = "scannerStatusLabel";
            this.scannerStatusLabel.Size = new System.Drawing.Size(426, 28);
            this.scannerStatusLabel.TabIndex = 4;
            this.scannerStatusLabel.Text = "Scanner ready. Place your finger on the scanner.";
            // 
            // fingerprintPanel
            // 
            this.fingerprintPanel.BackColor = System.Drawing.Color.White;
            this.fingerprintPanel.Controls.Add(this.fingerprintPictureBox);
            this.fingerprintPanel.Location = new System.Drawing.Point(431, 284);
            this.fingerprintPanel.Name = "fingerprintPanel";
            this.fingerprintPanel.Size = new System.Drawing.Size(200, 170);
            this.fingerprintPanel.TabIndex = 3;
            // 
            // fingerprintPictureBox
            // 
            this.fingerprintPictureBox.Location = new System.Drawing.Point(25, 25);
            this.fingerprintPictureBox.Name = "fingerprintPictureBox";
            this.fingerprintPictureBox.Size = new System.Drawing.Size(150, 120);
            this.fingerprintPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fingerprintPictureBox.TabIndex = 0;
            this.fingerprintPictureBox.TabStop = false;
            this.fingerprintPictureBox.Click += new System.EventHandler(this.fingerprintPictureBox_Click);
            // 
            // scanButton
            // 
            this.scanButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.scanButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.scanButton.FlatAppearance.BorderSize = 0;
            this.scanButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scanButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.scanButton.ForeColor = System.Drawing.Color.White;
            this.scanButton.Location = new System.Drawing.Point(387, 536);
            this.scanButton.Name = "scanButton";
            this.scanButton.Size = new System.Drawing.Size(300, 50);
            this.scanButton.TabIndex = 2;
            this.scanButton.Text = "SCAN FINGERPRINT";
            this.scanButton.UseVisualStyleBackColor = false;
            this.scanButton.Click += new System.EventHandler(this.scanButton_Click);
            // 
            // instructionsPanel
            // 
            this.instructionsPanel.BackColor = System.Drawing.Color.White;
            this.instructionsPanel.Controls.Add(this.instructionsLabel);
            this.instructionsPanel.Location = new System.Drawing.Point(23, 140);
            this.instructionsPanel.Name = "instructionsPanel";
            this.instructionsPanel.Size = new System.Drawing.Size(828, 120);
            this.instructionsPanel.TabIndex = 1;
            // 
            // instructionsLabel
            // 
            this.instructionsLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.instructionsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.instructionsLabel.Location = new System.Drawing.Point(44, 22);
            this.instructionsLabel.Name = "instructionsLabel";
            this.instructionsLabel.Size = new System.Drawing.Size(720, 80);
            this.instructionsLabel.TabIndex = 0;
            this.instructionsLabel.Text = "Please place your finger on the scanner below. Make sure your finger is clean and" +
    " dry for the best results. Press the button to start scanning once your finger i" +
    "s positioned correctly.";
            this.instructionsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(146)))));
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Controls.Add(this.fingerprintIconPictureBox);
            this.headerPanel.Location = new System.Drawing.Point(262, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(909, 134);
            this.headerPanel.TabIndex = 0;
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(204, 37);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(638, 45);
            this.headerLabel.TabIndex = 1;
            this.headerLabel.Text = "WELCOME VOTERS - SCAN YOUR FINGER";
            this.headerLabel.Click += new System.EventHandler(this.headerLabel_Click);
            // 
            // fingerprintIconPictureBox
            // 
            this.fingerprintIconPictureBox.Image = global::VotingSystem.Properties.Resources.images;
            this.fingerprintIconPictureBox.Location = new System.Drawing.Point(3, 3);
            this.fingerprintIconPictureBox.Name = "fingerprintIconPictureBox";
            this.fingerprintIconPictureBox.Size = new System.Drawing.Size(195, 128);
            this.fingerprintIconPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fingerprintIconPictureBox.TabIndex = 0;
            this.fingerprintIconPictureBox.TabStop = false;
            this.fingerprintIconPictureBox.Click += new System.EventHandler(this.fingerprintIconPictureBox_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(56, 582);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 46);
            this.button1.TabIndex = 1;
            this.button1.Text = "BACK";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // fingerPrint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1197, 651);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fingerPrint";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fingerprint Verification";
            this.Load += new System.EventHandler(this.fingerPrint_Load);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.fingerprintPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fingerprintPictureBox)).EndInit();
            this.instructionsPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fingerprintIconPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.PictureBox fingerprintIconPictureBox;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Panel instructionsPanel;
        private System.Windows.Forms.Label instructionsLabel;
        private System.Windows.Forms.Button scanButton;
        private System.Windows.Forms.Panel fingerprintPanel;
        private System.Windows.Forms.PictureBox fingerprintPictureBox;
        private System.Windows.Forms.Label scannerStatusLabel;
        private System.Windows.Forms.Button button1;
    }

}