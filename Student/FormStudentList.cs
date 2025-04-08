using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using OfficeOpenXml;
using System.Globalization;


namespace Day02
{
    public partial class FormStudentList: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        public FormStudentList()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadStudentData();
            progressBarStudentList.Visible = false;
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

        }
        private void SetupDataGridView()
        {
            dataGridView_listStudents.Columns.Clear();
            dataGridView_listStudents.AutoGenerateColumns = false;

            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "studentId",
                HeaderText = "Student ID"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "firstName",
                HeaderText = "First Name"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "lastName",
                HeaderText = "Last Name"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "birthDate",
                HeaderText = "Birth Date"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "gender",
                HeaderText = "Gender"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "phone",
                HeaderText = "Phone"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "address",
                HeaderText = "Address"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "email",
                HeaderText = "Email"
            });
            dataGridView_listStudents.Columns.Add(new DataGridViewImageColumn
            {
                DataPropertyName = "studentPicture",
                HeaderText = "Picture",
                ImageLayout = DataGridViewImageCellLayout.Stretch,
                Width = 100
            });
        }
        private void LoadStudentData(string searchQuery = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT studentId, firstName, lastName, birthDate, gender, phone, address, email, studentPicture FROM TableStudents";
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        query += " WHERE studentId LIKE @Search OR firstName LIKE @Search OR lastName LIKE @Search";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchQuery + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    conn.Open();
                    adapter.Fill(dt);

                    dataGridView_listStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btn_Refresh_Click(object sender, EventArgs e)
        {
            txt_Search.Clear(); 
            progressBarStudentList.Visible = true;
            progressBarStudentList.Value = 0;
            btn_Refresh.Enabled = false;

            await Task.Run(() =>
            {
                for (int i = 0; i <= 100; i += 10)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        progressBarStudentList.Value = i;
                    });
                    Thread.Sleep(100); // Giả lập thời gian xử lý (100ms mỗi bước)
                }
            });

            LoadStudentData();

            // Ẩn ProgressBar và kích hoạt lại nút Refresh
            progressBarStudentList.Visible = false;
            btn_Refresh.Enabled = true;
        
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txt_Search.Text.Trim();
            LoadStudentData(searchQuery);
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Excel Files|*.xlsx;*.xls" })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        progressBarStudentList.Visible = true;
                        progressBarStudentList.Value = 0;
                        btnImport.Enabled = false;

                        var fileInfo = new FileInfo(openFileDialog.FileName);
                        using (var package = new ExcelPackage(fileInfo))
                        {
                            var worksheet = package.Workbook.Worksheets[0];
                            int rowCount = worksheet.Dimension.Rows;

                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                for (int row = 2; row <= rowCount; row++)
                                {
                                    string studentId = worksheet.Cells[row, 1].Text.Trim();
                                    string firstName = worksheet.Cells[row, 2].Text.Trim();
                                    string lastName = worksheet.Cells[row, 3].Text.Trim();
                                    string birthDateStr = worksheet.Cells[row, 4].Text.Trim();
                                    string gender = worksheet.Cells[row, 5].Text.Trim();
                                    string phone = worksheet.Cells[row, 6].Text.Trim();
                                    string address = worksheet.Cells[row, 7].Text.Trim();

                                    string email = $"{studentId}@student.hcmute.edu.vn";

                                    // Sử dụng DateTime.TryParseExact để kiểm soát định dạng ngày
                                    DateTime birthDate;
                                    string[] dateFormats = { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "d/M/yyyy" }; // Thêm định dạng d/M/yyyy
                                    if (!DateTime.TryParseExact(birthDateStr, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
                                    {
                                        MessageBox.Show($"Invalid birth date at row {row}: {birthDateStr}. Expected formats: yyyy-MM-dd, dd/MM/yyyy, MM/dd/yyyy, or d/M/yyyy", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        continue;
                                    }

                                    string query = @"IF NOT EXISTS (SELECT 1 FROM TableStudents WHERE studentId = @StudentId)
                                            INSERT INTO TableStudents (studentId, firstName, lastName, birthDate, gender, phone, address, email)
                                            VALUES (@StudentId, @FirstName, @LastName, @BirthDate, @Gender, @Phone, @Address, @Email)";
                                    SqlCommand cmd = new SqlCommand(query, conn);
                                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                                    cmd.Parameters.AddWithValue("@LastName", lastName);
                                    cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                                    cmd.Parameters.AddWithValue("@Gender", gender);
                                    cmd.Parameters.AddWithValue("@Phone", phone);
                                    cmd.Parameters.AddWithValue("@Address", address);
                                    cmd.Parameters.AddWithValue("@Email", email);

                                    cmd.ExecuteNonQuery();

                                    int progress = (int)((row - 1) * 100.0 / (rowCount - 1));
                                    await Task.Run(() => this.Invoke((MethodInvoker)delegate { progressBarStudentList.Value = progress; }));
                                }
                            }

                            LoadStudentData();
                            MessageBox.Show("Students imported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error importing students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        progressBarStudentList.Visible = false;
                        btnImport.Enabled = true;
                    }
                }
            }
        }
    }
}
