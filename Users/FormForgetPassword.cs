using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day02
{
    public partial class FormForgetPassword: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        private string verificationCode;
        private string userEmail;
        private int time = 60;
        private System.Windows.Forms.Timer timerSendCode = new System.Windows.Forms.Timer();

        public FormForgetPassword()
        {
            InitializeComponent();
            timerSendCode.Interval = 1000; 
            timerSendCode.Tick += new EventHandler(timerSendCode_Tick);
            timerSendCode.Enabled = false;
        }

        private void btn_SendCode_Click(object sender, EventArgs e)
        {
            userEmail = txt_Email.Text.Trim();
            if (string.IsNullOrEmpty(userEmail))
            {
                MessageBox.Show("Please enter your email address", "Forget Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(userEmail))
            {
                MessageBox.Show("Please enter a valid email address!", "Forget Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if email exists in database 
            if (!EmailExists(userEmail))
            {
                MessageBox.Show("Email not found in our system", "Forget Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generate a random verification code
            Random rand = new Random();
            verificationCode = (rand.Next(999999)).ToString();

            string from, pass, messageBody;
            from = "giahanthcstmt@gmail.com";
            pass = "jqwegjdsksjiaeaa"; // Using same sender email from signup form

            MailMessage message = new MailMessage();
            message.To.Add(userEmail);
            message.From = new MailAddress(from);
            messageBody = "Your password reset code: " + verificationCode;
            message.Body = messageBody;
            message.Subject = "Password Reset Code";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(from, pass);

            try
            {
                smtp.Send(message);
                MessageBox.Show("Code sent successfully", "Password Reset",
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

        private void btn_Verify_Click(object sender, EventArgs e)
        {
            if (txt_Code.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your code", "Forget Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (verificationCode == txt_Code.Text.ToString())
            {
                // Hide current form and show the reset password form
                this.Hide();
                FormResetPassword resetPasswordForm = new FormResetPassword(userEmail);
                resetPasswordForm.FormClosed += (s, args) => this.Close();
                resetPasswordForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Wrong code", "Verification",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void linkLabel_Back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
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



        private void linkLabel_Back_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }
    }
}
