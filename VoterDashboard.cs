using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VotingSystem
{
    public partial class VoterDashboard : Form
    {
        private DateTime votingEndTime;
        private Timer countdownTimer;

        public VoterDashboard(DateTime endTime)
        {
            InitializeComponent();

            votingEndTime = endTime; // Weka tarehe ya mwisho toka kwa admin

            countdownTimer = new Timer();
            countdownTimer.Interval = 1000; // kila sekunde
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();
        }


        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login(); // Tengeneza instance ya Login form
            loginForm.Show();              // Onyesha Login form
            this.Hide();
        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard(); // Unda instance ya form ya Dashboard
            dashboardForm.Show();                      // Onyesha form ya Dashboard
            this.Hide();
        }

        private void profileButton_Click(object sender, EventArgs e)
        {
           
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            if (now < votingEndTime)
            {
                TimeSpan remaining = votingEndTime - now;
                timeRemainingLabel.Text = $"Remaining: {remaining.Days} days {remaining.Hours} hours {remaining.Minutes} min {remaining.Seconds} sec";
            }
            else
            {
                timeRemainingLabel.Text = "Time of Voting is finished.";
                countdownTimer.Stop(); // Acha timer
            }
        }



        private void sidebarPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            fingerPrint fingerPrintForm = new fingerPrint();
            fingerPrintForm.Show();
            this.Hide();
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void contentPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void welcomePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void statusPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fingerVerificationPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fingerprintIcon_Click(object sender, EventArgs e)
        {

        }

        private void verificationLabel_Click(object sender, EventArgs e)
        {

        }

        private void votingStatusPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void votingIcon_Click(object sender, EventArgs e)
        {

        }

        private void votingStatusLabel_Click(object sender, EventArgs e)
        {

        }

        private void timePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void clockIcon_Click(object sender, EventArgs e)
        {

        }

        private void timeRemainingLabel_Click(object sender, EventArgs e)
        {

        }

        private void welcomeMessagePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void welcomeMessageLabel_Click(object sender, EventArgs e)
        {

        }

        private void userPictureBox_Click(object sender, EventArgs e)
        {

        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {

        }


        private void Timer1_Tick(object sender, EventArgs e)
        {
            dateTimeLabel.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        


        private void dateTimeLabel_Click(object sender, EventArgs e)
        {

            dateTimeLabel.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void headerLabel_Click(object sender, EventArgs e)
        {

        }

        private void logoPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void logoLabel_Click(object sender, EventArgs e)
        {

        }

        private void VoterDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
