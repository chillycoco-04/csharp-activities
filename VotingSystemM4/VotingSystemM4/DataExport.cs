using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VotingSystemM4
{
    public partial class DataExport : Form
    {
        string connectionString =
        "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=VotingDB;Trusted_Connection=True;";

        Timer refreshTimer = new Timer();

        public DataExport()
        {
            InitializeComponent();

            LoadAllCharts();

            /* =========================================
                        AUTO REFRESH
            ========================================= */

            refreshTimer.Interval = 5000; // 5 seconds
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        /* =====================================================
                        AUTO REFRESH EVENT
        ===================================================== */

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadAllCharts();
        }

        /* =====================================================
                        LOAD ALL CHARTS
        ===================================================== */

        private void LoadAllCharts()
        {
            LoadPositionChart("President", presidentChart);
            LoadPositionChart("Vice President", vpChart);
            LoadPositionChart("Secretary", secretaryChart);
            LoadPositionChart("Treasurer", treasurerChart);
            LoadPositionChart("Auditor", auditorChart);
            LoadPositionChart("Communication Officer", coChart);
            LoadPositionChart("Procurement Officer", poChart);

            LoadVoterChart();
        }

        /* =====================================================
                    GENERIC POSITION CHART
        ===================================================== */

        private void LoadPositionChart(string position, Chart chart)
        {
            try
            {
                chart.Series.Clear();
                chart.ChartAreas.Clear();
                chart.Legends.Clear();

                ChartArea area = new ChartArea();
                chart.ChartAreas.Add(area);

                Legend legend = new Legend();
                chart.Legends.Add(legend);

                Series series = new Series();
                series.ChartType = SeriesChartType.Pie;

                series.IsValueShownAsLabel = true;
                series.Label = "#VALX - #VAL Votes (#PERCENT)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT Name, Votes
                        FROM Candidate
                        WHERE Position = @Position
                        ORDER BY Votes DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Position", position);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string name = reader["Name"].ToString();
                        int votes = Convert.ToInt32(reader["Votes"]);

                        series.Points.AddXY(name, votes);
                    }
                }

                chart.Series.Add(series);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chart error (" + position + "): " + ex.Message);
            }
        }

        /* =====================================================
                        VOTER PIE CHART
        ===================================================== */

        private void LoadVoterChart()
        {
            try
            {
                VoterChart.Series.Clear();
                VoterChart.ChartAreas.Clear();
                VoterChart.Legends.Clear();

                ChartArea area = new ChartArea();
                VoterChart.ChartAreas.Add(area);

                Legend legend = new Legend();
                VoterChart.Legends.Add(legend);

                Series series = new Series();
                series.ChartType = SeriesChartType.Pie;

                series.IsValueShownAsLabel = true;
                series.Label = "#VALX - #VAL (#PERCENT)";

                int voted = 0;
                int notVoted = 0;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string votedQuery = @"
                        SELECT COUNT(*) 
                        FROM Voters 
                        WHERE VotingStatus = 1";

                    SqlCommand cmd1 = new SqlCommand(votedQuery, conn);
                    voted = Convert.ToInt32(cmd1.ExecuteScalar());

                    string notQuery = @"
                        SELECT COUNT(*) 
                        FROM Voters 
                        WHERE VotingStatus = 0";

                    SqlCommand cmd2 = new SqlCommand(notQuery, conn);
                    notVoted = Convert.ToInt32(cmd2.ExecuteScalar());
                }

                series.Points.AddXY("Voted", voted);
                series.Points.AddXY("Not Voted", notVoted);

                VoterChart.Series.Add(series);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Voter chart error: " + ex.Message);
            }
        }

        /* =====================================================
                        EXPORT WHOLE FORM AS IMAGE
        ===================================================== */

        private void exportButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PNG Image|*.png";
                    sfd.FileName = "ElectionDashboard.png";
                    sfd.Title = "Export Election Dashboard";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        Bitmap bmp = new Bitmap(this.Width, this.Height);

                        this.DrawToBitmap(
                            bmp,
                            new Rectangle(0, 0, this.Width, this.Height)
                        );

                        bmp.Save(sfd.FileName, ImageFormat.Png);

                        MessageBox.Show("Dashboard exported successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message);
            }
        }

        /* =====================================================
                        BACK BUTTON
        ===================================================== */

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void CenterPanel()
        {
            dataPanel.Left = (this.ClientSize.Width - dataPanel.Width) / 2;
            dataPanel.Top = (this.ClientSize.Height - dataPanel.Height) / 2;
        }

        private void DataExport_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void DataExport_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }
    }
}
