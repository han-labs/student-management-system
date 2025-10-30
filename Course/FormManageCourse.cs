using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day02
{
    public partial class FormManageCourse: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private DataTable courseDataTable;
        public FormManageCourse()
        {
            InitializeComponent();
            dataGridView_Courses.SelectionChanged += dataGridView_Courses_SelectionChanged;
            dataGridView_Courses.DoubleClick += dataGridView_Courses_DoubleClick; 
            listBoxCourseMatches.SelectedIndexChanged += listBoxCourseMatches_SelectedIndexChanged; 
        }

        private void FormManageCourse_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadCourseData(); 
            UpdateTotalCourses(); 
            progressBarLoading.Visible = false;
            UpdateNavigationButtonStates();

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


            txt_CourseID.TextChanged += txt_CourseID_TextChanged;
            txtSelectCourse.TextChanged += txt_Label_TextChanged;
            txt_Period.TextChanged += txt_Period_TextChanged;
        }

        private void SetupDataGridView()
        {
            dataGridView_Courses.Columns.Clear();
            dataGridView_Courses.AutoGenerateColumns = false;

            dataGridView_Courses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Course ID"
            });
            dataGridView_Courses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "label",
                HeaderText = "Label"
            });
            dataGridView_Courses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "period",
                HeaderText = "Period"
            });
            dataGridView_Courses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "description",
                HeaderText = "Description"
            });
            dataGridView_Courses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "semester",
                HeaderText = "Semester"
            });
        }

        private void LoadCourseData(string searchQuery = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, label, period, description, semester FROM TableCourses";
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        query += " WHERE label LIKE @Search OR description LIKE @Search";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchQuery + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    courseDataTable = new DataTable();
                    conn.Open();
                    adapter.Fill(courseDataTable);

                    dataGridView_Courses.DataSource = courseDataTable;
                    UpdateTotalCourses();
                    UpdateNavigationButtonStates();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading course data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTotalCourses()
        {
            int rowCount = dataGridView_Courses.Rows.Count;
            int actualCount = rowCount > 0 ? rowCount - 1 : 0;
            lblTotalCourses.Text = $"Total Courses: {actualCount}";
        }

        private void CheckCourseIdInDatabase(string courseId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, label, period, semester FROM TableCourses WHERE Id LIKE @CourseId + '%'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    listBoxCourseMatches.Items.Clear();
                    int matchCount = 0;

                    while (reader.Read())
                    {
                        matchCount++;
                        string info = $"{reader["Id"]}: {reader["label"]}, Period: {reader["period"]}, Semester: {reader["semester"]}";
                        listBoxCourseMatches.Items.Add(info);
                    }

                    if (matchCount > 0)
                    {
                        listBoxCourseMatches.Visible = true;
                        btn_Add.Enabled = false;
                    }
                    else
                    {
                        if (Regex.IsMatch(courseId, @"^\d+$"))
                        {
                            listBoxCourseMatches.Items.Add("No matching course found. You can add a new course.");
                            listBoxCourseMatches.Visible = false;
                            btn_Add.Enabled = true;
                        }
                        else
                        {
                            listBoxCourseMatches.Items.Add("No matches yet. Keep typing...");
                            listBoxCourseMatches.Visible = true;
                            btn_Add.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                listBoxCourseMatches.Items.Clear();
                listBoxCourseMatches.Items.Add($"Error: {ex.Message}");
                listBoxCourseMatches.Visible = true;
                btn_Add.Enabled = false;
            }
        }


        private void listBoxCourseMatches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxCourseMatches.SelectedItem == null) return;

            string selectedItem = listBoxCourseMatches.SelectedItem.ToString();
            if (selectedItem.StartsWith("No matches") || selectedItem.StartsWith("Error")) return;

            string courseId = selectedItem.Split(':')[0].Trim();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, label, period, description, semester FROM TableCourses WHERE Id = @CourseId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txt_CourseID.Text = reader["Id"].ToString();
                        txtSelectCourse.Text = reader["label"] != DBNull.Value ? reader["label"].ToString() : "";
                        txt_Period.Text = reader["period"] != DBNull.Value ? reader["period"].ToString().Trim() : "";
                        richTextBox_Description.Text = reader["description"] != DBNull.Value ? reader["description"].ToString() : "";
                        comboBox_Semester.SelectedItem = reader["semester"] != DBNull.Value ? reader["semester"].ToString() : "Semester 1";

                        btn_Edit.Enabled = true;
                        btn_Remove.Enabled = true;
                        btn_Add.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Course not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                string courseId = txt_CourseID.Text.Trim();
                string label = txtSelectCourse.Text.Trim();
                string period = txt_Period.Text.Trim();
                string description = richTextBox_Description.Text.Trim();
                string semester = comboBox_Semester.SelectedItem?.ToString() ?? "Semester 1";

                if (!ValidateInput(courseId, label, period))
                    return;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO TableCourses 
                           (Id, label, period, description, semester) 
                           VALUES 
                           (@CourseId, @Label, @Period, @Description, @Semester)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@Label", label);
                    cmd.Parameters.AddWithValue("@Period", period);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Semester", semester);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Course added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadCourseData();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}\nError Number: {ex.Number}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                string courseId = txt_CourseID.Text.Trim();
                string label = txtSelectCourse.Text.Trim();
                string period = txt_Period.Text.Trim();
                string description = richTextBox_Description.Text.Trim();
                string semester = comboBox_Semester.SelectedItem?.ToString() ?? "Semester 1";

                if (!ValidateInput(courseId, label, period))
                    return;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE TableCourses 
                           SET label = @Label, 
                               period = @Period, 
                               description = @Description,
                               semester = @Semester 
                           WHERE Id = @CourseId";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@Label", label);
                    cmd.Parameters.AddWithValue("@Period", period);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Semester", semester);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Course updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCourseData();
                    }
                    else
                    {
                        MessageBox.Show("Course not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}\nError Number: {ex.Number}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            try
            {
                string courseId = txt_CourseID.Text.Trim();
                if (string.IsNullOrEmpty(courseId))
                {
                    MessageBox.Show("Please enter a Course ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this course?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM TableCourses WHERE Id = @CourseId";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@CourseId", courseId);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Course deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadCourseData(); // Cập nhật DataGridView
                        }
                        else
                        {
                            MessageBox.Show("Course not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btn_Search_Click(object sender, EventArgs e)
        {
            progressBarLoading.Visible = true;
            progressBarLoading.Value = 0;
            btn_Search.Enabled = false;

            await Task.Run(() =>
            {
                for (int i = 0; i <= 100; i += 10)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        progressBarLoading.Value = i;
                    });
                    System.Threading.Thread.Sleep(100);
                }
            });

            string searchQuery = txt_Search.Text.Trim();
            LoadCourseData(searchQuery);

            progressBarLoading.Visible = false;
            btn_Search.Enabled = true;
        }

        private async void btn_Refresh_Click(object sender, EventArgs e)
        {
            txt_Search.Clear();
            progressBarLoading.Visible = true;
            progressBarLoading.Value = 0;
            btn_Refresh.Enabled = false;

            await Task.Run(() =>
            {
                for (int i = 0; i <= 100; i += 10)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        progressBarLoading.Value = i;
                    });
                    System.Threading.Thread.Sleep(100);
                }
            });

            LoadCourseData();

            progressBarLoading.Visible = false;
            btn_Refresh.Enabled = true;
        }


        private bool ValidateInput(string courseId, string label, string period)
        {
            if (string.IsNullOrEmpty(courseId))
            {
                txt_CourseID.BackColor = Color.LightPink;
                toolTip1.Show("Course ID is required!", txt_CourseID, 2000);
                return false;
            }
            if (string.IsNullOrEmpty(label))
            {
                txtSelectCourse.BackColor = Color.LightPink;
                toolTip1.Show("Label is required!", txtSelectCourse, 2000);
                return false;
            }
            if (string.IsNullOrEmpty(period))
            {
                txt_Period.BackColor = Color.LightPink;
                toolTip1.Show("Period is required!", txt_Period, 2000);
                return false;
            }

            // Validate that period is greater than 10
            if (!int.TryParse(period, out int periodValue) || periodValue <= 10)
            {
                txt_Period.BackColor = Color.LightPink;
                toolTip1.Show("Period must be a number greater than 10!", txt_Period, 2000);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txt_CourseID.Clear();
            txtSelectCourse.Clear();
            txt_Period.Clear();
            richTextBox_Description.Clear();
            comboBox_Semester.SelectedIndex = 0;
            listBoxCourseMatches.Items.Clear();
            listBoxCourseMatches.Visible = false;
            btn_Add.Enabled = true;
            btn_Edit.Enabled = false;
            btn_Remove.Enabled = false;

            txt_CourseID.BackColor = Color.White;
            txtSelectCourse.BackColor = Color.White;
            txt_Period.BackColor = Color.White;
        }

        private void txt_CourseID_TextChanged(object sender, EventArgs e)
        {
            bool isValidFormat = Regex.IsMatch(txt_CourseID.Text, @"^\d+$");
            bool isEmpty = string.IsNullOrEmpty(txt_CourseID.Text);

            if (!isValidFormat && !isEmpty)
            {
                txt_CourseID.BackColor = Color.LightPink;
                toolTip1.Show("Course ID must be numeric!", txt_CourseID, 2000);
                btn_Add.Enabled = false;
                btn_Edit.Enabled = false;
                btn_Remove.Enabled = false;
            }
            else
            {
                txt_CourseID.BackColor = Color.White;
                toolTip1.Hide(txt_CourseID);
            }

            if (!isEmpty)
            {
                CheckCourseIdInDatabase(txt_CourseID.Text);

                // Check if the exact ID exists in the database to enable Edit and Remove
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT COUNT(*) FROM TableCourses WHERE Id = @CourseId";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@CourseId", txt_CourseID.Text);

                        conn.Open();
                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            btn_Edit.Enabled = true;
                            btn_Remove.Enabled = true;
                            btn_Add.Enabled = false; // Disable Add since the course exists
                        }
                        else
                        {
                            btn_Edit.Enabled = false;
                            btn_Remove.Enabled = false;
                            if (isValidFormat)
                            {
                                btn_Add.Enabled = true; // Enable Add if the ID doesn't exist
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error checking Course ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                listBoxCourseMatches.Items.Clear();
                listBoxCourseMatches.Visible = false;
                btn_Add.Enabled = true;
                btn_Edit.Enabled = false;
                btn_Remove.Enabled = false;
            }
        }

        private void txt_Label_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtSelectCourse.Text, @"^[a-zA-Z\s]+$") && !string.IsNullOrEmpty(txtSelectCourse.Text))
            {
                txtSelectCourse.BackColor = Color.LightPink;
                toolTip1.Show("Label cannot contain numbers or special characters!", txtSelectCourse, 2000);
            }
            else
            {
                txtSelectCourse.BackColor = Color.White;
                toolTip1.Hide(txtSelectCourse);
            }
        }

        private void txt_Period_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_Period.Text, @"^\d+$") && !string.IsNullOrEmpty(txt_Period.Text))
            {
                txt_Period.BackColor = Color.LightPink;
                toolTip1.Show("Period must be numeric!", txt_Period, 2000);
            }
            else if (int.TryParse(txt_Period.Text, out int periodValue) && periodValue <= 10)
            {
                txt_Period.BackColor = Color.LightPink;
                toolTip1.Show("Period must be greater than 10!", txt_Period, 2000);
            }
            else
            {
                txt_Period.BackColor = Color.White;
                toolTip1.Hide(txt_Period);
            }
        }

        private void dataGridView_Courses_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView_Courses.SelectedRows.Count == 0) return;

            DataGridViewRow selectedRow = dataGridView_Courses.SelectedRows[0];
            if (selectedRow.IsNewRow) return;

            try
            {
                txt_CourseID.Text = selectedRow.Cells[0].Value?.ToString() ?? "";
                txtSelectCourse.Text = selectedRow.Cells[1].Value?.ToString() ?? "";
                txt_Period.Text = selectedRow.Cells[2].Value?.ToString().Trim() ?? "";
                richTextBox_Description.Text = selectedRow.Cells[3].Value?.ToString() ?? "";
                comboBox_Semester.SelectedItem = selectedRow.Cells[4].Value?.ToString() ?? "Semester 1";

                btn_Edit.Enabled = true;
                btn_Remove.Enabled = true;
                btn_Add.Enabled = false;

                UpdateNavigationButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            if (dataGridView_Courses.Rows.Count <= 1) return; // No rows or only the new row
            dataGridView_Courses.ClearSelection();
            dataGridView_Courses.Rows[0].Selected = true;

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dataGridView_Courses.Rows.Count <= 1) return; // No rows or only the new row
            int currentIndex = dataGridView_Courses.SelectedRows.Count > 0 ? dataGridView_Courses.SelectedRows[0].Index : -1;
            if (currentIndex < 0 || currentIndex >= dataGridView_Courses.Rows.Count - 2) return; // Already at the last row
            dataGridView_Courses.ClearSelection();
            dataGridView_Courses.Rows[currentIndex + 1].Selected = true;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (dataGridView_Courses.Rows.Count <= 1) return; // No rows or only the new row
            int currentIndex = dataGridView_Courses.SelectedRows.Count > 0 ? dataGridView_Courses.SelectedRows[0].Index : -1;
            if (currentIndex <= 0) return; // Already at the first row
            dataGridView_Courses.ClearSelection();
            dataGridView_Courses.Rows[currentIndex - 1].Selected = true;
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            if (dataGridView_Courses.Rows.Count <= 1) return; // No rows or only the new row
            dataGridView_Courses.ClearSelection();
            dataGridView_Courses.Rows[dataGridView_Courses.Rows.Count - 2].Selected = true;
        }


        private void UpdateNavigationButtonStates()
        {
            if (dataGridView_Courses.Rows.Count <= 1) // No rows or only the new row
            {
                btnFirst.Enabled = false;
                btnNext.Enabled = false;
                btnPrevious.Enabled = false;
                btnLast.Enabled = false;
                return;
            }

            int currentIndex = dataGridView_Courses.SelectedRows.Count > 0 ? dataGridView_Courses.SelectedRows[0].Index : -1;
            btnFirst.Enabled = currentIndex > 0;
            btnPrevious.Enabled = currentIndex > 0;
            btnNext.Enabled = currentIndex < dataGridView_Courses.Rows.Count - 2;
            btnLast.Enabled = currentIndex < dataGridView_Courses.Rows.Count - 2;
        }

        private void dataGridView_Courses_DoubleClick(object sender, EventArgs e)
        {

            if (dataGridView_Courses.SelectedRows.Count == 1)
            {
                DataGridViewRow selectedRow = dataGridView_Courses.SelectedRows[0];
                if (selectedRow.IsNewRow) return; // Bỏ qua hàng mới (nếu có)

                string courseId = selectedRow.Cells[0].Value?.ToString();
                string courseName = selectedRow.Cells[1].Value?.ToString();
                string semester = selectedRow.Cells[4].Value?.ToString();

                // Debug: Hiển thị thông tin hàng được chọn
                string debugInfo = $"Selected Row Data - Index: {selectedRow.Index}, Course ID: {courseId}, Course Name: {courseName}, Semester: {semester}";
                MessageBox.Show(debugInfo, "Debug Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (!string.IsNullOrEmpty(courseId) && !string.IsNullOrEmpty(courseName) && !string.IsNullOrEmpty(semester))
                {
                    CourseStudentListForm courseStudentListForm = new CourseStudentListForm(courseId, courseName, semester);
                    courseStudentListForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Could not retrieve Course ID, Course Name, or Semester.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a course to view student list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


    }
}
