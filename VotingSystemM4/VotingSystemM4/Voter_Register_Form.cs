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
    public partial class Voter_Register_Form : Form
    {
        string connectionString =
       "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=VotingDB;Trusted_Connection=True;";

        public Voter_Register_Form()
        {
            InitializeComponent();
            LoadVoters();
        }
        /* =====================================================
                          LOAD VOTERS (GROUPED)
       ===================================================== */
        private void LoadVoters()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT VoterID, Name, Course, [Yr & Sec], Username, Password
                        FROM Voters
                        ORDER BY Course ASC, [Yr & Sec] ASC, Name ASC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    voterGrid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading voters: " + ex.Message);
            }
        }

        /* =====================================================
                        CHECK IF VOTER EXISTS
        ===================================================== */
        private bool VoterExists(string name, string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT COUNT(*) 
                    FROM Voters
                    WHERE Name = @Name OR Username = @Username";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Username", username);

                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /* =====================================================
                           ADD VOTER
        ===================================================== */
        private void addVoterBut_Click(object sender, EventArgs e)
        {
            try
            {
                if (nameBox.Text == "" || courseBox.Text == "" ||
                    yrSecBox.Text == "" || userBox.Text == "" || passBox.Text == "")
                {
                    MessageBox.Show("Please complete all fields.");
                    return;
                }

                if (VoterExists(nameBox.Text, userBox.Text))
                {
                    MessageBox.Show("Voter Name or Username already exists!");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO Voters
                        (Name, Course, [Yr & Sec], Username, Password)
                        VALUES
                        (@Name, @Course, @YrSec, @Username, @Password)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Name", nameBox.Text);
                    cmd.Parameters.AddWithValue("@Course", courseBox.Text);
                    cmd.Parameters.AddWithValue("@YrSec", yrSecBox.Text);
                    cmd.Parameters.AddWithValue("@Username", userBox.Text);
                    cmd.Parameters.AddWithValue("@Password", passBox.Text);

                    cmd.ExecuteNonQuery();
                }
                nameBox.Clear();
                courseBox.Clear();
                yrSecBox.Clear();
                userBox.Clear();
                passBox.Clear();
                MessageBox.Show("Voter Added Successfully!");
                LoadVoters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message);
            }
        }

        /* =====================================================
                           DELETE VOTER
        ===================================================== */
        private void delVoterBut_Click(object sender, EventArgs e)
        {
            try
            {
                if (userBox.Text == "")
                {
                    MessageBox.Show("Enter Username to delete.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this voter?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (confirm != DialogResult.Yes)
                    return;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM Voters WHERE Username = @Username";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", userBox.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Voter Deleted!");
                    else
                        MessageBox.Show("User not found.");
                }
                nameBox.Clear();
                courseBox.Clear();
                yrSecBox.Clear();
                userBox.Clear();
                passBox.Clear();
                LoadVoters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }

        /* =====================================================
                           UPDATE VOTER
        ===================================================== */
        private void updateVoterBut_Click(object sender, EventArgs e)
        {
            try
            {
                if (userBox.Text == "")
                {
                    MessageBox.Show("Username is required.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM Voters
                        WHERE (Name = @Name OR Username = @Username)
                        AND Username <> @Username";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);

                    checkCmd.Parameters.AddWithValue("@Name", nameBox.Text);
                    checkCmd.Parameters.AddWithValue("@Username", userBox.Text);

                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show("Another voter already uses this Name or Username!");
                        return;
                    }

                    string query = @"
                        UPDATE Voters
                        SET
                            Name = @Name,
                            Course = @Course,
                            [Yr & Sec] = @YrSec,
                            Password = @Password
                        WHERE Username = @Username";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Name", nameBox.Text);
                    cmd.Parameters.AddWithValue("@Course", courseBox.Text);
                    cmd.Parameters.AddWithValue("@YrSec", yrSecBox.Text);
                    cmd.Parameters.AddWithValue("@Password", passBox.Text);
                    cmd.Parameters.AddWithValue("@Username", userBox.Text);

                    cmd.ExecuteNonQuery();
                }
                nameBox.Clear();
                courseBox.Clear();
                yrSecBox.Clear();
                userBox.Clear();
                passBox.Clear();

                MessageBox.Show("Voter Updated Successfully!");
                LoadVoters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }
        }

        /* =====================================================
                           GRID CLICK → AUTO FILL
        ===================================================== */
        private void voterGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = voterGrid.Rows[e.RowIndex];

                    nameBox.Text = row.Cells["Name"].Value.ToString();
                    courseBox.Text = row.Cells["Course"].Value.ToString();
                    yrSecBox.Text = row.Cells["Yr & Sec"].Value.ToString();
                    userBox.Text = row.Cells["Username"].Value.ToString();
                    passBox.Text = row.Cells["Password"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting row: " + ex.Message);
            }
        }

        private void Voter_Register_Form_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }
        private void clearVoterBut_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult confirm = MessageBox.Show(
                    "WARNING: This will delete ALL voter records and reset Voter IDs.\n\nAre you sure you want to continue?",
                    "Confirm Clear All",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Delete all records
                    string deleteQuery = "DELETE FROM Voters";

                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.ExecuteNonQuery();

                    // Reset auto increment identity
                    string resetQuery = "DBCC CHECKIDENT ('Voters', RESEED, 0)";

                    SqlCommand resetCmd = new SqlCommand(resetQuery, conn);
                    resetCmd.ExecuteNonQuery();
                }

                // Clear textboxes
                nameBox.Clear();
                courseBox.Clear();
                yrSecBox.Clear();
                userBox.Clear();
                passBox.Clear();

                MessageBox.Show("All voters cleared and VoterID reset successfully.");

                LoadVoters(); // refresh grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Clear failed: " + ex.Message);
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void searchButton_Click(object sender, EventArgs e)
        {
            string searchText = searchVoterTxtBox.Text.Trim();
            searchVoterTxtBox.Clear();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter a voter name to search.");
                return;
            }

            bool found = false;

            foreach (DataGridViewRow row in voterGrid.Rows)
            {
                if (row.Cells["Name"].Value != null)
                {
                    string voterName = row.Cells["Name"].Value.ToString();

                    // Partial match (case-sensitive as requested)
                    if (voterName.Contains(searchText))
                    {
                        voterGrid.ClearSelection();

                        row.Selected = true;
                        voterGrid.CurrentCell = row.Cells[0];

                        // ensure it scrolls into view
                        voterGrid.FirstDisplayedScrollingRowIndex = row.Index;

                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                MessageBox.Show("No matching voter found.");
            }
        }
        private void CenterPanel()
        {
            voterRegisterPanel.Left = (this.ClientSize.Width - voterRegisterPanel.Width) / 2;
            voterRegisterPanel.Top = (this.ClientSize.Height - voterRegisterPanel.Height) / 2;
        }

        private void Voter_Register_Form_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }
    }
}
