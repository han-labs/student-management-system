using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day02
{
    public partial class ClassList: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        private int courseId;
        private string courseName;
        private string semester;
        private string teacherName;

        public ClassList(int courseId, string courseName, string semester, string teacherName)
        {
            InitializeComponent();
            this.courseId = courseId;
            this.courseName = courseName;
            this.semester = semester;
            this.teacherName = teacherName;

            // Hiển thị thông tin lên các label
            lblSemester.Text = $"Semester: {semester}";
            lblCourseName.Text = $"Course: {courseName}";
            lblTeacherName.Text = $"Teacher: {teacherName}";

            LoadStudents();
        }
        private void LoadStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT t.studentId, t.lastName, t.firstName, t.birthDate, ts.student_score
                        FROM TableScore ts
                        JOIN TableStudents t ON ts.student_id = t.studentId
                        WHERE ts.course_id = @CourseId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvStudents.DataSource = dt;

                    // Đặt tiêu đề cho các cột
                    if (dgvStudents.Columns.Contains("studentId")) dgvStudents.Columns["studentId"].HeaderText = "Student ID";
                    if (dgvStudents.Columns.Contains("lastName")) dgvStudents.Columns["lastName"].HeaderText = "Last Name";
                    if (dgvStudents.Columns.Contains("firstName")) dgvStudents.Columns["firstName"].HeaderText = "First Name";
                    if (dgvStudents.Columns.Contains("birthDate")) dgvStudents.Columns["birthDate"].HeaderText = "Birth Date";
                    if (dgvStudents.Columns.Contains("student_score")) dgvStudents.Columns["student_score"].HeaderText = "Score";

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No scores found for this course!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvStudents.Rows.Count == 0)
            {
                MessageBox.Show("No data to print!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save Class Score List as PDF",
                FileName = $"ScoreList_{courseName}_{semester}_{DateTime.Now.ToString("ddMMyyyy_HHmmss")}.pdf"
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
                    Paragraph title = new Paragraph($"Score List for {courseName} ({semester})", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);

                    // Add Teacher and Date
                    doc.Add(new Paragraph($"Teacher: {teacherName}", boldFont));
                    doc.Add(new Paragraph($"Date: {DateTime.Now.ToString("dd/MM/yyyy")}", boldFont));
                    doc.Add(new Paragraph("\n"));

                    // Create Table
                    PdfPTable table = new PdfPTable(5); // 5 cột: No., Student ID, Last Name, First Name, Score
                    table.WidthPercentage = 100;
                    float[] widths = new float[] { 0.5f, 1.5f, 2f, 2f, 1.5f };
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

                    cell = new PdfPCell(new Phrase("Score", boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                    // Table Data
                    for (int i = 0; i < dgvStudents.Rows.Count; i++)
                    {
                        DataGridViewRow row = dgvStudents.Rows[i];
                        table.AddCell(new PdfPCell(new Phrase((i + 1).ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row.Cells["studentId"].Value?.ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row.Cells["lastName"].Value?.ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row.Cells["firstName"].Value?.ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row.Cells["student_score"].Value != null ? Convert.ToDouble(row.Cells["student_score"].Value).ToString("N2") : "N/A", normalFont)));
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

        private void lblCourseName_Click(object sender, EventArgs e)
        {

        }
    }
}
