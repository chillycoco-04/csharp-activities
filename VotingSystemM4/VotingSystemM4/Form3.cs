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
    public partial class configureCandidatesForm : Form
    {
        string connectionString =
        "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=VotingDB;Trusted_Connection=True;";

        public configureCandidatesForm()
        {
            InitializeComponent();
        }

        /* ======================================================
                           FORM LOAD
        ====================================================== */

        private void configureCandidatesForm_Load(object sender, EventArgs e)
        {
            CenterPanel();
            /* ============================================
                        DEFAULT SORT SETTINGS
            ============================================ */

            sortCandidateGridCombobox.SelectedItem =
                "By Candidate ID Number";

            sortAscRB.Checked = true;

            CandidateGrid.ReadOnly = true;
            CandidateGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            CandidateGrid.MultiSelect = false;

            LoadCandidates();
        }

        /* ======================================================
                           LOAD CANDIDATES
        ====================================================== */

        private void LoadCandidates()
        {
            try
            {
                using (SqlConnection conn =
                       new SqlConnection(connectionString))
                {
                    conn.Open();

                    /* ============================================
                                SORT COLUMN
                    ============================================ */

                    string sortColumn = "CandidateID";

                    switch (sortCandidateGridCombobox.Text)
                    {
                        case "By Name":
                            sortColumn = "Name";
                            break;

                        case "By Position":
                            sortColumn = "Position";
                            break;

                        case "By Partylist":
                            sortColumn = "Partylist";
                            break;

                        default:
                            sortColumn = "CandidateID";
                            break;
                    }

                    /* ============================================
                                SORT ORDER
                    ============================================ */

                    string sortOrder =
                        sortAscRB.Checked ? "ASC" : "DESC";

                    /* ============================================
                                QUERY
                    ============================================ */

                    string query =
                    $@"SELECT CandidateID,
                              Name,
                              Position,
                              Partylist,
                              Votes
                       FROM Candidate
                       ORDER BY {sortColumn} {sortOrder}";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    CandidateGrid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load candidates: " + ex.Message);
            }
        }

        /* ======================================================
                           ADD CANDIDATE
        ====================================================== */

        private void AddCandidate()
        {
            string candidateName =
                candidateNameBox.Text.Trim();

            string position =
                positionCombobox.Text.Trim();

            string partylist =
                partylistBox.Text.Trim();

            /* ============================================
                            VALIDATIONS
            ============================================ */

            if (string.IsNullOrWhiteSpace(candidateName))
            {
                MessageBox.Show(
                    "Please enter a candidate name.");

                return;
            }

            if (string.IsNullOrWhiteSpace(position))
            {
                MessageBox.Show(
                    "Please select a position.");

                return;
            }

            /* ============================================
                    DEFAULT PARTYLIST
            ============================================ */

            if (string.IsNullOrWhiteSpace(partylist))
            {
                partylist = "Independent";
            }

            try
            {
                using (SqlConnection conn =
                       new SqlConnection(connectionString))
                {
                    conn.Open();

                    /* ============================================
                            CHECK DUPLICATES
                    ============================================ */

                    string checkQuery =
                    @"SELECT COUNT(*)
                      FROM Candidate
                      WHERE LOWER(Name) = LOWER(@Name)";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, conn);

                    checkCmd.Parameters.AddWithValue(
                        "@Name", candidateName);

                    int exists =
                        (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show(
                            "Candidate already exists.");

                        return;
                    }

                    /* ============================================
                            INSERT CANDIDATE
                    ============================================ */

                    string query =
                    @"INSERT INTO Candidate
                      (Name, Position, Partylist, Votes)

                      VALUES
                      (@Name, @Position, @Partylist, 0)";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@Name", candidateName);

                    cmd.Parameters.AddWithValue(
                        "@Position", position);

                    cmd.Parameters.AddWithValue(
                        "@Partylist", partylist);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Candidate Added!");
                }

                LoadCandidates();

                /* ============================================
                            CLEAR INPUTS
                ============================================ */

                candidateNameBox.Clear();

                partylistBox.Text = "Independent";

                positionCombobox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Add failed: " + ex.Message);
            }
        }

        /* ======================================================
                           DELETE CANDIDATE
        ====================================================== */

        private void DeleteCandidate()
        {
            string candidateName =
                candidateNameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(candidateName))
            {
                MessageBox.Show(
                    "Enter candidate name to delete.");

                return;
            }

            try
            {
                using (SqlConnection conn =
                       new SqlConnection(connectionString))
                {
                    conn.Open();

                    /* ============================================
                                CHECK EXISTENCE
                    ============================================ */

                    string checkQuery =
                    @"SELECT COUNT(*)
                      FROM Candidate
                      WHERE LOWER(Name) = LOWER(@Name)";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, conn);

                    checkCmd.Parameters.AddWithValue(
                        "@Name", candidateName);

                    int exists =
                        (int)checkCmd.ExecuteScalar();

                    if (exists == 0)
                    {
                        MessageBox.Show(
                            "Candidate not found.");

                        return;
                    }

                    /* ============================================
                                DELETE
                    ============================================ */

                    string query =
                    @"DELETE FROM Candidate
                      WHERE LOWER(Name) = LOWER(@Name)";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@Name", candidateName);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Candidate Deleted!");
                }

                LoadCandidates();

                candidateNameBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete failed: " + ex.Message);
            }
        }

        /* ======================================================
                           SEARCH CANDIDATE
        ====================================================== */

        private void SearchCandidate()
        {
            string searchName =
                searchCandidateTxtBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchName))
            {
                MessageBox.Show(
                    "Enter candidate name to search.");

                return;
            }

            bool found = false;

            foreach (DataGridViewRow row
                     in CandidateGrid.Rows)
            {
                if (row.Cells["Name"].Value != null)
                {
                    string candidateName =
                        row.Cells["Name"].Value
                        .ToString();

                    /* ============================================
                            PARTIAL MATCH SEARCH
                    ============================================ */

                    if (candidateName.IndexOf(
                        searchName,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        row.Selected = true;

                        CandidateGrid.CurrentCell =
                            row.Cells[0];

                        found = true;

                        break;
                    }
                }
            }

            if (!found)
            {
                MessageBox.Show(
                    "Candidate not found.");
            }
        }

        /* ======================================================
                           SORTING EVENTS
        ====================================================== */

        private void sortCandidateGridCombobox_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadCandidates();
        }

        private void sortAscRB_CheckedChanged(
            object sender,
            EventArgs e)
        {
            LoadCandidates();
        }

        private void sortDscRB_CheckedChanged(
            object sender,
            EventArgs e)
        {
            LoadCandidates();
        }

        /* ======================================================
                           BUTTON EVENTS
        ====================================================== */

        private void addPBut_Click(object sender, EventArgs e)
        {
            AddCandidate();
        }

        private void delPBut_Click(object sender, EventArgs e)
        {
            DeleteCandidate();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            SearchCandidate();
            searchCandidateTxtBox.Clear();
        }

        /* ======================================================
                        CLEAR ALL CANDIDATES
        ====================================================== */

        private void clearCandidateBut_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                DialogResult confirm = MessageBox.Show(
                    "WARNING: This will delete ALL candidate records.\n\nAre you sure you want to continue?",
                    "Confirm Clear All",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                using (SqlConnection conn =
                       new SqlConnection(connectionString))
                {
                    conn.Open();

                    /* ============================================
                                DELETE ALL RECORDS
                    ============================================ */

                    string deleteQuery =
                        "DELETE FROM Candidate";

                    SqlCommand deleteCmd =
                        new SqlCommand(deleteQuery, conn);

                    int rows =
                        deleteCmd.ExecuteNonQuery();

                    /* ============================================
                            RESET AUTO INCREMENT ID
                    ============================================ */

                    string resetQuery =
                        "DBCC CHECKIDENT ('Candidate', RESEED, 0)";

                    SqlCommand resetCmd =
                        new SqlCommand(resetQuery, conn);

                    resetCmd.ExecuteNonQuery();

                    /* ============================================
                                RESULT MESSAGE
                    ============================================ */

                    if (rows == 0)
                    {
                        MessageBox.Show(
                            "Candidate table was already empty.\n\nCandidateID has been reset.");
                    }
                    else
                    {
                        MessageBox.Show(
                            "All candidates deleted successfully.\n\nCandidateID has been reset.");
                    }
                }

                LoadCandidates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Clear failed: " + ex.Message);
            }
        }

        /* ======================================================
                           CLOSE BUTTON
        ====================================================== */

        private void button15_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CenterPanel()
        {
            configureCanPanel.Left = (this.ClientSize.Width - configureCanPanel.Width) / 2;
            configureCanPanel.Top = (this.ClientSize.Height - configureCanPanel.Height) / 2;
        }

        private void adVerForm_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }
    }
}