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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace Day02
{
    public partial class AVGResultByScore: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private DataTable resultDataTable;
        // Fix for CS0019: Ensure that 'courseDict' is properly cast or accessed as a valid object.  
        // The issue arises because 'courseDict' is declared as an object but is being used as if it were a Dictionary<int, string>.  
        // Correcting the type of 'courseDict' to Dictionary<int, string> resolves the issue.

        private Dictionary<int, string> courseDict; // Update the type of courseDict to Dictionary<int, string>

        public AVGResultByScore()
        {
            InitializeComponent();
        }

        private void AVGResultByScore_Load(object sender, EventArgs e)
        {
            LoadAllStudents();
        }
        
        private void LoadAllStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Bước 1: Lấy danh sách tất cả môn học
                    string courseQuery = "SELECT Id, label FROM TableCourses";
                    SqlCommand courseCmd = new SqlCommand(courseQuery, conn);
                    SqlDataAdapter courseAdapter = new SqlDataAdapter(courseCmd);
                    DataTable courseTable = new DataTable();
                    courseAdapter.Fill(courseTable);

                    if (courseTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No courses found in the database.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView_Results.DataSource = null;
                        return;
                    }

                    // Bước 2: Tạo DataTable với các cột động
                    resultDataTable = new DataTable();
                    resultDataTable.Columns.Add("studentId", typeof(string));
                    resultDataTable.Columns.Add("lastName", typeof(string));
                    resultDataTable.Columns.Add("firstName", typeof(string));

                    // Thêm cột cho từng môn học
                    Dictionary<int, string> courseDict = new Dictionary<int, string>();
                    foreach (DataRow courseRow in courseTable.Rows)
                    {
                        int courseId = Convert.ToInt32(courseRow["Id"]);
                        string courseLabel = courseRow["label"].ToString();
                        resultDataTable.Columns.Add($"Course_{courseId}", typeof(double)); // Cột điểm môn học
                        courseDict.Add(courseId, courseLabel);
                    }

                    // Thêm cột Average Score và Result
                    resultDataTable.Columns.Add("AverageScore", typeof(double));
                    resultDataTable.Columns.Add("Result", typeof(string));

                    // Bước 3: Lấy danh sách sinh viên và điểm
                    string studentQuery = @"
                        SELECT s.studentId, s.lastName, s.firstName, ts.course_id, ts.student_score
                        FROM TableStudents s
                        LEFT JOIN TableScore ts ON s.studentId = ts.student_id";
                    SqlCommand studentCmd = new SqlCommand(studentQuery, conn);
                    SqlDataReader reader = studentCmd.ExecuteReader();

                    // Nhóm dữ liệu theo sinh viên
                    Dictionary<string, DataRow> studentRows = new Dictionary<string, DataRow>();
                    while (reader.Read())
                    {
                        string studentId = reader["studentId"].ToString();
                        if (!studentRows.ContainsKey(studentId))
                        {
                            DataRow row = resultDataTable.NewRow();
                            row["studentId"] = studentId;
                            row["lastName"] = reader["lastName"].ToString();
                            row["firstName"] = reader["firstName"].ToString();
                            studentRows.Add(studentId, row);
                            resultDataTable.Rows.Add(row);
                        }

                        if (!reader.IsDBNull(reader.GetOrdinal("course_id")))
                        {
                            int courseId = reader.GetInt32(reader.GetOrdinal("course_id"));
                            if (!reader.IsDBNull(reader.GetOrdinal("student_score")))
                            {
                                double score = reader.GetDouble(reader.GetOrdinal("student_score"));
                                studentRows[studentId][$"Course_{courseId}"] = score;
                            }
                        }
                    }
                    reader.Close();

                    // Bước 4: Tính Average Score và Result
                    foreach (DataRow row in resultDataTable.Rows)
                    {
                        double totalScore = 0;
                        int count = 0;

                        foreach (int courseId in courseDict.Keys)
                        {
                            string columnName = $"Course_{courseId}";
                            if (row[columnName] != DBNull.Value)
                            {
                                totalScore += Convert.ToDouble(row[columnName]);
                                count++;
                            }
                        }

                        double averageScore = count > 0 ? totalScore / count : 0;
                        row["AverageScore"] = Math.Round(averageScore, 2); // Làm tròn 2 chữ số thập phân
                        row["Result"] = GetResult(averageScore);
                    }

                    // Bước 5: Cập nhật DataGridView với các cột động
                    SetupDynamicColumns(courseDict);
                    dataGridView_Results.DataSource = resultDataTable;

                    if (resultDataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No students found in the database.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading all students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_Search_Click(object sender, EventArgs e)
        {
            string studentId = txtStudentID.Text.Trim();
            string firstName = txtFirstName.Text.Trim();

            if (string.IsNullOrEmpty(studentId) && string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("Please enter Student ID or First Name to search!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadStudentBySearch(studentId, firstName);
        }

        private void LoadStudentBySearch(string studentId, string firstName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Bước 1: Tìm sinh viên theo Student ID hoặc First Name
                    string studentQuery = @"
                        SELECT s.studentId, s.lastName, s.firstName
                        FROM TableStudents s
                        WHERE (@StudentId = '' OR s.studentId = @StudentId)
                        AND (@FirstName = '' OR s.firstName LIKE @FirstName)";
                    SqlCommand studentCmd = new SqlCommand(studentQuery, conn);
                    studentCmd.Parameters.AddWithValue("@StudentId", studentId);
                    studentCmd.Parameters.AddWithValue("@FirstName", string.IsNullOrEmpty(firstName) ? "" : firstName + "%");
                    SqlDataReader studentReader = studentCmd.ExecuteReader();

                    if (!studentReader.Read())
                    {
                        MessageBox.Show("Student not found!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        studentReader.Close();
                        dataGridView_Results.DataSource = null;
                        ClearTextBoxes();
                        return;
                    }

                    // Điền thông tin sinh viên vào TextBox
                    txtStudentID.Text = studentReader["studentId"].ToString();
                    txtFirstName.Text = studentReader["firstName"].ToString();
                    txtLastName.Text = studentReader["lastName"].ToString();
                    string foundStudentId = studentReader["studentId"].ToString();
                    studentReader.Close();

                    // Bước 2: Lấy danh sách môn học mà sinh viên đã đăng ký
                    string courseQuery = @"
                        SELECT c.Id, c.label
                        FROM TableCourses c
                        JOIN StudentCourse sc ON c.Id = sc.CourseId
                        WHERE sc.StudentId = @StudentId";
                    SqlCommand courseCmd = new SqlCommand(courseQuery, conn);
                    courseCmd.Parameters.AddWithValue("@StudentId", foundStudentId);
                    SqlDataAdapter courseAdapter = new SqlDataAdapter(courseCmd);
                    DataTable courseTable = new DataTable();
                    courseAdapter.Fill(courseTable);

                    if (courseTable.Rows.Count == 0)
                    {
                        MessageBox.Show("This student has not registered for any courses.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView_Results.DataSource = null;
                        return;
                    }

                    // Bước 3: Tạo DataTable với các cột động
                    resultDataTable = new DataTable();
                    resultDataTable.Columns.Add("studentId", typeof(string));
                    resultDataTable.Columns.Add("lastName", typeof(string));
                    resultDataTable.Columns.Add("firstName", typeof(string));

                    Dictionary<int, string> courseDict = new Dictionary<int, string>();
                    foreach (DataRow courseRow in courseTable.Rows)
                    {
                        int courseId = Convert.ToInt32(courseRow["Id"]);
                        string courseLabel = courseRow["label"].ToString();
                        resultDataTable.Columns.Add($"Course_{courseId}", typeof(double));
                        courseDict.Add(courseId, courseLabel);
                    }

                    resultDataTable.Columns.Add("AverageScore", typeof(double));
                    resultDataTable.Columns.Add("Result", typeof(string));

                    // Bước 4: Lấy điểm của sinh viên
                    string scoreQuery = @"
                        SELECT s.studentId, s.lastName, s.firstName, sc.CourseId, ts.student_score
                        FROM TableStudents s
                        JOIN StudentCourse sc ON s.studentId = sc.StudentId
                        JOIN TableCourses c ON sc.CourseId = c.Id
                        LEFT JOIN TableScore ts ON s.studentId = ts.student_id AND sc.CourseId = ts.course_id
                        WHERE s.studentId = @StudentId";
                    SqlCommand scoreCmd = new SqlCommand(scoreQuery, conn);
                    scoreCmd.Parameters.AddWithValue("@StudentId", foundStudentId);
                    SqlDataReader scoreReader = scoreCmd.ExecuteReader();

                    DataRow row = resultDataTable.NewRow();
                    if (scoreReader.Read())
                    {
                        row["studentId"] = scoreReader["studentId"].ToString();
                        row["lastName"] = scoreReader["lastName"].ToString();
                        row["firstName"] = scoreReader["firstName"].ToString();

                        do
                        {
                            if (!scoreReader.IsDBNull(scoreReader.GetOrdinal("CourseId")))
                            {
                                int courseId = scoreReader.GetInt32(scoreReader.GetOrdinal("CourseId"));
                                if (!scoreReader.IsDBNull(scoreReader.GetOrdinal("student_score")))
                                {
                                    double score = scoreReader.GetDouble(scoreReader.GetOrdinal("student_score"));
                                    row[$"Course_{courseId}"] = score;
                                }
                            }
                        } while (scoreReader.Read());
                    }
                    scoreReader.Close();

                    resultDataTable.Rows.Add(row);

                    // Bước 5: Tính Average Score và Result
                    double totalScore = 0;
                    int count = 0;
                    foreach (int courseId in courseDict.Keys)
                    {
                        string columnName = $"Course_{courseId}";
                        if (row[columnName] != DBNull.Value)
                        {
                            totalScore += Convert.ToDouble(row[columnName]);
                            count++;
                        }
                    }

                    double averageScore = count > 0 ? totalScore / count : 0;
                    row["AverageScore"] = Math.Round(averageScore, 2);
                    row["Result"] = GetResult(averageScore);

                    // Bước 6: Cập nhật DataGridView
                    SetupDynamicColumns(courseDict);
                    dataGridView_Results.DataSource = resultDataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetupDynamicColumns(Dictionary<int, string> courseDict)
        {
            // Xóa các cột hiện tại và thêm lại cột cố định
            dataGridView_Results.Columns.Clear();
            dataGridView_Results.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "studentId",
                HeaderText = "Student ID",
                Width = 100
            });
            dataGridView_Results.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "lastName",
                HeaderText = "Last Name",
                Width = 120
            });
            dataGridView_Results.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "firstName",
                HeaderText = "First Name",
                Width = 120
            });

            // Thêm cột động cho các môn học
            foreach (var course in courseDict)
            {
                DataGridViewTextBoxColumn scoreColumn = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = $"Course_{course.Key}",
                    HeaderText = course.Value,
                    Width = 100,
                    DefaultCellStyle = { Format = "N2" }
                };
                dataGridView_Results.Columns.Add(scoreColumn);
            }

            // Thêm cột Average Score và Result
            DataGridViewTextBoxColumn avgColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AverageScore",
                HeaderText = "Average Score",
                Width = 100,
                DefaultCellStyle = { Format = "N2" }
            };
            dataGridView_Results.Columns.Add(avgColumn);

            DataGridViewTextBoxColumn resultColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Result",
                HeaderText = "Result",
                Width = 80
            };
            dataGridView_Results.Columns.Add(resultColumn);
        }

        private string GetResult(double averageScore)
        {
            if (averageScore >= 9 && averageScore <= 10)
                return "Excellent";
            else if (averageScore >= 8 && averageScore < 9)
                return "Good";
            else if (averageScore >= 6.5 && averageScore < 8)
                return "Fair";
            else if (averageScore >= 5 && averageScore < 6.5)
                return "Average";
            else
                return "Fail";
        }

        private void ClearTextBoxes()
        {
            txtStudentID.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
        }
        

        private void btnPrint_Click(object sender, EventArgs e)
        {
            courseDict = new Dictionary<int, string>();
            if (dataGridView_Results.Rows.Count == 0)
            {
                MessageBox.Show("No data to print!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save Average Score Report as PDF",
                FileName = $"AverageScoreReport_{DateTime.Now.ToString("ddMMyyyy_HHmmss")}.pdf"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Document doc = new Document(PageSize.A4, 36, 36, 36, 36);
                    PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    doc.Open();

                    // Fonts
                    BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(baseFont, 16);
                    iTextSharp.text.Font normalFont = new iTextSharp.text.Font(baseFont, 12);
                    iTextSharp.text.Font boldFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD);

                    // Add Logo
                    string logoPath = @"C:\Users\huynh\Pictures\My Pictures\fie_logo.png";
                    if (File.Exists(logoPath))
                    {
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                        logo.ScaleToFit(100f, 100f);
                        logo.Alignment = Element.ALIGN_LEFT;
                        doc.Add(logo);
                    }

                    // Add Faculty Info
                    Paragraph facultyInfoTitle = new Paragraph("HCMC UNIVERSITY OF TECHNOLOGY AND EDUCATION\nFACULTY OF INTERNATIONAL EDUCATION\n", titleFont);
                    facultyInfoTitle.Alignment = Element.ALIGN_CENTER;
                    doc.Add(facultyInfoTitle);
                    doc.Add(new Paragraph("\n"));

                    Paragraph facultyInfoAddress = new Paragraph("Address: 1 Vo Van Ngan, Thu Duc City\n", normalFont);
                    facultyInfoAddress.Alignment = Element.ALIGN_LEFT;
                    doc.Add(facultyInfoAddress);

                    doc.Add(new Paragraph("\n"));

                    // Add Title
                    Paragraph title = new Paragraph("Student Average Score and Result Report", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);

                    // Add Date
                    doc.Add(new Paragraph($"Date: {DateTime.Now.ToString("dd/MM/yyyy")}", boldFont));
                    doc.Add(new Paragraph("\n"));

                    // Update the problematic line in btnPrint_Click method:
                    int columnCount = 4 + courseDict.Count + 2; // No., Student ID, Last Name, First Name, [Courses], Average Score, Result
                    PdfPTable table = new PdfPTable(columnCount);
                    table.WidthPercentage = 100;
                    float[] widths = new float[columnCount];
                    widths[0] = 0.5f; // No.
                    widths[1] = 1.5f; // Student ID
                    widths[2] = 2f;   // Last Name
                    widths[3] = 2f;   // First Name
                    for (int i = 0; i < courseDict.Count; i++)
                    {
                        widths[4 + i] = 1.5f; // Các cột môn học
                    }
                    widths[columnCount - 2] = 1.5f; // Average Score
                    widths[columnCount - 1] = 1.5f; // Result
                    table.SetWidths(widths);

                    // Table Headers
                    PdfPCell cell = new PdfPCell(new Phrase("No.", boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Phrase("Student ID", boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Phrase("Last Name", boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Phrase("First Name", boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    foreach (var course in courseDict)
                    {
                        cell = new PdfPCell(new Phrase(course.Value, boldFont));
                        cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }

                    cell = new PdfPCell(new Phrase("Average Score", boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    cell = new PdfPCell(new Phrase("Result", boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    // Table Data
                    for (int i = 0; i < resultDataTable.Rows.Count; i++)
                    {
                        DataRow row = resultDataTable.Rows[i];
                        table.AddCell(new PdfPCell(new Phrase((i + 1).ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row["studentId"].ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row["lastName"].ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row["firstName"].ToString(), normalFont)));

                        foreach (int courseId in courseDict.Keys)
                        {
                            string score = row[$"Course_{courseId}"] != DBNull.Value ? Convert.ToDouble(row[$"Course_{courseId}"]).ToString("N2") : "";
                            table.AddCell(new PdfPCell(new Phrase(score, normalFont)));
                        }

                        table.AddCell(new PdfPCell(new Phrase(row["AverageScore"].ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row["Result"].ToString(), normalFont)));
                    }

                    doc.Add(table);

                    doc.Close();
                    MessageBox.Show("PDF created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error creating PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
