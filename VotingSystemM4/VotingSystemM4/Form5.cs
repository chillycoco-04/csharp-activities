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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace VotingSystemM4
{
    public partial class BallotForm : Form
    {
        string connectionString =
       "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=VotingDB;Trusted_Connection=True;";

        private string currentUsername;

        public BallotForm(string username)
        {
            InitializeComponent();
            currentUsername = username;

            LoadVoterInfo();
            LoadCandidatesIntoCombos();
            LoadPartylist();
        }

        /* =====================================================
                        LOAD VOTER INFO
        ===================================================== */
        private void LoadVoterInfo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT Name, Course, [Yr & Sec]
                        FROM Voters
                        WHERE Username = @Username";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", currentUsername);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        nameBox.Text = reader["Name"].ToString();
                        courseBox.Text = reader["Course"].ToString();
                        yrSecBox.Text = reader["Yr & Sec"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading voter info: " + ex.Message);
            }
        }

        /* =====================================================
                        LOAD ALL CANDIDATES INTO COMBOBOXES
        ===================================================== */
        private void LoadCandidatesIntoCombos()
        {
            LoadPositionCombo("President", presidentSelection);
            LoadPositionCombo("Vice President", vicePresidentSelection);
            LoadPositionCombo("Secretary", secretarySelection);
            LoadPositionCombo("Treasurer", treasurerSelection);
            LoadPositionCombo("Auditor", auditorSelection);
            LoadPositionCombo("Communication Officer", communicationSelection);
            LoadPositionCombo("Procurement Officer", procurementOfficerSelection);
        }

        /* =====================================================
                        LOAD PER POSITION (WITH ABSTAIN)
        ===================================================== */
        private void LoadPositionCombo(string position, ComboBox combo)
        {
            combo.Items.Clear();

            // ALWAYS ADD ABSTAIN FIRST
            combo.Items.Add("Abstain");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT Name
                    FROM Candidate
                    WHERE Position = @Position";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Position", position);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    combo.Items.Add(reader["Name"].ToString());
                }
            }

            combo.SelectedIndex = 0; // default = Abstain
        }

        /* =====================================================
                        PARTYLIST AUTO-FILL
        ===================================================== */
        private void partylistSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (partylistSelection.Text == "NO / None" ||
                string.IsNullOrWhiteSpace(partylistSelection.Text)) { 
                ResetAllCombosToDefault();
            return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    AutoFill("President", presidentSelection, conn);
                    AutoFill("Vice President", vicePresidentSelection, conn);
                    AutoFill("Secretary", secretarySelection, conn);
                    AutoFill("Treasurer", treasurerSelection, conn);
                    AutoFill("Auditor", auditorSelection, conn);
                    AutoFill("Communication Officer", communicationSelection, conn);
                    AutoFill("Procurement Officer", procurementOfficerSelection, conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Partylist load failed: " + ex.Message);
            }
        }

        /* =====================================================
                        AUTO FILL FROM PARTYLIST
        ===================================================== */
        private void AutoFill(string position, ComboBox combo, SqlConnection conn)
        {
            string query = @"
                SELECT Name
                FROM Candidate
                WHERE Position = @Position
                AND Partylist = @Partylist";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Position", position);
            cmd.Parameters.AddWithValue("@Partylist", partylistSelection.Text);

            SqlDataReader reader = cmd.ExecuteReader();

            combo.Items.Clear();
            combo.Items.Add("Abstain");

            while (reader.Read())
            {
                combo.Items.Add(reader["Name"].ToString());
            }

            reader.Close();

            combo.SelectedIndex = 0;
        }

        /* =====================================================
                        SAVE VOTE
        ===================================================== */
        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to submit your vote?\nYou cannot change it after submission.",
                    "Confirm Vote",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (HasVoted(conn))
                    {
                        MessageBox.Show("You have already voted.");
                        return;
                    }

                    SaveVote(conn, presidentSelection);
                    SaveVote(conn, vicePresidentSelection);
                    SaveVote(conn, secretarySelection);
                    SaveVote(conn, treasurerSelection);
                    SaveVote(conn, auditorSelection);
                    SaveVote(conn, communicationSelection);
                    SaveVote(conn, procurementOfficerSelection);

                    MarkAsVoted(conn);
                }

                MessageBox.Show("Vote submitted successfully!");
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Voting failed: " + ex.Message);
            }
        }

        /* =====================================================
                        SAVE SINGLE VOTE
        ===================================================== */
        private void SaveVote(SqlConnection conn, ComboBox combo)
        {
            if (combo.SelectedItem == null)
                return;

            string selected = combo.SelectedItem.ToString();

            // ABSTAIN = NO VOTE
            if (selected == "Abstain")
                return;

            string query = @"
                UPDATE Candidate
                SET Votes = Votes + 1
                WHERE Name = @Name";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", selected);

            cmd.ExecuteNonQuery();
        }

        /* =====================================================
                        CHECK IF ALREADY VOTED
        ===================================================== */
        private bool HasVoted(SqlConnection conn)
        {
            string query = "SELECT VotingStatus FROM Voters WHERE Username = @Username";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", currentUsername);

            object result = cmd.ExecuteScalar();

            return result != null && Convert.ToBoolean(result);
        }

        /* =====================================================
                        MARK AS VOTED
        ===================================================== */
        private void MarkAsVoted(SqlConnection conn)
        {
            string query = @"
                UPDATE Voters
                SET VotingStatus = 1
                WHERE Username = @Username";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", currentUsername);

            cmd.ExecuteNonQuery();
        }

        /* =====================================================
                        BACK BUTTON
        ===================================================== */
        private void backButton_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void LoadPartylist()
        {
            try
            {
                partylistSelection.Items.Clear();

                // ALWAYS ADD DEFAULT OPTION FIRST
                partylistSelection.Items.Add("NO / None");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT DISTINCT Partylist
                FROM Candidate
                WHERE Partylist IS NOT NULL
                ORDER BY Partylist ASC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string party = reader["Partylist"].ToString();

                        if (!string.IsNullOrWhiteSpace(party) &&
                            party != "NO / None")
                        {
                            partylistSelection.Items.Add(party);
                        }
                    }
                }

                partylistSelection.SelectedIndex = 0; // default = NO / None
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load partylist: " + ex.Message);
            }
        }
        private void ResetAllCombosToDefault()
        {
            LoadPositionCombo("President", presidentSelection);
            LoadPositionCombo("Vice President", vicePresidentSelection);
            LoadPositionCombo("Secretary", secretarySelection);
            LoadPositionCombo("Treasurer", treasurerSelection);
            LoadPositionCombo("Auditor", auditorSelection);
            LoadPositionCombo("Communication Officer", communicationSelection);
            LoadPositionCombo("Procurement Officer", procurementOfficerSelection);
        }
        private void CenterPanel()
        {
            ballotPanel.Left = (this.ClientSize.Width - ballotPanel.Width) / 2;
            ballotPanel.Top = (this.ClientSize.Height - ballotPanel.Height) / 2;
        }

        private void BallotForm_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void BallotForm_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }
    }
}
