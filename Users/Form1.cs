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
                progressForm.Refresh(); // Ensure the form is fully displayed

                // Simulate the login process and update the progress bar
                await Task.Run(() =>
                {
                    for (int i = 0; i <= 100; i += 10)
                    {
                        progressForm.Invoke((MethodInvoker)delegate
                        {
                            progressForm.ProgressBar.Value = i;
                        });
                        Thread.Sleep(100); // Simulate processing time (100ms per step)
                    }
                });

                // Close the progress form after the progress is complete
                progressForm.Close();
            }

            string hashedPassword = HashPassword(password);
            if (ValidateLogin(username, hashedPassword, role))
            {
                MessageBox.Show($"Successfully logged in as {role}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                MainForm mainForm = new MainForm();
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Username, password, or role is incorrect!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Ẩn ProgressBar và kích hoạt lại nút Login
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
            FormSignUp signUpForm = new FormSignUp();
            this.Hide();
            signUpForm.ShowDialog();
            this.Show();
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
