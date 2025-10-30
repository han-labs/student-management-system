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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Day02
{
    public partial class ManageStudentsForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private DataTable studentDataTable;
        private byte[] currentImageData; 
        private bool isImageChanged = false;
        private DataGridViewLinkColumn courseLinkColumn;
        public ManageStudentsForm()
        {
            InitializeComponent();
            btnHelpStudentID.Click += btnHelpStudentID_Click;
            dataGridView_Students.SelectionChanged += dataGridView_Students_SelectionChanged; // Thêm sự kiện

        }

        private void ManageStudentsForm_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadStudentData(); // Load dữ liệu khi mở form
            UpdateTotalStudents(); // Cập nhật tổng số sinh viên
            progressBarLoading.Visible = false;

            // Gán sự kiện TextChanged cho các TextBox để kiểm tra đầu vào
            txt_StudentID.TextChanged += txt_StudentID_TextChanged;
            txt_FirstName.TextChanged += txt_FirstName_TextChanged;
            txt_LastName.TextChanged += txt_LastName_TextChanged;
            txt_Phone.TextChanged += txt_Phone_TextChanged;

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
            birthDateColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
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
            courseLinkColumn = new DataGridViewLinkColumn
            {
                HeaderText = "Selected Courses",
                Text = "Detail",
                UseColumnTextForLinkValue = true,
                Width = 100,
                Name = "SelectedCourses"
            };
            dataGridView_Students.Columns.Add(courseLinkColumn);
        }


        private void LoadStudentData(string searchQuery = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT studentId, firstName, lastName, birthDate, gender, phone, address, studentPicture FROM TableStudents";
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        query += " WHERE firstName LIKE @Search OR lastName LIKE @Search OR address LIKE @Search";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchQuery + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    studentDataTable = new DataTable();
                    conn.Open();
                    adapter.Fill(studentDataTable);

                    dataGridView_Students.DataSource = studentDataTable;
                    UpdateTotalStudents();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetCourseName(string courseId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT label FROM TableCourses WHERE Id = @CourseId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result?.ToString() ?? "Unknown Course";
                }
            }
            catch (Exception)
            {
                return "Unknown Course";
            }
        }
        private void UpdateTotalStudents()
        {
            int rowCount = dataGridView_Students.Rows.Count;
            int actualCount = rowCount > 0 ? rowCount - 1 : 0;
            lblTotalStudents.Text = $"Total Students: {actualCount}";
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
                        string info = $"{reader["studentId"]}: {reader["firstName"]} {reader["lastName"]}, Birth: {DateHelper.FormatDate((DateTime)reader["birthDate"])}, Gender: {reader["gender"]}, Phone: {reader["phone"]}";
                        listBoxStudentMatches.Items.Add(info);
                    }

                    if (matchCount > 0)
                    {
                        listBoxStudentMatches.Visible = true;
                        btn_Add.Enabled = false;
                    }
                    else
                    {
                        if (Regex.IsMatch(studentId, @"^\d{8}$"))
                        {
                            listBoxStudentMatches.Items.Add("No matching student found. You can add a new student.");
                            listBoxStudentMatches.Visible = false;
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

        private void listBoxStudentMatches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxStudentMatches.SelectedItem == null) return;

            string selectedItem = listBoxStudentMatches.SelectedItem.ToString();
            if (selectedItem.StartsWith("No matches") || selectedItem.StartsWith("Error")) return;

            string studentId = selectedItem.Split(':')[0].Trim();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM TableStudents WHERE studentId = @StudentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txt_StudentID.Text = reader["studentId"].ToString();
                        txt_FirstName.Text = reader["firstName"].ToString();
                        txt_LastName.Text = reader["lastName"].ToString();
                        dateTimePicker_BirthDate.Value = reader["birthDate"] != DBNull.Value
                            ? Convert.ToDateTime(reader["birthDate"])
                            : DateTime.Today;
                        SetGender(reader["gender"].ToString());
                        txt_Phone.Text = reader["phone"].ToString();
                        richTextBox_Address.Text = reader["address"].ToString();

                        if (reader["studentPicture"] != DBNull.Value)
                        {
                            currentImageData = (byte[])reader["studentPicture"];
                            using (MemoryStream ms = new MemoryStream(currentImageData))
                            {
                                pictureBox_StudentImage.Image = Image.FromStream(ms);
                                pictureBox_StudentImage.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                        }
                        else
                        {
                            currentImageData = null;
                            pictureBox_StudentImage.Image = null;
                        }

                        isImageChanged = false;
                        btn_Edit.Enabled = true;
                        btn_Remove.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_uploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Image Files|*.jpg;*.png;*.bmp" })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBox_StudentImage.Image = Image.FromFile(openFileDialog.FileName);
                        pictureBox_StudentImage.SizeMode = PictureBoxSizeMode.StretchImage;
                        isImageChanged = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_Download_Click(object sender, EventArgs e)
        {
            if (pictureBox_StudentImage.Image == null)
            {
                MessageBox.Show("No image to download!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|Bitmap Image|*.bmp";
                saveFileDialog.Title = "Save Student Image";
                saveFileDialog.FileName = $"{txt_StudentID.Text}_image.jpg";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Chuyển ảnh thành Bitmap để đảm bảo định dạng
                        using (Bitmap bitmap = new Bitmap(pictureBox_StudentImage.Image))
                        {
                            // Xác định định dạng dựa trên phần mở rộng của file
                            string extension = Path.GetExtension(saveFileDialog.FileName).ToLower();
                            System.Drawing.Imaging.ImageFormat format;

                            switch (extension)
                            {
                                case ".png":
                                    format = System.Drawing.Imaging.ImageFormat.Png;
                                    break;
                                case ".bmp":
                                    format = System.Drawing.Imaging.ImageFormat.Bmp;
                                    break;
                                case ".jpg":
                                default:
                                    format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                    break;
                            }

                            // Lưu ảnh với định dạng đã chọn
                            bitmap.Save(saveFileDialog.FileName, format);
                        }

                        MessageBox.Show("Image downloaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error downloading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                string studentId = txt_StudentID.Text.Trim();
                string firstName = txt_FirstName.Text.Trim();
                string lastName = txt_LastName.Text.Trim();
                DateTime birthDate = dateTimePicker_BirthDate.Value;
                string gender = GetSelectedGender();
                string phone = txt_Phone.Text.Trim();
                string address = richTextBox_Address.Text.Trim();

                if (!ValidateInput(studentId, firstName, lastName, phone))
                    return;

                byte[] imageData = null;
                if (pictureBox_StudentImage.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pictureBox_StudentImage.Image.Save(ms, pictureBox_StudentImage.Image.RawFormat);
                        imageData = ms.ToArray();
                    }
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO TableStudents 
                                   (studentId, firstName, lastName, birthDate, gender, phone, address, studentPicture) 
                                   VALUES 
                                   (@StudentId, @FirstName, @LastName, @BirthDate, @Gender, @Phone, @Address, @Picture)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Picture", (object)imageData ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadStudentData(); // Cập nhật DataGridView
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
                string studentId = txt_StudentID.Text.Trim();
                string firstName = txt_FirstName.Text.Trim();
                string lastName = txt_LastName.Text.Trim();
                DateTime birthDate = dateTimePicker_BirthDate.Value;
                string gender = GetSelectedGender();
                string phone = txt_Phone.Text.Trim();
                string address = richTextBox_Address.Text.Trim();

                if (!ValidateInput(studentId, firstName, lastName, phone))
                    return;

                byte[] imageData = null;
                if (pictureBox_StudentImage.Image != null)
                {
                    if (isImageChanged)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            pictureBox_StudentImage.Image.Save(ms, pictureBox_StudentImage.Image.RawFormat);
                            imageData = ms.ToArray();
                        }
                    }
                    else
                    {
                        imageData = currentImageData;
                    }
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE TableStudents 
                                   SET firstName = @FirstName, 
                                       lastName = @LastName, 
                                       birthDate = @BirthDate, 
                                       gender = @Gender, 
                                       phone = @Phone, 
                                       address = @Address, 
                                       studentPicture = @Picture 
                                   WHERE studentId = @StudentId";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Picture", (object)imageData ?? DBNull.Value);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStudentData(); // Cập nhật DataGridView
                    }
                    else
                    {
                        MessageBox.Show("Student not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                string studentId = txt_StudentID.Text.Trim();
                if (string.IsNullOrEmpty(studentId))
                {
                    MessageBox.Show("Please enter a Student ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM TableStudents WHERE studentId = @StudentId";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@StudentId", studentId);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadStudentData(); // Cập nhật DataGridView
                        }
                        else
                        {
                            MessageBox.Show("Student not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            LoadStudentData(searchQuery);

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

            LoadStudentData();

            progressBarLoading.Visible = false;
            btn_Refresh.Enabled = true;
        }

        private void lblTotalStudents_Click(object sender, EventArgs e)
        {

        }


        private bool ValidateInput(string studentId, string firstName, string lastName, string phone)
        {
            if (string.IsNullOrEmpty(studentId))
            {
                txt_StudentID.BackColor = Color.LightPink;
                toolTip1.Show("Student ID is required!", txt_StudentID, 2000);
                return false;
            }
            if (string.IsNullOrEmpty(firstName))
            {
                txt_FirstName.BackColor = Color.LightPink;
                toolTip1.Show("First Name is required!", txt_FirstName, 2000);
                return false;
            }
            if (string.IsNullOrEmpty(lastName))
            {
                txt_LastName.BackColor = Color.LightPink;
                toolTip1.Show("Last Name is required!", txt_LastName, 2000);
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

        private string GetSelectedGender()
        {
            if (radioBtn_Male.Checked) return "Male";
            if (radioBtn_Female.Checked) return "Female";
            if (radioBtn_Other.Checked) return "Other";
            return null;
        }

        private void SetGender(string gender)
        {
            if (string.IsNullOrEmpty(gender)) return;

            switch (gender.Trim().ToLower())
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
                default:
                    MessageBox.Show($"Invalid gender value: {gender}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        private int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        private void ClearForm()
        {
            txt_StudentID.Clear();
            txt_FirstName.Clear();
            txt_LastName.Clear();
            txt_Phone.Clear();
            richTextBox_Address.Clear();
            dateTimePicker_BirthDate.Value = DateTime.Today;
            radioBtn_Male.Checked = false;
            radioBtn_Female.Checked = false;
            radioBtn_Other.Checked = false;
            pictureBox_StudentImage.Image = null;
            currentImageData = null;
            isImageChanged = false;
            listBoxStudentMatches.Items.Clear();
            listBoxStudentMatches.Visible = false;
            btn_Add.Enabled = true;
            btn_Edit.Enabled = false;
            btn_Remove.Enabled = false;

            // Reset màu nền của các TextBox
            txt_StudentID.BackColor = Color.White;
            txt_FirstName.BackColor = Color.White;
            txt_LastName.BackColor = Color.White;
            txt_Phone.BackColor = Color.White;
        }

        private void txt_StudentID_TextChanged(object sender, EventArgs e)
        {
            bool isValidFormat = Regex.IsMatch(txt_StudentID.Text, @"^\d{8}$");
            bool isEmpty = string.IsNullOrEmpty(txt_StudentID.Text);

            if (!isValidFormat && !isEmpty)
            {
                txt_StudentID.BackColor = Color.LightPink;
                toolTip1.Show("Student ID must be 8 digits!", txt_StudentID, 2000);
            }
            else
            {
                txt_StudentID.BackColor = Color.White;
                toolTip1.Hide(txt_StudentID);
            }

            if (!isEmpty)
            {
                CheckStudentIdInDatabase(txt_StudentID.Text);
            }
            else
            {
                listBoxStudentMatches.Items.Clear();
                listBoxStudentMatches.Visible = false;
                btn_Add.Enabled = true;
            }

            if (isValidFormat && listBoxStudentMatches.Items.Count == 0)
            {
                listBoxStudentMatches.Visible = false;
                btn_Add.Enabled = true;
            }
        }

        private void txt_FirstName_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_FirstName.Text, @"^[a-zA-Z\s]+$") && !string.IsNullOrEmpty(txt_FirstName.Text))
            {
                txt_FirstName.BackColor = Color.LightPink;
                toolTip1.Show("First Name cannot contain numbers or special characters!", txt_FirstName, 2000);
            }
            else
            {
                txt_FirstName.BackColor = Color.White;
                toolTip1.Hide(txt_FirstName);
            }
        }

        private void txt_LastName_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_LastName.Text, @"^[a-zA-Z\s]+$") && !string.IsNullOrEmpty(txt_LastName.Text))
            {
                txt_LastName.BackColor = Color.LightPink;
                toolTip1.Show("Last Name cannot contain numbers or special characters!", txt_LastName, 2000);
            }
            else
            {
                txt_LastName.BackColor = Color.White;
                toolTip1.Hide(txt_LastName);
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



        private void listBoxStudentMatches_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listBoxStudentMatches.SelectedItem == null) return;

            string selectedItem = listBoxStudentMatches.SelectedItem.ToString();
            if (selectedItem.StartsWith("No matches") || selectedItem.StartsWith("Error")) return;

            // Lấy studentId từ mục được chọn
            string studentId = selectedItem.Split(':')[0].Trim();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT studentId, firstName, lastName, birthDate, gender, phone, address, studentPicture FROM TableStudents WHERE studentId = @StudentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Điền thông tin vào các trường
                        txt_StudentID.Text = reader["studentId"].ToString();
                        txt_FirstName.Text = reader["firstName"].ToString();
                        txt_LastName.Text = reader["lastName"].ToString();
                        dateTimePicker_BirthDate.Value = reader["birthDate"] != DBNull.Value
                            ? Convert.ToDateTime(reader["birthDate"])
                            : DateTime.Today;
                        SetGender(reader["gender"].ToString());
                        txt_Phone.Text = reader["phone"].ToString();
                        richTextBox_Address.Text = reader["address"].ToString();

                        // Xử lý ảnh
                        if (reader["studentPicture"] != DBNull.Value)
                        {
                            currentImageData = (byte[])reader["studentPicture"];
                            using (MemoryStream ms = new MemoryStream(currentImageData))
                            {
                                pictureBox_StudentImage.Image = Image.FromStream(ms);
                                pictureBox_StudentImage.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                        }
                        else
                        {
                            currentImageData = null;
                            pictureBox_StudentImage.Image = null;
                        }

                        // Đặt trạng thái cho các nút
                        isImageChanged = false;
                        btn_Edit.Enabled = true;
                        btn_Remove.Enabled = true;
                        btn_Add.Enabled = false; // Vô hiệu hóa nút Add vì sinh viên đã tồn tại
                    }
                    else
                    {
                        MessageBox.Show("Student not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView_Students_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView_Students.SelectedRows.Count == 0) return;

            DataGridViewRow selectedRow = dataGridView_Students.SelectedRows[0];
            if (selectedRow.IsNewRow) return;

            try
            {
                txt_StudentID.Text = selectedRow.Cells[0].Value?.ToString() ?? "";
                txt_FirstName.Text = selectedRow.Cells[1].Value?.ToString() ?? "";
                txt_LastName.Text = selectedRow.Cells[2].Value?.ToString() ?? "";
                dateTimePicker_BirthDate.Value = selectedRow.Cells[3].Value != null
                    ? Convert.ToDateTime(selectedRow.Cells[3].Value)
                    : DateTime.Today;
                SetGender(selectedRow.Cells[4].Value?.ToString() ?? "");
                txt_Phone.Text = selectedRow.Cells[5].Value?.ToString() ?? "";
                richTextBox_Address.Text = selectedRow.Cells[6].Value?.ToString() ?? "";

                if (selectedRow.Cells[7].Value != null && selectedRow.Cells[7].Value != DBNull.Value)
                {
                    currentImageData = (byte[])selectedRow.Cells[7].Value;
                    using (MemoryStream ms = new MemoryStream(currentImageData))
                    {
                        pictureBox_StudentImage.Image = Image.FromStream(ms);
                        pictureBox_StudentImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
                else
                {
                    currentImageData = null;
                    pictureBox_StudentImage.Image = null;
                }

                isImageChanged = false;
                btn_Edit.Enabled = true;
                btn_Remove.Enabled = true;
                btn_Add.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView_Students_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.ColumnIndex == courseLinkColumn.Index) // Sử dụng courseLinkColumn.Index
            {
                string studentId = dataGridView_Students.Rows[e.RowIndex].Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(studentId))
                {
                    DetailSelectedCourse detailForm = new DetailSelectedCourse(studentId);
                    detailForm.ShowDialog();
                }
            }
        }

        private void btnHelpStudentID_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Student ID must be included 8 digits characters", "Guide", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
