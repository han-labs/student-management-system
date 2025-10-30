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
    public partial class DetailSelectedCourse: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private string studentId;
        public DetailSelectedCourse(string studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
            LoadCoursesBySemester();
        }

        private void LoadCoursesBySemester()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy danh sách khóa học từ bảng StudentCourse
                    string query = "SELECT c.label, sc.Semester FROM StudentCourse sc JOIN TableCourses c ON sc.CourseId = c.Id WHERE sc.StudentId = @StudentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    Dictionary<string, List<string>> coursesBySemester = new Dictionary<string, List<string>>();
                    for (int i = 1; i <= 8; i++)
                    {
                        coursesBySemester[$"Semester {i}"] = new List<string>();
                    }

                    while (reader.Read())
                    {
                        string label = reader["label"]?.ToString() ?? "Unknown Course";
                        string semester = reader["Semester"]?.ToString();
                        if (coursesBySemester.ContainsKey(semester))
                        {
                            coursesBySemester[semester].Add(label);
                        }
                    }
                    reader.Close();

                    // Hiển thị danh sách môn học theo semester
                    for (int i = 1; i <= 8; i++)
                    {
                        string semester = $"Semester {i}";
                        listBoxCourses.Items.Add(semester + ":");
                        if (coursesBySemester[semester].Count > 0)
                        {
                            foreach (string course in coursesBySemester[semester])
                            {
                                listBoxCourses.Items.Add($"  - {course}");
                            }
                        }
                        else
                        {
                            listBoxCourses.Items.Add("  (No courses)");
                        }
                        listBoxCourses.Items.Add(""); // Dòng trống để phân cách
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
