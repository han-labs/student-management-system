using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Net.Mail;
using System.Net;

namespace Day02
{
    public partial class FormSignUp: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        private string verificationCode;
        private int time = 60;
        private System.Windows.Forms.Timer timerSendCode = new System.Windows.Forms.Timer();

        public FormSignUp()
        {
            InitializeComponent();
            timerSendCode.Interval = 1000; // 1 second
            timerSendCode.Tick += new EventHandler(timerSendCode_Tick);
            timerSendCode.Enabled = false;

        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            txt_Username.Clear();
            txt_Password.Clear();
            txt_RePassword.Clear();
            txt_Email.Clear();
            txt_Code.Clear();
            labelNotice.Text = ""; 
            time = 60; 
            timerSendCode.Enabled = false;
            btn_SendCode.Enabled = true;
            this.Close();
        }

        private void button_SignUp_Click(object sender, EventArgs e)
        {
            string username = txt_Username.Text.Trim();
            string password = txt_Password.Text;
            string rePassword = txt_RePassword.Text;
            string email = txt_Email.Text.Trim();
            string role = "";

            if (radioBtn_Student.Checked) role = "Student";
            else if (radioBtn_HumanResource.Checked) role = "Human Resource";
            else
            {
                MessageBox.Show("Please select a role!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(rePassword) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter all required information!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidUsername(username))
            {
                MessageBox.Show("Username must be 3-20 characters long and contain only letters and numbers!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != rePassword)
            {
                MessageBox.Show("Passwords do not match!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!CheckCode()) return;

            if (UsernameExists(username))
            {
                MessageBox.Show("Username already exists, please choose a different one!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = HashPassword(password);

            if (RegisterUser(username, hashedPassword, role, email))
            {
                MessageBox.Show("Registration successful! Your account is pending admin approval.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Registration failed. Please try again later!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidUsername(string username)
        {
            string pattern = @"^[a-zA-Z0-9]{3,20}$";
            return Regex.IsMatch(username, pattern);
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
        private bool UsernameExists(string username)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM TableUsers WHERE Username = @Username";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        private bool RegisterUser(string username, string hashedPassword, string role, string email)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO TableUsers (Username, Password, Role, Email, Status) VALUES (@Username, @Password, @Role, @Email, 'Pending')"; // Thêm 'Pending' vào đây
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", hashedPassword);
                        command.Parameters.AddWithValue("@Role", role);
                        command.Parameters.AddWithValue("@Email", email);
                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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

        private void btn_SendCode_Click(object sender, EventArgs e)
        {
            string email = txt_Email.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your email address", "Add Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address!", "Notification",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if email already exists in database (optional)
            if (EmailExists(email))
            {
                MessageBox.Show("Email already used, please enter another email", "Add Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generate a random verification code
            Random rand = new Random();
            verificationCode = (rand.Next(999999)).ToString();

            string from, pass, messageBody;
            from = "giahanthcstmt@gmail.com";
            pass = "jqwegjdsksjiaeaa"; // Use app-specific password for Gmail 16 characters

            MailMessage message = new MailMessage();
            message.To.Add(email);
            message.From = new MailAddress(from);
            messageBody = " Your Code: " + verificationCode;
            message.Body = messageBody;
            message.Subject = "Account creation code";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(from, pass);

            try
            {
                smtp.Send(message);
                MessageBox.Show("Code send successfully", "Code",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                time = 60;
                labelNotice.Text = "Resend code in " + time + " seconds";
                btn_SendCode.Enabled = false;
                timerSendCode.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to send email: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timerSendCode_Tick(object sender, EventArgs e)
        {
            if (time > 0)
            {
                time--;
                labelNotice.Text = "Resend code in " + time + " seconds";
            }
            else
            {
                labelNotice.Text = "";
                time = 60;
                btn_SendCode.Enabled = true;
                timerSendCode.Enabled = false;
            }
        }

        private bool CheckCode()
        {
            if (txt_Code.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your code", "Verification",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (verificationCode == txt_Code.Text.ToString())
            {
                return true;
            }
            else
            {
                MessageBox.Show("Wrong code", "Verification",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private bool EmailExists(string email)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM TableUsers WHERE Email = @Email";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



    }
}
