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

namespace Day02
{
    public partial class AssignWorkForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        private int contactId;
        private List<string> selectedCourseIds;
        public AssignWorkForm(int contactId)
        {
            InitializeComponent();
            this.contactId = contactId;
            selectedCourseIds = new List<string>(); // Corrected type to List<string>.
            txtContactId.Text = contactId.ToString();
            txtContactId.ReadOnly = true;
            PopulateSemesterComboBox();
            comboBoxSemester.SelectedIndexChanged += comboBoxSemester_SelectedIndexChanged;
            btnAdd.Click += btnAdd_Click;
            btnSave.Click += btnSave_Click;
        }

        private void PopulateSemesterComboBox()
        {
            comboBoxSemester.Items.AddRange(new string[]
            {
                "Semester 1", "Semester 2", "Semester 3", "Semester 4",
                "Semester 5", "Semester 6", "Semester 7", "Semester 8"
            });
            comboBoxSemester.SelectedIndex = 0;
            LoadAvailableCourses();
        }

        private void comboBoxSemester_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAvailableCourses();
            LoadAssignedCourses();
        }
        private void LoadAvailableCourses()
        {
            listBoxAvailableCourses.Items.Clear();
            string selectedSemester = comboBoxSemester.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedSemester))
            {
                MessageBox.Show("Please select a semester!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, label FROM TableCourses WHERE semester = @Semester";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Semester", selectedSemester);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string courseInfo = $"{reader["Id"]}: {reader["label"]}";
                        listBoxAvailableCourses.Items.Add(courseInfo);
                    }

                    if (listBoxAvailableCourses.Items.Count == 0)
                    {
                        listBoxAvailableCourses.Items.Add("No courses available for this semester.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAssignedCourses()
        {
            listBoxSelectedCourses.Items.Clear();
            string selectedSemester = comboBoxSemester.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedSemester))
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT tc.Id, tc.label
                        FROM TeacherCourse tcr
                        JOIN TableCourses tc ON tcr.CourseId = tc.Id
                        WHERE tcr.ContactId = @ContactId AND tcr.Semester = @Semester";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ContactId", contactId);
                    cmd.Parameters.AddWithValue("@Semester", selectedSemester);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    selectedCourseIds.Clear();
                    while (reader.Read())
                    {
                        string courseInfo = $"{reader["Id"]}: {reader["label"]} (Semester: {selectedSemester})";
                        listBoxSelectedCourses.Items.Add(courseInfo);
                        selectedCourseIds.Add(reader["Id"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assigned courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (listBoxAvailableCourses.SelectedItem == null)
            {
                MessageBox.Show("Please select a course from the available courses list!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedCourse = listBoxAvailableCourses.SelectedItem.ToString();
            if (selectedCourse.StartsWith("No courses"))
            {
                return;
            }

            string courseId = selectedCourse.Split(':')[0].Trim();
            string semester = comboBoxSemester.SelectedItem?.ToString();

            if (selectedCourseIds.Contains(courseId))
            {
                MessageBox.Show($"This course ({courseId}) is already selected for {semester}!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedCourseIds.Add(courseId);
            listBoxSelectedCourses.Items.Add($"{courseId}: {selectedCourse.Split(':')[1]} (Semester: {semester})");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string semester = comboBoxSemester.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(semester))
            {
                MessageBox.Show("Please select a semester!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectedCourseIds.Count == 0)
            {
                MessageBox.Show("Please select at least one course!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM TeacherCourse WHERE ContactId = @ContactId AND Semester = @Semester";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@ContactId", contactId);
                    deleteCmd.Parameters.AddWithValue("@Semester", semester);
                    deleteCmd.ExecuteNonQuery();

                    foreach (string courseId in selectedCourseIds)
                    {
                        string insertQuery = "INSERT INTO TeacherCourse (ContactId, CourseId, Semester) VALUES (@ContactId, @CourseId, @Semester)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                        insertCmd.Parameters.AddWithValue("@ContactId", contactId);
                        insertCmd.Parameters.AddWithValue("@CourseId", courseId);
                        insertCmd.Parameters.AddWithValue("@Semester", semester);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Courses assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAssignedCourses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
