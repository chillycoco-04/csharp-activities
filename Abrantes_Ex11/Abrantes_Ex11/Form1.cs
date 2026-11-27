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

namespace Abrantes_Ex11
{
    public partial class Form1 : Form
    {
        string connectionString =
            "Server=DESKTOP-O7SV3ST\\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;";
        public Form1()
        {
            InitializeComponent();
            LoadStudents();
        }
        private void LoadStudents()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridViewStudents.DataSource = dt;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtStudentID.Text == "" ||
                txtAge.Text == "" ||
                txtCourse.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            int studentID;
            int age;

            if (!int.TryParse(txtStudentID.Text, out studentID))
            {
                MessageBox.Show("Student ID must be a number.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Age must be a number.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query =
                    "UPDATE Students " +
                    "SET Age = @Age, Course = @Course " +
                    "WHERE StudentID = @StudentID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Course", txtCourse.Text);
                cmd.Parameters.AddWithValue("@StudentID", studentID);

                con.Open();

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Record Updated Successfully");

                LoadStudents();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (txtStudentID.Text == "")
            {
                MessageBox.Show("Please enter Student ID.");
                return;
            }

            int studentID;

            if (!int.TryParse(txtStudentID.Text, out studentID))
            {
                MessageBox.Show("Student ID must be a number.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query =
                        "DELETE FROM Students WHERE StudentID = @StudentID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@StudentID", studentID);

                    con.Open();

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Record Deleted Successfully");

                    LoadStudents();
                }
            }
        }
    }
}
