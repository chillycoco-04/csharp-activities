using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VotingSystemM4
{
    public partial class POGrid : Form
    {
        string connectionString =
        "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=VotingDB;Trusted_Connection=True;";

        public POGrid()
        {
            InitializeComponent();

            LoadResults();
        }

        /* =====================================================
                        LOAD ALL RESULTS
        ===================================================== */
        private void LoadResults()
        {
            LoadPositionResults("President", presidentGrid);
            LoadPositionResults("Vice President", vicePresidentGrid);
            LoadPositionResults("Secretary", secretaryGrid);
            LoadPositionResults("Treasurer", treasurerGrid);
            LoadPositionResults("Auditor", auditorGrid);
            LoadPositionResults("Communication Officer", COGrid);
            LoadPositionResults("Procurement Officer", po_Grid);
        }

        /* =====================================================
                    LOAD RESULTS PER POSITION
        ===================================================== */
        private void LoadPositionResults(string position, DataGridView grid)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            Name AS [Candidate Name],
                            Votes
                        FROM Candidate
                        WHERE Position = @Position
                        ORDER BY Votes DESC, Name ASC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Position", position);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    grid.DataSource = dt;

                    // Grid settings
                    grid.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    grid.ReadOnly = true;

                    grid.AllowUserToAddRows = false;

                    grid.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading " + position + " results: " + ex.Message);
            }
        }

        /* =====================================================
                            BACK BUTTON
        ===================================================== */
        private void button15_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button15_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DataViewButton_Click(object sender, EventArgs e)
        {
            this.Hide();

            DataExport f = new DataExport();
            f.ShowDialog();

            this.Show();
        }
        private void CenterPanel()
        {
            resultsPanel.Left = (this.ClientSize.Width - resultsPanel.Width) / 2;
            resultsPanel.Top = (this.ClientSize.Height - resultsPanel.Height) / 2;
        }

        private void POGrid_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void POGrid_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }
    }
}