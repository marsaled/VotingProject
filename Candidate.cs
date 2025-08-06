using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace VotingSystem
{
    public partial class Candidate : Form
    {
        string imagePath = "";

        public Candidate()
        {
            InitializeComponent();
        }


        private void registerButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(refNoTextBox.Text) ||
               string.IsNullOrWhiteSpace(nameTextBox.Text) ||
               string.IsNullOrWhiteSpace(courseTextBox.Text) ||
               photoPictureBox.Image == null)
            {
                MessageBox.Show("Please fill in all fields and select a photo.");
                return;
            }

            byte[] photoData;
            using (MemoryStream ms = new MemoryStream())
            {
                photoPictureBox.Image.Save(ms, photoPictureBox.Image.RawFormat);
                photoData = ms.ToArray();
            }

            string connString = "Host=ep-solitary-mode-a8ypv5sf-pooler.eastus2.azure.neon.tech;" +
                                "Port=5432;" +
                                "Username=neondb_owner;" +
                                "Password=npg_cAYaLME9ip3Q;" +
                                "Database=fingerprintvoting;" +
                                "SslMode=Require;" +
                                "Trust Server Certificate=true";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO candidate (ReferenceNo, name, course, photo) VALUES (@ref, @name, @course, @photo)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("ref", refNoTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("name", nameTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("course", courseTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("photo", photoData);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Candidate registered successfully.");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pictureButton_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFileDialog.FileName;
                photoPictureBox.Image = Image.FromFile(imagePath);
            }

        }

        private void ClearForm()
        {
            refNoTextBox.Text = "";
            nameTextBox.Text = "";
            courseTextBox.Text = "";
            photoPictureBox.Image = null;
            imagePath = "";
        }


        private void photoPictureBox_Click(object sender, EventArgs e)
        {

        }

        private void refNoTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void courseTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }
    }
}
