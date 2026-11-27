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

namespace VotingSystemM4
{
    public partial class adVerForm : Form
    {
        string connectionString =
       "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=VotingDB;Trusted_Connection=True;";
        private bool isVerified = false;
        public adVerForm()
        {
            InitializeComponent();
            LockAllControls();
        }
        /* =====================================================
                         ON LOAD (LOCK EVERYTHING)
         ===================================================== */
        private void LockAllControls()
        {
            startElectionsBut.Enabled = false;
            stopElectionsBut.Enabled = false;
            configureCandidatesBut.Enabled = false;
            configureVotersBut.Enabled = false;
            viewResultsBut.Enabled = false;
        }

        /* =====================================================
                        VERIFY ADMIN
        ===================================================== */
        private void verifyBut_Click(object sender, EventArgs e)
        {
            if (adminUserBox.Text == "cpe" && adminPassBox.Text == "cpe123")
            {
                MessageBox.Show("Admin Verified!");

                isVerified = true;

                LoadElectionState();
            }
            else
            {
                MessageBox.Show("Invalid admin credentials.");
            }
        }

        /* =====================================================
                        LOAD ELECTION STATE FROM SQL
        ===================================================== */
        private void LoadElectionState()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT IsActive FROM ElectionStatus WHERE Id = 1";

                SqlCommand cmd = new SqlCommand(query, conn);

                bool isActive = Convert.ToBoolean(cmd.ExecuteScalar());

                ApplyState(isActive);
            }
        }

        /* =====================================================
                        APPLY STATE LOGIC
        ===================================================== */
        private void ApplyState(bool isActive)
        {
            if (!isVerified)
            {
                LockAllControls();
                return;
            }

            if (isActive)
            {
                // ELECTION ON
                startElectionsBut.Enabled = false;
                stopElectionsBut.Enabled = true;

                configureCandidatesBut.Enabled = false;
                configureVotersBut.Enabled = false;
                viewResultsBut.Enabled = true;
            }
            else
            {
                // ELECTION OFF
                startElectionsBut.Enabled = true;
                stopElectionsBut.Enabled = false;

                configureCandidatesBut.Enabled = true;
                configureVotersBut.Enabled = true;
                viewResultsBut.Enabled = false;
            }
        }

        /* =====================================================
                        START ELECTION
        ===================================================== */
        private void startElectionsBut_Click(object sender, EventArgs e)
        {
            if (!isVerified)
            {
                MessageBox.Show("Verify admin first.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                int voterCount = GetCount(conn, "SELECT COUNT(*) FROM Voters");
                int candidateCount = GetCount(conn, "SELECT COUNT(*) FROM Candidate");

                if (voterCount < 10 || candidateCount < 2)
                {
                    MessageBox.Show("Minimum 10 voters and 2 candidates required.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                "Starting a new election will reset all votes and voting statuses.\n\nContinue?",
                "Confirm Election Start",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                // Reset all candidate votes
                string resetVotesQuery = "UPDATE Candidate SET Votes = 0";
                SqlCommand resetVotesCmd = new SqlCommand(resetVotesQuery, conn);
                resetVotesCmd.ExecuteNonQuery();

                // Reset all voter voting statuses
                string resetVoterStatusQuery = "UPDATE Voters SET VotingStatus = 0";
                SqlCommand resetStatusCmd = new SqlCommand(resetVoterStatusQuery, conn);
                resetStatusCmd.ExecuteNonQuery();

                // Activate election
                SetElectionState(conn, true);

                MessageBox.Show("Election Started Successfully!");

                ApplyState(true);
            }
        }

        /* =====================================================
                        STOP ELECTION
        ===================================================== */
        private void stopElectionsBut_Click(object sender, EventArgs e)
        {
            if (!isVerified)
            {
                MessageBox.Show("Verify admin first.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SetElectionState(conn, false);

                MessageBox.Show("Election Stopped!");

                ApplyState(false);
            }
        }

        /* =====================================================
                        HELPERS
        ===================================================== */
        private int GetCount(SqlConnection conn, string query)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            return (int)cmd.ExecuteScalar();
        }

        private void SetElectionState(SqlConnection conn, bool state)
        {
            string query = "UPDATE ElectionStatus SET IsActive = @State WHERE Id = 1";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@State", state);

            cmd.ExecuteNonQuery();
        }

        /* =====================================================
                        VIEW RESULTS
        ===================================================== */
        private void viewResultsBut_Click(object sender, EventArgs e)
        {
            this.Hide();

            POGrid f = new POGrid();
            f.ShowDialog();

            this.Show();
        }

        /* =====================================================
                        CONFIG FORMS
        ===================================================== */
        private void configureCandidatesBut_Click(object sender, EventArgs e)
        {
            this.Hide();

            configureCandidatesForm f = new configureCandidatesForm();
            f.ShowDialog();

            this.Show();
        }

        private void configureVotersBut_Click(object sender, EventArgs e)
        {
            this.Hide();

            Voter_Register_Form f = new Voter_Register_Form();
            f.ShowDialog();

            this.Show();
    
        }

        /* =====================================================
                        BACK
        ===================================================== */
        private void backBut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void showPass_Click(object sender, EventArgs e)
        {
            adminPassBox.UseSystemPasswordChar = false; // show password

            await Task.Delay(1000); // wait 2 seconds

            adminPassBox.UseSystemPasswordChar = true; // hide again
        }

        private void CenterPanel()
        {
            adVerFormPanel.Left = (this.ClientSize.Width - adVerFormPanel.Width) / 2;
            adVerFormPanel.Top = (this.ClientSize.Height - adVerFormPanel.Height) / 2;
        }

        private void adVerForm_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void adVerForm_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }
    }
}
