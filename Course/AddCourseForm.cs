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
    public partial class AddCourseForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private List<string> selectedCourseIds = new List<string>();
        private string studentId;


        public AddCourseForm(string studentId = "")
        {
            InitializeComponent();
            this.studentId = studentId;
            txt_studentID.Text = studentId; // Pre-fill the student ID
            PopulateSemesterComboBox();
            comboBox_Semester.SelectedIndexChanged += comboBox_Semester_SelectedIndexChanged;
            btnAdd.Click += btnAdd_Click;
            btnSave.Click += btnSave_Click;
        }

        private void PopulateSemesterComboBox()
        {
            comboBox_Semester.Items.AddRange(new string[]
            {
                "Semester 1",
                "Semester 2",
                "Semester 3",
                "Semester 4",
                "Semester 5",
                "Semester 6",
                "Semester 7",
                "Semester 8"
            });
            comboBox_Semester.SelectedIndex = 0; 
        }
 
        private void txt_studentID_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_studentID.Text))
            {
                // You can add validation logic here, e.g., check if the student ID exists in the database
            }
        }

        private void comboBox_Semester_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAvailableCourses();
        }

        private void LoadAvailableCourses()
        {
            listBox_AvailableCourses.Items.Clear();
            string selectedSemester = comboBox_Semester.SelectedItem?.ToString();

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
                        listBox_AvailableCourses.Items.Add(courseInfo);
                    }

                    if (listBox_AvailableCourses.Items.Count == 0)
                    {
                        listBox_AvailableCourses.Items.Add("No courses available for this semester.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (listBox_AvailableCourses.SelectedItem == null)
            {
                MessageBox.Show("Please select a course from the available courses list!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedCourse = listBox_AvailableCourses.SelectedItem.ToString();
            if (selectedCourse.StartsWith("No courses"))
            {
                return; // Ignore if the listbox has the "No courses" message
            }

            // Extract the course ID
            string courseId = selectedCourse.Split(':')[0].Trim();
            string semester = comboBox_Semester.SelectedItem?.ToString();

            // Check if this student has already selected this course in this semester
            if (selectedCourseIds.Contains(courseId))
            {
                MessageBox.Show($"This course ({courseId}) is already selected for {semester}!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Add to selected courses list and ListBox with semester info
            selectedCourseIds.Add(courseId);
            listBox_SelectedCourses.Items.Add($"{courseId}: {selectedCourse.Split(':')[1]} (Semester: {semester})");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string studentId = txt_studentID.Text.Trim();
            string semester = comboBox_Semester.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(studentId))
            {
                MessageBox.Show("Please enter a Student ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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

                    // Check if the student exists
                    string checkQuery = "SELECT COUNT(*) FROM TableStudents WHERE studentId = @StudentId";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@StudentId", studentId);
                    int studentExists = (int)checkCmd.ExecuteScalar();

                    if (studentExists == 0)
                    {
                        MessageBox.Show("Student not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Insert into StudentCourse table
                    foreach (string courseId in selectedCourseIds)
                    {
                        // Check if this student has already registered for this course in this semester
                        string checkDuplicateQuery = "SELECT COUNT(*) FROM StudentCourse WHERE StudentId = @StudentId AND CourseId = @CourseId AND Semester = @Semester";
                        SqlCommand checkDuplicateCmd = new SqlCommand(checkDuplicateQuery, conn);
                        checkDuplicateCmd.Parameters.AddWithValue("@StudentId", studentId);
                        checkDuplicateCmd.Parameters.AddWithValue("@CourseId", courseId);
                        checkDuplicateCmd.Parameters.AddWithValue("@Semester", semester);
                        int duplicateCount = (int)checkDuplicateCmd.ExecuteScalar();

                        if (duplicateCount > 0)
                        {
                            MessageBox.Show($"Course {courseId} is already registered for this student in {semester}!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue; // Skip this course
                        }

                        string insertQuery = "INSERT INTO StudentCourse (StudentId, CourseId, Semester) VALUES (@StudentId, @CourseId, @Semester)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                        insertCmd.Parameters.AddWithValue("@StudentId", studentId);
                        insertCmd.Parameters.AddWithValue("@CourseId", courseId);
                        insertCmd.Parameters.AddWithValue("@Semester", semester);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Courses saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
