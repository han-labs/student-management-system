using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Day02
{
    public partial class Form1: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
            toolTip1.SetToolTip(txt_Username, "Enter your username (letters and numbers only)");
            toolTip1.SetToolTip(txt_Password, "Enter your password");
            GlobalUser.Clear();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            txt_Username.Clear();
            txt_Password.Clear();
            Application.Exit();
        }

        private async void btn_Login_Click(object sender, EventArgs e)
        {
            string username = txt_Username.Text.Trim();
            string password = txt_Password.Text;
            string role = "";
            if (radioBtn_Student.Checked) role = "Student";
            else if (radioBtn_HumanResource.Checked) role = "Human Resource";
            else
            {
                MessageBox.Show("Please select a role!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter all login information!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidUsername(username))
            {
                MessageBox.Show("Username must be 3-20 characters long and contain only letters and numbers!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hiển thị ProgressBar và vô hiệu hóa nút Login
            btn_Login.Enabled = false;

            using (var progressForm = new ProgressForm())
            {
                progressForm.Show();
                progressForm.Refresh();

                await Task.Run(() =>
                {
                    for (int i = 0; i <= 100; i += 10)
                    {
                        progressForm.Invoke((MethodInvoker)delegate
                        {
                            progressForm.ProgressBar.Value = i;
                        });
                        Thread.Sleep(100);
                    }
                });

                progressForm.Close();
            }

            string hashedPassword = HashPassword(password);
            int userId;
            string firstName, lastName;
            Image profilePicture;

            if (UserSession.VerifyCredentials(username, hashedPassword, role, out userId, out firstName, out lastName, out profilePicture))
            {
                // Lưu thông tin người dùng vào GlobalUser
                GlobalUser.UserID = userId;
                GlobalUser.Username = username;
                GlobalUser.FirstName = firstName;
                GlobalUser.LastName = lastName;
                GlobalUser.ProfilePicture = profilePicture;

                MessageBox.Show($"Successfully logged in as {role}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                if (role == "Student")
                {
                    MainForm mainForm = new MainForm();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.ShowDialog();
                }
                else // Human Resource
                {
                    ContactMainForm contactMainForm = new ContactMainForm();
                    contactMainForm.FormClosed += (s, args) => this.Close();
                    contactMainForm.ShowDialog();
                }
            }
            else
            {
                if (role == "Student")
                {
                    // Kiểm tra trạng thái tài khoản Student
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "SELECT Status FROM TableUsers WHERE Username = @Username AND Password = @Password AND Role = @Role";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@Password", hashedPassword);
                            command.Parameters.AddWithValue("@Role", role);
                            object result = command.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                string status = result.ToString();
                                if (status == "Pending")
                                {
                                    MessageBox.Show("Your account is pending admin approval.", "Pending", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (status == "Rejected")
                                {
                                    MessageBox.Show("Your account has been rejected by admin.", "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Username, password, or role is incorrect!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Username or password is incorrect for Human Resource!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            btn_Login.Enabled = true;

        }
        private bool IsValidUsername(string username)
        {
            string pattern = @"^[a-zA-Z0-9]{3,20}$";
            return Regex.IsMatch(username, pattern);
        }
        private bool ValidateLogin(string username, string hashedPassword, string role)
        {
            bool isValid = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query;
                    if (role == "Student")
                    {
                        query = "SELECT Status FROM TableUsers WHERE Username = @Username AND Password = @Password AND Role = @Role";
                    }
                    else // Human Resource
                    {
                        query = "SELECT 1 FROM TableUsers_HR WHERE username = @Username AND password = @Password";
                    }

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", hashedPassword);
                        if (role == "Student")
                        {
                            command.Parameters.AddWithValue("@Role", role);
                        }

                        object result = command.ExecuteScalar();
                        if (role == "Student")
                        {
                            if (result != null && result != DBNull.Value)
                            {
                                string status = result.ToString();
                                if (status == "Approved")
                                {
                                    isValid = true;
                                }
                                else if (status == "Pending")
                                {
                                    MessageBox.Show("Your account is pending admin approval.", "Pending", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (status == "Rejected")
                                {
                                    MessageBox.Show("Your account has been rejected by admin.", "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Username, password, or role is incorrect!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else // Human Resource
                        {
                            isValid = result != null;
                            if (!isValid)
                            {
                                MessageBox.Show("Username or password is incorrect for Human Resource!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isValid;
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

        private void linkLabel_newUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (radioBtn_Student.Checked)
            {
                FormSignUp signUpForm = new FormSignUp();
                this.Hide();
                signUpForm.ShowDialog();
                this.Show();
            }
            else if (radioBtn_HumanResource.Checked)
            {
                RegisterHRForm registerHRForm = new RegisterHRForm();
                this.Hide();
                registerHRForm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Please select a role before registering!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void linkLabel_forgetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            using (FormForgetPassword forgetPassForm = new FormForgetPassword())
            {
                forgetPassForm.ShowDialog();
            }
            this.Show();
        }
    }
}
