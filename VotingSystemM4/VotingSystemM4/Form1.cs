using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VotingSystemM4
{
    public partial class MainMenu : Form
    {
        string connectionString =
        "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=VotingDB;Trusted_Connection=True;";
        public MainMenu()
        {
            InitializeComponent();
        }

        private void UpdateStartVotingState()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT IsActive FROM ElectionStatus WHERE Id = 1";
                SqlCommand cmd = new SqlCommand(query, conn);

                bool isActive = Convert.ToBoolean(cmd.ExecuteScalar());

                startVotingBox.Enabled = isActive;
            }
        }

        /* =====================================================
                         VOTER LOGIN
      ===================================================== */
        private void startVotingBox_Click(object sender, EventArgs e)
        {
            try
            {
                if (userBox.Text == "" || passBox.Text == "")
                {
                    MessageBox.Show("Please enter username and password.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT Password, VotingStatus
                        FROM Voters
                        WHERE Username = @Username";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", userBox.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (!reader.Read())
                    {
                        MessageBox.Show("User not found.");
                        return;
                    }

                    string dbPassword = reader["Password"].ToString();
                    bool hasVoted = Convert.ToBoolean(reader["VotingStatus"]);

                    if (dbPassword != passBox.Text)
                    {
                        MessageBox.Show("Incorrect password.");
                        return;
                    }

                    if (hasVoted)
                    {
                        MessageBox.Show("You have already voted.");
                        return;
                    }

                    // OPEN BALLOT FORM
                    this.Hide();

                    BallotForm ballot = new BallotForm(userBox.Text);
                    ballot.ShowDialog();

                    this.Show();
                    

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
        }

        /* =====================================================
                           ADMIN BUTTON (REDIRECT ONLY)
        ===================================================== */
        private void adminPanel_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();

                adVerForm admin = new adVerForm();
                admin.ShowDialog();

                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open admin panel: " + ex.Message);
            }
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            UpdateStartVotingState();
            CenterPanel();
        }

        private void MainMenu_Activated(object sender, EventArgs e)
        {
            UpdateStartVotingState();
        }

        private void CenterPanel()
        {
            MainMenuPanel.Left = (this.ClientSize.Width - MainMenuPanel.Width) / 2;
            MainMenuPanel.Top = (this.ClientSize.Height - MainMenuPanel.Height) / 2;
        }

        private void MainMenu_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private async void showPass_Click(object sender, EventArgs e)
        {
            passBox.UseSystemPasswordChar = false; // show password

            await Task.Delay(1000); // wait 2 seconds

            passBox.UseSystemPasswordChar = true; // hide again
        }
    }
}
