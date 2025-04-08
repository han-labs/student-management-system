using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using OfficeOpenXml;
using System.Globalization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Day02
{
    public partial class FormAddStudent : Form
    {
        private string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security = True;Connect Timeout=30;Encrypt=False";
        public FormAddStudent()
        {
            InitializeComponent();
            dateTimePicker_BirthDate.MaxDate = DateTime.Today;
            dateTimePicker_BirthDate.Value = DateTime.Today.AddYears(-18);
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }


        private void CheckStudentIdInDatabase(string studentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT studentId, firstName, lastName, birthDate, gender, phone FROM TableStudents WHERE studentId LIKE @StudentId + '%'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    listBoxStudentMatches.Items.Clear();
                    int matchCount = 0;

                    while (reader.Read())
                    {
                        matchCount++;
                        string info = $"{reader["studentId"]}: {reader["firstName"]} {reader["lastName"]}, Birth: {reader["birthDate"]:yyyy-MM-dd}, Gender: {reader["gender"]}, Phone: {reader["phone"]}";
                        listBoxStudentMatches.Items.Add(info);
                    }

                    if (matchCount > 0)
                    {
                        listBoxStudentMatches.Visible = true;
                        btn_Add.Enabled = false; // Vô hiệu hóa nút Add nếu có trùng
                    }
                    else
                    {
                        if (Regex.IsMatch(studentId, @"^\d{8}$")) // Nếu nhập đủ 8 số và không trùng
                        {
                            listBoxStudentMatches.Items.Add("No matching student found. You can add a new student.");
                            listBoxStudentMatches.Visible = false; // Ẩn ngay khi hợp lệ
                            btn_Add.Enabled = true;
                        }
                        else
                        {
                            listBoxStudentMatches.Items.Add("No matches yet. Keep typing...");
                            listBoxStudentMatches.Visible = true;
                            btn_Add.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                listBoxStudentMatches.Items.Clear();
                listBoxStudentMatches.Items.Add($"Error: {ex.Message}");
                listBoxStudentMatches.Visible = true;
                btn_Add.Enabled = false;
            }
        }



        private void FormAddStudent_Load(object sender, EventArgs e)
        {
            txt_studentID.TextChanged += txt_studentID_TextChanged;
            txt_firstName.TextChanged += txt_firstName_TextChanged;
            txt_lastName.TextChanged += txt_lastName_TextChanged;
            txt_Phone.TextChanged += txt_Phone_TextChanged;

            // Đặt vị trí ListBox phía trên txt_studentID
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
            Form frm = new MainForm();
            frm.Show();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                string studentId = txt_studentID.Text.Trim();
                string firstName = txt_firstName.Text.Trim();
                string lastName = txt_lastName.Text.Trim();
                DateTime birthDate = dateTimePicker_BirthDate.Value;
                string gender = GetSelectedGender();
                string phone = txt_Phone.Text.Trim();
                string address = richTextBox_Address.Text.Trim();

                if (!ValidateInput(studentId, firstName, lastName, phone))
                    return;

                string email = $"{studentId}@student.hcmute.edu.vn"; // Tạo email

                byte[] imageData = null;
                if (pictureBox_uploadImage.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pictureBox_uploadImage.Image.Save(ms, pictureBox_uploadImage.Image.RawFormat);
                        imageData = ms.ToArray();
                    }
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO TableStudents 
                           (studentId, firstName, lastName, birthDate, gender, phone, address, email, studentPicture) 
                           VALUES 
                           (@StudentId, @FirstName, @LastName, @BirthDate, @Gender, @Phone, @Address, @Email, @Picture)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Picture", (object)imageData ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    listBoxStudentMatches.Items.Clear();
                    listBoxStudentMatches.Visible = false;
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

        private string GetSelectedGender()
        {
            if (radioBtn_Male.Checked)
                return "Male";
            if (radioBtn_Female.Checked)
                return "Female";
            if (radioBtn_Other.Checked)
                return "Other";
            return null;
        }


        private bool ValidateInput(string studentId, string firstName, string lastName, string phone)
        {
            /*if (string.IsNullOrEmpty(studentId))
            {
                MessageBox.Show("Student ID is required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("First Name is required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!Regex.IsMatch(firstName, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("First Name cannot contain numbers or special characters!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Kiểm tra Last Name - chỉ chứa chữ cái, không có số
            if (string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Last Name is required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!Regex.IsMatch(lastName, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Last Name cannot contain numbers or special characters!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!string.IsNullOrEmpty(phone) && !System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{10}$"))
            {
                MessageBox.Show("Phone number must be 10 digits!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (GetSelectedGender() == null)
            {
                MessageBox.Show("Please select a gender!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            DateTime birthDate = dateTimePicker_BirthDate.Value; // Sửa thành System.DateTime

            int age = CalculateAge(birthDate);
            if (age < 10 || age > 100)
            {
                MessageBox.Show($"Student age must be between 10 and 100 years old!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;*/

            if (string.IsNullOrEmpty(studentId))
            {
                txt_studentID.BackColor = Color.LightPink;
                toolTip1.Show("Student ID is required!", txt_studentID, 2000);
                return false;
            }
            if (string.IsNullOrEmpty(firstName))
            {
                txt_firstName.BackColor = Color.LightPink;
                toolTip1.Show("First Name is required!", txt_firstName, 2000);
                return false;
            }
            if (string.IsNullOrEmpty(lastName))
            {
                txt_lastName.BackColor = Color.LightPink;
                toolTip1.Show("Last Name is required!", txt_lastName, 2000);
                return false;
            }
            if (GetSelectedGender() == null)
            {
                MessageBox.Show("Please select a gender!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            int age = CalculateAge(dateTimePicker_BirthDate.Value);
            if (age < 10 || age > 100)
            {
                MessageBox.Show("Student age must be between 10 and 100 years old!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private int CalculateAge(DateTime birthDate) // Sửa tham số thành System.DateTime
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
        private void ClearForm()
        {
            txt_studentID.Clear();
            txt_firstName.Clear();
            txt_lastName.Clear();
            txt_Phone.Clear();
            richTextBox_Address.Clear();
            dateTimePicker_BirthDate.Value = DateTime.Today;
            radioBtn_Male.Checked = false;
            radioBtn_Female.Checked = false;
            radioBtn_Other.Checked = false;
            pictureBox_uploadImage.Image = null;
        }

        private void btn_uploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Image Files|*.jpg;*.png;*.bmp" })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBox_uploadImage.Image = Image.FromFile(openFileDialog.FileName);
                        pictureBox_uploadImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dateTimePicker_BirthDate_ValueChanged(object sender, EventArgs e)
        {
            int age = CalculateAge(dateTimePicker_BirthDate.Value);

        }


        private void SetGender(string gender)
        {
            switch (gender.ToLower())
            {
                case "male":
                    radioBtn_Male.Checked = true;
                    break;
                case "female":
                    radioBtn_Female.Checked = true;
                    break;
                case "other":
                    radioBtn_Other.Checked = true;
                    break;
            }
        }

        private void btn_ImportFileExcel_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Excel Files|*.xlsx;*.xls" })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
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

                                    if (row == 2)
                                    {
                                        txt_studentID.Text = studentId;
                                        txt_firstName.Text = firstName;
                                        txt_lastName.Text = lastName;
                                        dateTimePicker_BirthDate.Value = birthDate;
                                        SetGender(gender);
                                        txt_Phone.Text = phone;
                                        richTextBox_Address.Text = address;
                                        if (this.Controls.ContainsKey("txt_Email"))
                                            txt_Email.Text = email;
                                    }
                                }
                            }

                            MessageBox.Show("Students imported successfully! You can edit the first record now.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error importing students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void linkLabel_Back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void btnHelpStudentID_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Student ID must be included 8 digits characters", "Guide");
        }

        private void txt_studentID_TextChanged(object sender, EventArgs e)
        {
            bool isValidFormat = Regex.IsMatch(txt_studentID.Text, @"^\d{8}$");
            bool isEmpty = string.IsNullOrEmpty(txt_studentID.Text);

            if (!isValidFormat && !isEmpty)
            {
                txt_studentID.BackColor = Color.LightPink;
                toolTip1.Show("Student ID must be 8 digits!", txt_studentID, 2000);
            }
            else
            {
                txt_studentID.BackColor = Color.White;
                toolTip1.Hide(txt_studentID);
            }

            // Truy vấn database ngay từ ký tự đầu tiên
            if (!isEmpty)
            {
                CheckStudentIdInDatabase(txt_studentID.Text);
            }
            else
            {
                listBoxStudentMatches.Items.Clear();
                listBoxStudentMatches.Visible = false;
                btn_Add.Enabled = true;
            }

            // Ẩn ListBox nếu Student ID hợp lệ (8 chữ số) và không trùng
            if (isValidFormat && listBoxStudentMatches.Items.Count == 0)
            {
                listBoxStudentMatches.Visible = false;
                btn_Add.Enabled = true;
            }
        }

        private void txt_firstName_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_firstName.Text, @"^[a-zA-Z\s]+$") && !string.IsNullOrEmpty(txt_firstName.Text))
            {
                txt_firstName.BackColor = Color.LightPink;
                toolTip1.Show("First Name cannot contain numbers or special characters!", txt_firstName, 2000);
            }
            else
            {
                txt_firstName.BackColor = Color.White;
                toolTip1.Hide(txt_firstName);
            }
        }

        private void txt_lastName_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_lastName.Text, @"^[a-zA-Z\s]+$") && !string.IsNullOrEmpty(txt_lastName.Text))
            {
                txt_lastName.BackColor = Color.LightPink;
                toolTip1.Show("Last Name cannot contain numbers or special characters!", txt_lastName, 2000);
            }
            else
            {
                txt_lastName.BackColor = Color.White;
                toolTip1.Hide(txt_lastName);
            }
        }

        private void txt_Phone_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_Phone.Text, @"^\d{10}$") && !string.IsNullOrEmpty(txt_Phone.Text))
            {
                txt_Phone.BackColor = Color.LightPink;
                toolTip1.Show("Phone must be 10 digits!", txt_Phone, 2000);
            }
            else
            {
                txt_Phone.BackColor = Color.White;
                toolTip1.Hide(txt_Phone);
            }
        }
    }
}
