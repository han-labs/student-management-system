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
using System.Text.RegularExpressions;
namespace Day02
{
    public partial class ManageScoreForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private DataTable studentDataTable;
        private DataTable scoreDataTable;

        public ManageScoreForm()
        {
            InitializeComponent();
            txtStudentID.TextChanged += txtStudentID_TextChanged;
            listBoxStudentIDMatches.SelectedIndexChanged += listBoxStudentIDMatches_SelectedIndexChanged;
            listBoxStudentIDMatches.Visible = false;
        }

        private void ManageScoreForm_Load(object sender, EventArgs e)
        {
           
            // Load danh sách khóa học vào ComboBox
            LoadCoursesIntoComboBox();
        }


        private void SetupDataGridViewForStudents()
        {
            dgvShow.Columns.Clear();
            dgvShow.AutoGenerateColumns = false;

            // Thiết lập các cột cho DataGridView khi hiển thị danh sách sinh viên
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "studentId",
                HeaderText = "Student ID"
            });
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "firstName",
                HeaderText = "First Name"
            });
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "lastName",
                HeaderText = "Last Name"
            });
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "birthDate",
                HeaderText = "Birth Date"
            });
        }

        private void SetupDataGridViewForScores()
        {
            dgvShow.Columns.Clear();
            dgvShow.AutoGenerateColumns = false;

            // Thiết lập các cột cho DataGridView khi hiển thị điểm số
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "studentId",
                HeaderText = "Student ID"
            });
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "firstName",
                HeaderText = "First Name"
            });
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "lastName",
                HeaderText = "Last Name"
            });
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "course_id",
                HeaderText = "Course ID"
            });
            dgvShow.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "label",
                HeaderText = "Course Label"
            });
            var scoreColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "student_score",
                HeaderText = "Score"
            };
            scoreColumn.DefaultCellStyle.Format = "N2"; // Định dạng 2 chữ số thập phân
            dgvShow.Columns.Add(scoreColumn);
        }

        private void LoadCoursesIntoComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, label FROM TableCourses";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ComboBoxCourse.Items.Clear();
                    int count = 0;
                    while (reader.Read())
                    {
                        ComboBoxCourse.Items.Add(new { Id = reader["Id"].ToString(), Label = reader["label"].ToString() });
                        count++;
                    }
                    ComboBoxCourse.DisplayMember = "Label";
                    ComboBoxCourse.ValueMember = "Id";

                    if (count == 0)
                    {
                        MessageBox.Show("No courses found in TableCourses!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            string studentId = txtStudentID.Text.Trim(); // Lấy studentId từ txtStudentID

            // Kiểm tra xem mã số sinh viên có tồn tại trong TableStudents hay không
            bool studentExists = false;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string checkStudentQuery = "SELECT COUNT(*) FROM TableStudents WHERE studentId = @StudentId";
                    SqlCommand checkCmd = new SqlCommand(checkStudentQuery, conn);
                    checkCmd.Parameters.AddWithValue("@StudentId", studentId);
                    conn.Open();
                    studentExists = (int)checkCmd.ExecuteScalar() > 0;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking student ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!studentExists)
            {
                MessageBox.Show("Student ID does not exist in the database!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ComboBoxCourse.SelectedItem == null)
            {
                MessageBox.Show("Please select a course!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string courseId = (ComboBoxCourse.SelectedItem as dynamic).Id;
            if (!float.TryParse(txtScore.Text, out float score) || score < 0 || score > 10)
            {
                MessageBox.Show("Please enter a valid score (0-10)!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Làm tròn điểm số đến 2 chữ số thập phân
            score = (float)Math.Round(score, 2);

            string description = richTextBox_Description.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string checkQuery = "SELECT COUNT(*) FROM TableScore WHERE student_id = @StudentId AND course_id = @CourseId";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@StudentId", studentId);
                    checkCmd.Parameters.AddWithValue("@CourseId", courseId);

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        string updateQuery = "UPDATE TableScore SET student_score = @Score, description = @Description WHERE student_id = @StudentId AND course_id = @CourseId";
                        SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                        updateCmd.Parameters.AddWithValue("@StudentId", studentId);
                        updateCmd.Parameters.AddWithValue("@CourseId", courseId);
                        updateCmd.Parameters.AddWithValue("@Score", score);
                        updateCmd.Parameters.AddWithValue("@Description", description);

                        updateCmd.ExecuteNonQuery();
                        MessageBox.Show("Score updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string insertQuery = "INSERT INTO TableScore (student_id, course_id, student_score, description) VALUES (@StudentId, @CourseId, @Score, @Description)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                        insertCmd.Parameters.AddWithValue("@StudentId", studentId);
                        insertCmd.Parameters.AddWithValue("@CourseId", courseId);
                        insertCmd.Parameters.AddWithValue("@Score", score);
                        insertCmd.Parameters.AddWithValue("@Description", description);

                        insertCmd.ExecuteNonQuery();
                        MessageBox.Show("Score added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    btnShowScores_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding/updating score: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            if (dgvShow.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to remove!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string studentId = dgvShow.SelectedRows[0].Cells["studentId"].Value.ToString();
            string courseId = dgvShow.SelectedRows[0].Cells["course_id"].Value.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM TableScore WHERE student_id = @StudentId AND course_id = @CourseId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Score removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Làm mới DataGridView
                        btnShowScores_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("No score found to remove!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing score: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            listBoxStudentIDMatches.SelectedIndex = -1;
            ComboBoxCourse.SelectedIndex = -1;
            txtScore.Clear();
            richTextBox_Description.Clear();
            dgvShow.DataSource = null;
        }

        private void btn_AVGScoreByCourse_Click(object sender, EventArgs e)
        {
            AVGScoreByCourse form = new AVGScoreByCourse();
            form.ShowDialog();
        }

        private void dgvShow_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvShow.Rows[e.RowIndex];
                listBoxStudentIDMatches.SelectedItem = row.Cells["studentId"].Value?.ToString();
                txtScore.Text = row.Cells["student_score"]?.Value?.ToString() ?? "";
                richTextBox_Description.Text = row.Cells["description"]?.Value?.ToString() ?? "";
            }
        }

        private void btnShowStudents_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT DISTINCT s.studentId, s.firstName, s.lastName, s.birthDate 
                        FROM TableStudents s 
                        LEFT JOIN StudentCourse sc ON s.studentId = sc.StudentId";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    studentDataTable = new DataTable();
                    conn.Open();
                    adapter.Fill(studentDataTable);

                    // Thiết lập DataGridView với các cột phù hợp
                    SetupDataGridViewForStudents();
                    dgvShow.DataSource = studentDataTable;

                    if (studentDataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy sinh viên nào có điểm hoặc đăng ký!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    listBoxStudentIDMatches.Items.Clear();
                    foreach (DataRow row in studentDataTable.Rows)
                    {
                        listBoxStudentIDMatches.Items.Add(row["studentId"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowScores_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT ts.student_id AS studentId, ts.course_id, tc.label, ts.student_score, 
                               t.firstName, t.lastName, ts.description
                        FROM TableScore ts
                        JOIN TableStudents t ON ts.student_id = t.studentId
                        JOIN TableCourses tc ON ts.course_id = tc.Id";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    scoreDataTable = new DataTable();
                    conn.Open();
                    adapter.Fill(scoreDataTable);

                    // Làm tròn điểm số trước khi hiển thị
                    foreach (DataRow row in scoreDataTable.Rows)
                    {
                        if (row["student_score"] != DBNull.Value)
                        {
                            row["student_score"] = Math.Round(Convert.ToDouble(row["student_score"]), 2);
                        }
                    }

                    // Thiết lập DataGridView với các cột phù hợp
                    SetupDataGridViewForScores();
                    dgvShow.DataSource = scoreDataTable;

                    if (scoreDataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy điểm nào!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải điểm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            LoadCoursesIntoComboBox();
            btn_Reset_Click(sender, e);
        }

        private void txtStudentID_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtStudentID.Text.Trim();
            bool isValidFormat = Regex.IsMatch(searchText, @"^\d{8}$");
            bool isEmpty = string.IsNullOrEmpty(searchText);

            if (!isValidFormat && !isEmpty)
            {
                txtStudentID.BackColor = Color.LightPink;
            }
            else
            {
                txtStudentID.BackColor = Color.White;
            }

            if (isEmpty)
            {
                listBoxStudentIDMatches.Items.Clear();
                listBoxStudentIDMatches.Visible = false;
                ComboBoxCourse.Items.Clear();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT studentId, firstName, lastName FROM TableStudents WHERE studentId LIKE @SearchText + '%'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SearchText", searchText);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    listBoxStudentIDMatches.Items.Clear();
                    int count = 0;
                    while (reader.Read())
                    {
                        string studentId = reader["studentId"].ToString();
                        string firstName = reader["firstName"].ToString();
                        string lastName = reader["lastName"].ToString();
                        string displayText = $"{studentId}: {firstName} {lastName}";
                        listBoxStudentIDMatches.Items.Add(displayText);
                        count++;
                    }

                    listBoxStudentIDMatches.Visible = (count > 0);
                    if (count == 0)
                    {
                        listBoxStudentIDMatches.Items.Add("No matches found");
                        listBoxStudentIDMatches.Visible = true;
                        ComboBoxCourse.Items.Clear();
                    }
                    else if (count == 1 && isValidFormat)
                    {
                        string studentId = searchText;
                        string courseQuery = @"
                            SELECT c.Id, c.label
                            FROM TableCourses c
                            JOIN StudentCourse sc ON c.Id = sc.CourseId
                            WHERE sc.StudentId = @StudentId";
                        SqlCommand courseCmd = new SqlCommand(courseQuery, conn);
                        courseCmd.Parameters.AddWithValue("@StudentId", studentId);
                        reader.Close(); // Đóng reader trước khi mở lại
                        conn.Close();
                        conn.Open();
                        SqlDataReader courseReader = courseCmd.ExecuteReader();

                        ComboBoxCourse.Items.Clear();
                        while (courseReader.Read())
                        {
                            ComboBoxCourse.Items.Add(new { Id = courseReader["Id"].ToString(), Label = courseReader["label"].ToString() });
                        }
                        ComboBoxCourse.DisplayMember = "Label";
                        ComboBoxCourse.ValueMember = "Id";
                    }
                }
            }
            catch (Exception ex)
            {
                listBoxStudentIDMatches.Items.Clear();
                listBoxStudentIDMatches.Items.Add($"Error: {ex.Message}");
                listBoxStudentIDMatches.Visible = true;
                ComboBoxCourse.Items.Clear();
            }
        }

        private void listBoxStudentIDMatches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxStudentIDMatches.SelectedItem == null)
            {
                ComboBoxCourse.Items.Clear();
                return;
            }

            string selectedItem = listBoxStudentIDMatches.SelectedItem.ToString();
            if (selectedItem.StartsWith("No matches") || selectedItem.StartsWith("Error"))
            {
                ComboBoxCourse.Items.Clear();
                return;
            }

            string studentId = selectedItem.Split(':')[0].Trim();
            txtStudentID.Text = studentId; // Điền mã số sinh viên vào txtStudentID
            txtStudentID.BackColor = Color.White; // Đặt lại màu nền để tránh lỗi hiển thị

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string courseQuery = @"
                        SELECT c.Id, c.label
                        FROM TableCourses c
                        JOIN StudentCourse sc ON c.Id = sc.CourseId
                        WHERE sc.StudentId = @StudentId";
                    SqlCommand cmd = new SqlCommand(courseQuery, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ComboBoxCourse.Items.Clear();
                    while (reader.Read())
                    {
                        ComboBoxCourse.Items.Add(new { Id = reader["Id"].ToString(), Label = reader["label"].ToString() });
                    }
                    ComboBoxCourse.DisplayMember = "Label";
                    ComboBoxCourse.ValueMember = "Id";

                    if (ComboBoxCourse.Items.Count == 0)
                    {
                        MessageBox.Show("This student has no registered courses!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses for student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
