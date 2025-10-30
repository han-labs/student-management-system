using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Office.Interop.Word;
using OfficeOpenXml;
using System.Drawing.Printing;
using System.Data.SqlClient;

namespace Day02.Course
{
    public partial class PrintCourseForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private System.Data.DataTable courseDataTable;
        public PrintCourseForm()
        {
            InitializeComponent();
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            LoadCourseData();
        }

        private void LoadCourseData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, label, period, description FROM TableCourses";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    courseDataTable = new System.Data.DataTable();
                    conn.Open();
                    adapter.Fill(courseDataTable);

                    SetupDataGridView();
                    dgvPrintCourse.DataSource = courseDataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading course data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            dgvPrintCourse.Columns.Clear();
            dgvPrintCourse.AutoGenerateColumns = false;

            dgvPrintCourse.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID"
            });
            dgvPrintCourse.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "label",
                HeaderText = "Label"
            });
            dgvPrintCourse.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "period",
                HeaderText = "Period"
            });
            dgvPrintCourse.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "description",
                HeaderText = "Description"
            });
        }
        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            if (dgvPrintCourse.Rows.Count == 0)
            {
                MessageBox.Show("No data to save!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text File (*.txt)|*.txt|Word Document (*.docx)|*.docx|PDF File (*.pdf)|*.pdf|Excel File (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Save Course Data";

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
                for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
                {
                    writer.Write(dgvPrintCourse.Columns[i].HeaderText);
                    if (i < dgvPrintCourse.Columns.Count - 1) writer.Write("\t");
                }
                writer.WriteLine();

                foreach (DataGridViewRow row in dgvPrintCourse.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
                        {
                            writer.Write(row.Cells[i].Value?.ToString() ?? "");
                            if (i < dgvPrintCourse.Columns.Count - 1) writer.Write("\t");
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
                Table table = doc.Tables.Add(doc.Range(), dgvPrintCourse.Rows.Count + 1, dgvPrintCourse.Columns.Count);
                table.Borders.Enable = 1;

                for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
                {
                    table.Cell(1, i + 1).Range.Text = dgvPrintCourse.Columns[i].HeaderText;
                }

                for (int r = 0; r < dgvPrintCourse.Rows.Count; r++)
                {
                    if (!dgvPrintCourse.Rows[r].IsNewRow)
                    {
                        for (int c = 0; c < dgvPrintCourse.Columns.Count; c++)
                        {
                            table.Cell(r + 2, c + 1).Range.Text = dgvPrintCourse.Rows[r].Cells[c].Value?.ToString() ?? "";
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

                PdfPTable table = new PdfPTable(dgvPrintCourse.Columns.Count);
                table.WidthPercentage = 100;

                for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(dgvPrintCourse.Columns[i].HeaderText));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvPrintCourse.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
                        {
                            table.AddCell(row.Cells[i].Value?.ToString() ?? "");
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
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Courses");

                for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = dgvPrintCourse.Columns[i].HeaderText;
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                for (int r = 0; r < dgvPrintCourse.Rows.Count; r++)
                {
                    if (!dgvPrintCourse.Rows[r].IsNewRow)
                    {
                        for (int c = 0; c < dgvPrintCourse.Columns.Count; c++)
                        {
                            worksheet.Cells[r + 2, c + 1].Value = dgvPrintCourse.Rows[r].Cells[c].Value?.ToString() ?? "";
                        }
                    }
                }

                worksheet.Cells.AutoFitColumns();
                File.WriteAllBytes(filePath, package.GetAsByteArray());
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvPrintCourse.Rows.Count == 0)
            {
                MessageBox.Show("No data to print!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(PrintPage);

            PrintDialog printDialog = new PrintDialog
            {
                Document = printDoc
            };

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }
        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int x = 50, y = 50;
            int cellHeight = 20;
            int cellWidth = 150;

            for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
            {
                g.DrawRectangle(Pens.Black, x + i * cellWidth, y, cellWidth, cellHeight);
                g.DrawString(dgvPrintCourse.Columns[i].HeaderText, new System.Drawing.Font("Arial", 10, FontStyle.Bold), Brushes.Black, x + i * cellWidth + 2, y + 2);
            }

            y += cellHeight;
            foreach (DataGridViewRow row in dgvPrintCourse.Rows)
            {
                if (!row.IsNewRow)
                {
                    for (int i = 0; i < dgvPrintCourse.Columns.Count; i++)
                    {
                        string cellValue = row.Cells[i].Value?.ToString() ?? "";
                        g.DrawRectangle(Pens.Black, x + i * cellWidth, y, cellWidth, cellHeight);
                        g.DrawString(cellValue, new System.Drawing.Font("Arial", 10), Brushes.Black, x + i * cellWidth + 2, y + 2);
                    }
                    y += cellHeight;
                }
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
