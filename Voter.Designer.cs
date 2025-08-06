namespace VotingSystem
{
    partial class Voter
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.regNoLabel = new System.Windows.Forms.Label();
            this.regNoTextBox = new System.Windows.Forms.TextBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.emailLabel = new System.Windows.Forms.Label();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.phoneTextBox = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.confirmpassLabel = new System.Windows.Forms.Label();
            this.confirmpassTextBox = new System.Windows.Forms.TextBox();
            this.fingerprintLabel = new System.Windows.Forms.Label();
            this.FingerPrintTextBox = new System.Windows.Forms.TextBox();
            this.enrollRadioButton = new System.Windows.Forms.RadioButton();
            this.verifyRadioButton = new System.Windows.Forms.RadioButton();
            this.captureFingerprintButton = new System.Windows.Forms.Button();
            this.registrationButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.titleLabel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(2, -3);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(1407, 87);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "🗳️ Voter Registration";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleLabel.Click += new System.EventHandler(this.titleLabel_Click);
            // 
            // regNoLabel
            // 
            this.regNoLabel.AutoSize = true;
            this.regNoLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.regNoLabel.Location = new System.Drawing.Point(73, 102);
            this.regNoLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.regNoLabel.Name = "regNoLabel";
            this.regNoLabel.Size = new System.Drawing.Size(105, 32);
            this.regNoLabel.TabIndex = 1;
            this.regNoLabel.Text = "Reg No:";
            // 
            // regNoTextBox
            // 
            this.regNoTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.regNoTextBox.Location = new System.Drawing.Point(79, 150);
            this.regNoTextBox.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.regNoTextBox.Name = "regNoTextBox";
            this.regNoTextBox.Size = new System.Drawing.Size(312, 31);
            this.regNoTextBox.TabIndex = 2;
            this.regNoTextBox.TextChanged += new System.EventHandler(this.regNoTextBox_TextChanged);
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLabel.Location = new System.Drawing.Point(537, 102);
            this.nameLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(129, 32);
            this.nameLabel.TabIndex = 3;
            this.nameLabel.Text = "FullName:";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nameTextBox.Location = new System.Drawing.Point(542, 150);
            this.nameTextBox.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(312, 31);
            this.nameTextBox.TabIndex = 4;
            this.nameTextBox.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailLabel.Location = new System.Drawing.Point(959, 102);
            this.emailLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(83, 32);
            this.emailLabel.TabIndex = 5;
            this.emailLabel.Text = "Email:";
            // 
            // emailTextBox
            // 
            this.emailTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.emailTextBox.Location = new System.Drawing.Point(965, 150);
            this.emailTextBox.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(264, 31);
            this.emailTextBox.TabIndex = 6;
            this.emailTextBox.TextChanged += new System.EventHandler(this.emailTextBox_TextChanged);
            // 
            // phoneLabel
            // 
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phoneLabel.Location = new System.Drawing.Point(99, 243);
            this.phoneLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.Size = new System.Drawing.Size(93, 32);
            this.phoneLabel.TabIndex = 7;
            this.phoneLabel.Text = "Phone:";
            // 
            // phoneTextBox
            // 
            this.phoneTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.phoneTextBox.Location = new System.Drawing.Point(79, 289);
            this.phoneTextBox.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.phoneTextBox.Name = "phoneTextBox";
            this.phoneTextBox.Size = new System.Drawing.Size(312, 31);
            this.phoneTextBox.TabIndex = 8;
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordLabel.Location = new System.Drawing.Point(537, 243);
            this.passwordLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(129, 32);
            this.passwordLabel.TabIndex = 9;
            this.passwordLabel.Text = "Password:";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.passwordTextBox.Location = new System.Drawing.Point(542, 289);
            this.passwordTextBox.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.PasswordChar = '●';
            this.passwordTextBox.Size = new System.Drawing.Size(312, 31);
            this.passwordTextBox.TabIndex = 10;
            this.passwordTextBox.TextChanged += new System.EventHandler(this.passwordTextBox_TextChanged);
            // 
            // confirmpassLabel
            // 
            this.confirmpassLabel.AutoSize = true;
            this.confirmpassLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmpassLabel.Location = new System.Drawing.Point(959, 233);
            this.confirmpassLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.confirmpassLabel.Name = "confirmpassLabel";
            this.confirmpassLabel.Size = new System.Drawing.Size(229, 32);
            this.confirmpassLabel.TabIndex = 11;
            this.confirmpassLabel.Text = "Confirm Password:";
            // 
            // confirmpassTextBox
            // 
            this.confirmpassTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.confirmpassTextBox.Location = new System.Drawing.Point(965, 289);
            this.confirmpassTextBox.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.confirmpassTextBox.Name = "confirmpassTextBox";
            this.confirmpassTextBox.PasswordChar = '●';
            this.confirmpassTextBox.Size = new System.Drawing.Size(264, 31);
            this.confirmpassTextBox.TabIndex = 12;
            this.confirmpassTextBox.TextChanged += new System.EventHandler(this.confirmpassTextBox_TextChanged);
            // 
            // fingerprintLabel
            // 
            this.fingerprintLabel.AutoSize = true;
            this.fingerprintLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fingerprintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.fingerprintLabel.Location = new System.Drawing.Point(74, 451);
            this.fingerprintLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.fingerprintLabel.Name = "fingerprintLabel";
            this.fingerprintLabel.Size = new System.Drawing.Size(223, 32);
            this.fingerprintLabel.TabIndex = 13;
            this.fingerprintLabel.Text = "👆 Fingerprint ID:";
            this.fingerprintLabel.Click += new System.EventHandler(this.fingerprintLabel_Click);
            // 
            // FingerPrintTextBox
            // 
            this.FingerPrintTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FingerPrintTextBox.Location = new System.Drawing.Point(67, 494);
            this.FingerPrintTextBox.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.FingerPrintTextBox.Name = "FingerPrintTextBox";
            this.FingerPrintTextBox.Size = new System.Drawing.Size(222, 31);
            this.FingerPrintTextBox.TabIndex = 14;
            // 
            // enrollRadioButton
            // 
            this.enrollRadioButton.AutoSize = true;
            this.enrollRadioButton.Checked = true;
            this.enrollRadioButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enrollRadioButton.Location = new System.Drawing.Point(504, 489);
            this.enrollRadioButton.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.enrollRadioButton.Name = "enrollRadioButton";
            this.enrollRadioButton.Size = new System.Drawing.Size(188, 36);
            this.enrollRadioButton.TabIndex = 15;
            this.enrollRadioButton.TabStop = true;
            this.enrollRadioButton.Text = "📝 New Print";
            this.enrollRadioButton.UseVisualStyleBackColor = true;
            this.enrollRadioButton.CheckedChanged += new System.EventHandler(this.enrollRadioButton_CheckedChanged);
            // 
            // verifyRadioButton
            // 
            this.verifyRadioButton.AutoSize = true;
            this.verifyRadioButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.verifyRadioButton.Location = new System.Drawing.Point(504, 533);
            this.verifyRadioButton.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.verifyRadioButton.Name = "verifyRadioButton";
            this.verifyRadioButton.Size = new System.Drawing.Size(200, 36);
            this.verifyRadioButton.TabIndex = 16;
            this.verifyRadioButton.Text = "🔍 Verify Print";
            this.verifyRadioButton.UseVisualStyleBackColor = true;
            this.verifyRadioButton.CheckedChanged += new System.EventHandler(this.verifyRadioButton_CheckedChanged);
            // 
            // captureFingerprintButton
            // 
            this.captureFingerprintButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.captureFingerprintButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.captureFingerprintButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.captureFingerprintButton.ForeColor = System.Drawing.Color.White;
            this.captureFingerprintButton.Location = new System.Drawing.Point(760, 494);
            this.captureFingerprintButton.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.captureFingerprintButton.Name = "captureFingerprintButton";
            this.captureFingerprintButton.Size = new System.Drawing.Size(236, 52);
            this.captureFingerprintButton.TabIndex = 17;
            this.captureFingerprintButton.Text = "📷 Capture Print";
            this.captureFingerprintButton.UseVisualStyleBackColor = false;
            this.captureFingerprintButton.Click += new System.EventHandler(this.captureFingerprintButton_Click);
            // 
            // registrationButton
            // 
            this.registrationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.registrationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registrationButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.registrationButton.ForeColor = System.Drawing.Color.White;
            this.registrationButton.Location = new System.Drawing.Point(529, 631);
            this.registrationButton.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.registrationButton.Name = "registrationButton";
            this.registrationButton.Size = new System.Drawing.Size(236, 52);
            this.registrationButton.TabIndex = 18;
            this.registrationButton.Text = "✅ Register Voter";
            this.registrationButton.UseVisualStyleBackColor = false;
            this.registrationButton.Click += new System.EventHandler(this.registrationButton_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.statusLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusLabel.ForeColor = System.Drawing.Color.Black;
            this.statusLabel.Location = new System.Drawing.Point(228, 350);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(689, 58);
            this.statusLabel.TabIndex = 19;
            this.statusLabel.Text = "ℹ️ Select fingerprint mode and click  \'Capture Print\'  to scan fingerprint";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Click += new System.EventHandler(this.statusLabel_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Blue;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(105, 705);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(109, 55);
            this.button1.TabIndex = 20;
            this.button1.Text = "BACK";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Voter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1412, 804);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.registrationButton);
            this.Controls.Add(this.captureFingerprintButton);
            this.Controls.Add(this.verifyRadioButton);
            this.Controls.Add(this.enrollRadioButton);
            this.Controls.Add(this.FingerPrintTextBox);
            this.Controls.Add(this.fingerprintLabel);
            this.Controls.Add(this.confirmpassTextBox);
            this.Controls.Add(this.confirmpassLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.phoneTextBox);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.regNoTextBox);
            this.Controls.Add(this.regNoLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximizeBox = false;
            this.Name = "Voter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Voter Registration";
            this.Load += new System.EventHandler(this.Voter_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label regNoLabel;
        private System.Windows.Forms.TextBox regNoTextBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.Label phoneLabel;
        private System.Windows.Forms.TextBox phoneTextBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Label confirmpassLabel;
        private System.Windows.Forms.TextBox confirmpassTextBox;
        private System.Windows.Forms.Label fingerprintLabel;
        private System.Windows.Forms.TextBox FingerPrintTextBox;
        private System.Windows.Forms.RadioButton enrollRadioButton;
        private System.Windows.Forms.RadioButton verifyRadioButton;
        private System.Windows.Forms.Button captureFingerprintButton;
        private System.Windows.Forms.Button registrationButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button button1;
    }
}