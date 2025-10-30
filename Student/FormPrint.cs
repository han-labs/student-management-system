using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Office.Interop.Word;
using OfficeOpenXml;
using System.Drawing.Printing;
using System.Data.SqlClient;



namespace Day02
{
    public partial class FormPrint: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private System.Data.DataTable studentDataTable;
        public FormPrint()
        {
            InitializeComponent();
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }

        private void FormPrint_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            // Đặt giá trị mặc định cho DateTimePicker
            dateTimePicker_Start.Value = DateTime.Today.AddYears(-10);
            dateTimePicker_End.Value = DateTime.Today;
            // Mặc định chọn "No" cho Use Date Range
            radioBtnNo.Checked = true;
            dateTimePicker_Start.Enabled = false;
            dateTimePicker_End.Enabled = false;
            progressBarLoading.Visible = false;
        }

        private void SetupDataGridView()
        {
            dataGridView_Students.Columns.Clear();
            dataGridView_Students.AutoGenerateColumns = false;

            dataGridView_Students.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "studentId",
                HeaderText = "Student ID"
            });
            dataGridView_Students.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "firstName",
                HeaderText = "First Name"
            });
            dataGridView_Students.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "lastName",
                HeaderText = "Last Name"
            });
            DataGridViewTextBoxColumn birthDateColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "birthDate",
                HeaderText = "Birth Date"
            };
            birthDateColumn.DefaultCellStyle.Format = "dd/MM/yyyy"; // Định dạng ngày
            dataGridView_Students.Columns.Add(birthDateColumn);
            dataGridView_Students.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "gender",
                HeaderText = "Gender"
            });
            dataGridView_Students.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "phone",
                HeaderText = "Phone"
            });
            dataGridView_Students.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "address",
                HeaderText = "Address"
            });

            dataGridView_Students.Columns.Add(new DataGridViewImageColumn
            {
                DataPropertyName = "studentPicture",
                HeaderText = "Picture",
                ImageLayout = DataGridViewImageCellLayout.Stretch,
                Width = 100
            });
        }
        private async void btn_Check_Click(object sender, EventArgs e)
        {
            string selectedGender = null;
            if (radioBtn_Male.Checked) selectedGender = "Male";
            else if (radioBtn_Female.Checked) selectedGender = "Female";
            else if (radioBtn_Other.Checked) selectedGender = "Other";

           DateTime? startDate = null, endDate = null;
            if (radioBtnYes.Checked)
            {
                startDate = dateTimePicker_Start.Value.Date; // Chỉ lấy ngày, bỏ giờ
                endDate = dateTimePicker_End.Value.Date;     // Chỉ lấy ngày, bỏ giờ

                if (startDate > endDate)
                {
                    MessageBox.Show("Start date must be earlier than end date!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Hiển thị ProgressBar và vô hiệu hóa nút Check
            progressBarLoading.Visible = true;
            progressBarLoading.Value = 0;
            btn_Check.Enabled = false;

            // Giả lập tiến trình tải dữ liệu
            await System.Threading.Tasks.Task.Run(() =>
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

            // Tải dữ liệu
            LoadStudentData(selectedGender, startDate, endDate);

            // Ẩn ProgressBar và kích hoạt lại nút Check
            progressBarLoading.Visible = false;
            btn_Check.Enabled = true;
        }
        private void LoadStudentData(string gender, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT studentId, firstName, lastName, birthDate, gender, phone, address, studentPicture FROM TableStudents WHERE 1=1";
                    if (!string.IsNullOrEmpty(gender))
                    {
                        query += " AND gender = @Gender";
                    }
                    if (startDate.HasValue && endDate.HasValue)
                    {
                        query += " AND birthDate BETWEEN @StartDate AND @EndDate";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(gender))
                    {
                        cmd.Parameters.AddWithValue("@Gender", gender);
                    }
                    if (startDate.HasValue && endDate.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate.Value);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.Value);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    studentDataTable = new System.Data.DataTable();
                    conn.Open();
                    adapter.Fill(studentDataTable);

                    dataGridView_Students.DataSource = studentDataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            if (dataGridView_Students.Rows.Count == 0)
            {
                MessageBox.Show("No data to save!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text File (*.txt)|*.txt|Word Document (*.docx)|*.docx|PDF File (*.pdf)|*.pdf|Excel File (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Save Student Data";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;
                    string extension = Path.GetExtension(filePath).ToLower();

                    switch (extension)
                    {
                        case ".txt":
                            SaveToTextFile(filePath);
                            break;
                        case ".docx":
                            SaveToWordFile(filePath);
                            break;
                        case ".pdf":
                            SaveToPDFFile(filePath);
                            break;
                        case ".xlsx":
                            SaveToExcelFile(filePath);
                            break;
                        default:
                            MessageBox.Show("Unsupported file format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                    }

                    MessageBox.Show($"File saved successfully at {filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            
        }
        }

        private void SaveToTextFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // Ghi tiêu đề cột (bỏ qua cột Picture)
                for (int i = 0; i < dataGridView_Students.Columns.Count - 1; i++) // Bỏ cột cuối (Picture)
                {
                    writer.Write(dataGridView_Students.Columns[i].HeaderText);
                    if (i < dataGridView_Students.Columns.Count - 2) writer.Write("\t");
                }
                writer.WriteLine();

                // Ghi dữ liệu (bỏ qua cột Picture)
                foreach (DataGridViewRow row in dataGridView_Students.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dataGridView_Students.Columns.Count - 1; i++) // Bỏ cột cuối
                        {
                            if (i == 3 && row.Cells[i].Value != null) // Cột birthDate
                            {
                                writer.Write(DateHelper.FormatDate((DateTime)row.Cells[i].Value));
                            }
                            else
                            {
                                writer.Write(row.Cells[i].Value?.ToString() ?? "");
                            }
                            if (i < dataGridView_Students.Columns.Count - 2) writer.Write("\t");
                        }
                        writer.WriteLine();
                    }
                }
            }
        }

        private void SaveToWordFile(string filePath)
        {
            Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document doc = wordApp.Documents.Add();

            try
            {
                Table table = doc.Tables.Add(doc.Range(), dataGridView_Students.Rows.Count + 1, dataGridView_Students.Columns.Count);
                table.Borders.Enable = 1;

                for (int i = 0; i < dataGridView_Students.Columns.Count; i++)
                {
                    table.Cell(1, i + 1).Range.Text = dataGridView_Students.Columns[i].HeaderText;
                }

                for (int r = 0; r < dataGridView_Students.Rows.Count; r++)
                {
                    if (!dataGridView_Students.Rows[r].IsNewRow)
                    {
                        for (int c = 0; c < dataGridView_Students.Columns.Count; c++)
                        {
                            if (c == dataGridView_Students.Columns.Count - 1)
                            {
                                object imageData = dataGridView_Students.Rows[r].Cells[c].Value;
                                if (imageData != null && imageData != DBNull.Value)
                                {
                                    byte[] imageBytes = (byte[])imageData;
                                    string tempImagePath = Path.Combine(Path.GetTempPath(), $"tempImage_{r}.jpg");
                                    File.WriteAllBytes(tempImagePath, imageBytes);

                                    table.Cell(r + 2, c + 1).Range.InlineShapes.AddPicture(tempImagePath);
                                    File.Delete(tempImagePath);
                                }
                            }
                            else if (c == 3 && dataGridView_Students.Rows[r].Cells[c].Value != null) // Cột birthDate
                            {
                                table.Cell(r + 2, c + 1).Range.Text = DateHelper.FormatDate((DateTime)dataGridView_Students.Rows[r].Cells[c].Value);
                            }
                            else
                            {
                                table.Cell(r + 2, c + 1).Range.Text = dataGridView_Students.Rows[r].Cells[c].Value?.ToString() ?? "";
                            }
                        }
                    }
                }

                doc.SaveAs2(filePath);
            }
            finally
            {
                doc.Close();
                wordApp.Quit();
            }
        }

        private void SaveToPDFFile(string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4);
                PdfWriter.GetInstance(doc, fs);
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
                iTextSharp.text.Paragraph facultyInfoTitle = new iTextSharp.text.Paragraph("HCMC UNIVERSITY OF TECHNOLOGY AND EDUCATION\nFACULTY OF INTERNATIONAL EDUCATION\n", titleFont);
                facultyInfoTitle.Alignment = Element.ALIGN_CENTER;
                doc.Add(facultyInfoTitle);
                doc.Add(new iTextSharp.text.Paragraph("\n"));

                iTextSharp.text.Paragraph facultyInfoAddress = new iTextSharp.text.Paragraph("Address: 1 Vo Van Ngan, Thu Duc City\n", normalFont);
                facultyInfoAddress.Alignment = Element.ALIGN_LEFT;
                doc.Add(facultyInfoAddress);

                doc.Add(new iTextSharp.text.Paragraph("\n"));

                // Add Title
                iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph("Student Information List", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                // Add Date
                doc.Add(new iTextSharp.text.Paragraph($"Date: {DateTime.Now.ToString("dd/MM/yyyy")}", boldFont));

                doc.Add(new iTextSharp.text.Paragraph("\n"));

                // Add Table
                PdfPTable table = new PdfPTable(dataGridView_Students.Columns.Count);
                table.WidthPercentage = 100;

                // Table Headers
                for (int i = 0; i < dataGridView_Students.Columns.Count; i++)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(dataGridView_Students.Columns[i].HeaderText, boldFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                // Table Data
                foreach (DataGridViewRow row in dataGridView_Students.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dataGridView_Students.Columns.Count; i++)
                        {
                            if (i == dataGridView_Students.Columns.Count - 1 && row.Cells[i].Value != null && row.Cells[i].Value != DBNull.Value)
                            {
                                byte[] imageBytes = (byte[])row.Cells[i].Value;
                                iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(imageBytes);
                                image.ScaleToFit(50f, 50f);
                                PdfPCell cell = new PdfPCell(image) { FixedHeight = 50f };
                                table.AddCell(cell);
                            }
                            else if (i == 3 && row.Cells[i].Value != null) // Cột birthDate
                            {
                                table.AddCell(new PdfPCell(new Phrase(DateHelper.FormatDate((DateTime)row.Cells[i].Value), normalFont)));
                            }
                            else
                            {
                                table.AddCell(new PdfPCell(new Phrase(row.Cells[i].Value?.ToString() ?? "", normalFont)));
                            }
                        }
                    }
                }

                doc.Add(table);
                doc.Close();
            }
        }

        private void SaveToExcelFile(string filePath)
        {
            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Students");

                for (int i = 0; i < dataGridView_Students.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = dataGridView_Students.Columns[i].HeaderText;
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                for (int r = 0; r < dataGridView_Students.Rows.Count; r++)
                {
                    if (!dataGridView_Students.Rows[r].IsNewRow)
                    {
                        for (int c = 0; c < dataGridView_Students.Columns.Count; c++)
                        {
                            if (c == dataGridView_Students.Columns.Count - 1)
                            {
                                object imageData = dataGridView_Students.Rows[r].Cells[c].Value;
                                if (imageData != null && imageData != DBNull.Value)
                                {
                                    byte[] imageBytes = (byte[])imageData;
                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        var picture = worksheet.Drawings.AddPicture($"Image_{r}", ms);
                                        picture.SetPosition(r + 1, 0, c, 0);
                                        picture.SetSize(50, 50);
                                    }
                                }
                            }
                            else if (c == 3 && dataGridView_Students.Rows[r].Cells[c].Value != null) // Cột birthDate
                            {
                                worksheet.Cells[r + 2, c + 1].Value = DateHelper.FormatDate((DateTime)dataGridView_Students.Rows[r].Cells[c].Value);
                            }
                            else
                            {
                                worksheet.Cells[r + 2, c + 1].Value = dataGridView_Students.Rows[r].Cells[c].Value?.ToString() ?? "";
                            }
                        }
                    }
                }

                worksheet.Cells.AutoFitColumns();
                File.WriteAllBytes(filePath, package.GetAsByteArray());
            }
        }

        private void btnToPrinter_Click(object sender, EventArgs e)
        {
            if (dataGridView_Students.Rows.Count == 0)
            {
                MessageBox.Show("No data to print!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save Student Information as PDF",
                FileName = $"StudentInformation_{DateTime.Now.ToString("ddMMyyyy_HHmmss")}.pdf"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                SaveToPDFFile(saveFileDialog.FileName);
            }
        }

       
        

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioBtnYes_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePicker_Start.Enabled = radioBtnYes.Checked;
            dateTimePicker_End.Enabled = radioBtnYes.Checked;

        }

        private void radioBtnNo_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePicker_Start.Enabled = !radioBtnNo.Checked;
            dateTimePicker_End.Enabled = !radioBtnNo.Checked;

        }
    }
}
