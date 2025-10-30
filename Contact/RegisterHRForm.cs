using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Day02
{
    public partial class RegisterHRForm : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        public RegisterHRForm()
        {
            InitializeComponent();
        }

        private void btn_Register_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các TextBox
                string idText = txt_ID.Text.Trim(); 
                string firstName = txt_firstName.Text.Trim();
                string lastName = txt_lastName.Text.Trim();
                string username = txt_Username.Text.Trim();
                string password = txt_Password.Text.Trim();
                string rePassword = txt_RePassword.Text.Trim();

                // Kiểm tra thông tin nhập vào
                if (string.IsNullOrEmpty(idText) || string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                    string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(rePassword))
                {
                    MessageBox.Show("Please fill in all required fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra ID có phải là số và không trùng
                if (!int.TryParse(idText, out int id))
                {
                    MessageBox.Show("ID must be a valid number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra username và password
                if (!IsValidUsername(username))
                {
                    MessageBox.Show("Username must be 3-10 characters long and contain only letters and numbers!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (password != rePassword)
                {
                    MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (password.Length < 3 || password.Length > 10)
                {
                    MessageBox.Show("Password must be 3-10 characters long!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra ID hoặc Username đã tồn tại chưa
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra ID
                    string checkIdQuery = "SELECT COUNT(*) FROM TableUsers_HR WHERE Id = @Id";
                    SqlCommand checkIdCmd = new SqlCommand(checkIdQuery, conn);
                    checkIdCmd.Parameters.AddWithValue("@Id", id);
                    int idCount = (int)checkIdCmd.ExecuteScalar();
                    if (idCount > 0)
                    {
                        MessageBox.Show("This ID is already in use!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Kiểm tra Username
                    string checkUsernameQuery = "SELECT COUNT(*) FROM TableUsers_HR WHERE username = @Username";
                    SqlCommand checkUsernameCmd = new SqlCommand(checkUsernameQuery, conn);
                    checkUsernameCmd.Parameters.AddWithValue("@Username", username);
                    int usernameCount = (int)checkUsernameCmd.ExecuteScalar();
                    if (usernameCount > 0)
                    {
                        MessageBox.Show("This username is already in use!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Mã hóa mật khẩu (tương tự Form1)
                    string hashedPassword = HashPassword(password);

                    // Lấy ảnh (nếu có)
                    byte[] imageData = null;
                    if (pictureBox_uploadImage.Image != null) // Giả sử PictureBox có tên pictureBox_Photo
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            pictureBox_uploadImage.Image.Save(ms, pictureBox_uploadImage.Image.RawFormat);
                            imageData = ms.ToArray();
                        }
                    }

                    // Lưu vào bảng TableUsers_HR
                    string insertHRQuery = @"INSERT INTO TableUsers_HR (Id, firstName, lastName, username, password, pic)
                                          VALUES (@Id, @FirstName, @LastName, @Username, @Password, @Pic);
                                          SELECT SCOPE_IDENTITY()";
                    SqlCommand insertHRCmd = new SqlCommand(insertHRQuery, conn);
                    insertHRCmd.Parameters.AddWithValue("@Id", id);
                    insertHRCmd.Parameters.AddWithValue("@FirstName", firstName);
                    insertHRCmd.Parameters.AddWithValue("@LastName", lastName);
                    insertHRCmd.Parameters.AddWithValue("@Username", username);
                    insertHRCmd.Parameters.AddWithValue("@Password", hashedPassword);
                    insertHRCmd.Parameters.AddWithValue("@Pic", (object)imageData ?? DBNull.Value);

                    int newHRId = Convert.ToInt32(insertHRCmd.ExecuteScalar());

                    // Lưu thông tin cơ bản vào TableContact
                    string insertContactQuery = @"INSERT INTO TableContact (Id, firstName, lastName, pic, userID)
                                               VALUES (@Id, @FirstName, @LastName, @Pic, @UserID)";
                    SqlCommand insertContactCmd = new SqlCommand(insertContactQuery, conn);
                    insertContactCmd.Parameters.AddWithValue("@Id", id);
                    insertContactCmd.Parameters.AddWithValue("@FirstName", firstName);
                    insertContactCmd.Parameters.AddWithValue("@LastName", lastName);
                    insertContactCmd.Parameters.AddWithValue("@Pic", (object)imageData ?? DBNull.Value);
                    insertContactCmd.Parameters.AddWithValue("@UserID", newHRId);
                    insertContactCmd.ExecuteNonQuery();

                    MessageBox.Show("Account created successfully! Please log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating account: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool IsValidUsername(string username)
        {
            string pattern = @"^[a-zA-Z0-9]{3,10}$";
            return Regex.IsMatch(username, pattern);
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashedBytes = sha256.ComputeHash(passwordBytes);
                byte[] truncatedBytes = new byte[Math.Min(hashedBytes.Length, 24)];
                Array.Copy(hashedBytes, truncatedBytes, truncatedBytes.Length);
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < truncatedBytes.Length; i++)
                {
                    builder.Append(truncatedBytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btn_uploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox_uploadImage.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
        }
    }
}
