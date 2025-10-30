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
    public partial class CourseStudentListForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private int courseId;
        private string courseName;
        private string semester;
        private DataTable studentDataTable;
        public CourseStudentListForm()
        {
            InitializeComponent();
        }

        public CourseStudentListForm(string courseId, string courseName, string semester)
        {
            InitializeComponent();

            // Chuyển courseId từ string sang int
            // Chuyển courseId từ string sang int
            if (!int.TryParse(courseId, out this.courseId))
            {
                MessageBox.Show($"Invalid Course ID: {courseId}. It must be a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            this.courseName = courseName;
            this.semester = semester;

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(courseName) || string.IsNullOrEmpty(semester))
            {
                MessageBox.Show($"Invalid input - Course ID: {courseId}, Course Name: {courseName}, Semester: {semester}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }


     

        private void CourseStudentListForm_Load(object sender, EventArgs e)
        {
            txtCourseName.Text = courseName ?? "Unknown";
            txtSemester.Text = semester ?? "Unknown";
            SetupDataGridView();
            LoadStudents();
        }

        private void SetupDataGridView()
        {
            dgvStudents.Columns.Clear();
            dgvStudents.AutoGenerateColumns = false;

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Order Number",
                Name = "OrderNumber",
                Width = 100
            });
            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "studentId",
                HeaderText = "Student ID",
                Width = 100
            });
            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "lastName",
                HeaderText = "Last Name",
                Width = 120
            });
            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "firstName",
                HeaderText = "First Name",
                Width = 120
            });
            DataGridViewTextBoxColumn birthDateColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "birthDate",
                HeaderText = "Birthdate",
                Width = 100
            };
            birthDateColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvStudents.Columns.Add(birthDateColumn);
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT s.studentId, s.lastName, s.firstName, s.birthDate
                        FROM TableStudents s
                        JOIN StudentCourse sc ON s.studentId = sc.StudentId
                        WHERE sc.CourseId = @CourseId AND sc.Semester = @Semester";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@Semester", semester);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    studentDataTable = new DataTable();
                    conn.Open();
                    adapter.Fill(studentDataTable);

                    if (studentDataTable.Rows.Count == 0)
                    {
                        MessageBox.Show($"No students found for Course ID: {courseId}, Semester: {semester}.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dgvStudents.DataSource = studentDataTable;

                    // Add Order Number
                    for (int i = 0; i < dgvStudents.Rows.Count; i++)
                    {
                        dgvStudents.Rows[i].Cells["OrderNumber"].Value = (i + 1).ToString();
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
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save Student List as PDF",
                FileName = $"StudentList_{courseName}_{semester}.pdf"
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
                    iTextSharp.text.Font boldFont = new iTextSharp.text.Font(baseFont, 12);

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
                    Paragraph title = new Paragraph("Student List For Course", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);

                    // Add Course Info
                    doc.Add(new Paragraph($"Course Name: {courseName}", boldFont));
                    doc.Add(new Paragraph($"Semester: {semester}", boldFont));
                    doc.Add(new Paragraph($"Date: {DateTime.Now.ToString("dd/MM/yyyy")}", boldFont));

                    doc.Add(new Paragraph("\n"));

                    // Add Table
                    PdfPTable table = new PdfPTable(5);
                    table.WidthPercentage = 100;
                    float[] widths = new float[] { 1f, 2f, 2f, 2f, 2f };
                    table.SetWidths(widths);

                    // Table Headers
                    string[] headers = { "No.", "Student ID", "Last Name", "First Name", "Birthdate" };
                    foreach (string header in headers)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, boldFont));
                        cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }

                    // Table Data
                    for (int i = 0; i < studentDataTable.Rows.Count; i++)
                    {
                        DataRow row = studentDataTable.Rows[i];
                        table.AddCell(new PdfPCell(new Phrase((i + 1).ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row["studentId"].ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row["lastName"].ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(row["firstName"].ToString(), normalFont)));
                        table.AddCell(new PdfPCell(new Phrase(Convert.ToDateTime(row["birthDate"]).ToString("dd/MM/yyyy"), normalFont)));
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

    }
}
