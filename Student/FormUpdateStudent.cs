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
    public partial class FormUpdateStudent: Form
    {
        private string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security = True;Connect Timeout=30;Encrypt=False";
        private byte[] originalImageData; // Lưu trữ dữ liệu ảnh gốc từ database
        private bool isImageChanged = false;
        public FormUpdateStudent()
        {
            InitializeComponent();
        }

        private void btn_Edit_Click(object sender, EventArgs e)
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

                byte[] imageData = null;
                if (pictureBox_uploadImage.Image != null)
                {
                    if (isImageChanged)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            pictureBox_uploadImage.Image.Save(ms, pictureBox_uploadImage.Image.RawFormat);
                            imageData = ms.ToArray();
                        }
                    }
                    else
                    {
                        imageData = originalImageData;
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
                string studentId = txt_studentID.Text.Trim();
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

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
            Form frm = new MainForm();
            frm.Show();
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
                        isImageChanged = true; // Đánh dấu rằng ảnh đã được thay đổi
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_Find_Click(object sender, EventArgs e)
        {
            try
            {
                string studentId = txt_studentID.Text.Trim();
                if (string.IsNullOrEmpty(studentId))
                {
                    MessageBox.Show("Please enter a Student ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM TableStudents WHERE studentId = @StudentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txt_firstName.Text = reader["firstName"].ToString();
                        txt_lastName.Text = reader["lastName"].ToString();
                        dateTimePicker_BirthDate.Value = reader["birthDate"] != DBNull.Value
                            ? Convert.ToDateTime(reader["birthDate"])
                            : DateTime.Today;
                        SetGender(reader["gender"].ToString());
                        txt_Phone.Text = reader["phone"].ToString();
                        richTextBox_Address.Text = reader["address"].ToString();

                        if (reader["studentPicture"] != DBNull.Value)
                        {
                            originalImageData = (byte[])reader["studentPicture"];
                            using (MemoryStream ms = new MemoryStream(originalImageData))
                            {
                                pictureBox_uploadImage.Image = Image.FromStream(ms);
                                pictureBox_uploadImage.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                        }
                        else
                        {
                            originalImageData = null;
                            pictureBox_uploadImage.Image = null;
                        }

                        isImageChanged = false;
                        btn_Edit.Enabled = true;
                        btn_Remove.Enabled = true;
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

        private bool ValidateInput(string studentId, string firstName, string lastName, string phone)
        {
            if (string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Student ID, First Name, and Last Name are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            DateTime birthDate = dateTimePicker_BirthDate.Value;
            int age = CalculateAge(birthDate);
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
                    MessageBox.Show($"Invalid gender value from database: {gender}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            originalImageData = null; 
            isImageChanged = false; 
            btn_Edit.Enabled = false;
            btn_Remove.Enabled = false;
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            string studentId = txt_studentID.Text.Trim();
            if (string.IsNullOrEmpty(studentId))
            {
                MessageBox.Show("Please enter a Student ID first!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AddCourseForm addCourseForm = new AddCourseForm(studentId);
            addCourseForm.ShowDialog();
        }
    }
}
