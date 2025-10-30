using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;

namespace Day02
{
    public static class UserSession
    {
        private static readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";

        public static bool VerifyCredentials(string username, string hashedPassword, string role, out int userId, out string firstName, out string lastName, out Image profilePicture)
        {
            userId = 0;
            firstName = null;
            lastName = null;
            profilePicture = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query;
                    if (role == "Student")
                    {
                        query = "SELECT Id, Status FROM TableUsers WHERE Username = @Username AND Password = @Password AND Role = @Role";
                    }
                    else // Human Resource
                    {
                        query = "SELECT Id, firstName, lastName, pic FROM TableUsers_HR WHERE username = @Username AND password = @Password";
                    }

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", hashedPassword);
                        if (role == "Student")
                        {
                            command.Parameters.AddWithValue("@Role", role);
                        }

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (role == "Student")
                                {
                                    string status = reader["Status"].ToString();
                                    if (status != "Approved")
                                    {
                                        return false;
                                    }
                                    userId = (int)reader["Id"];
                                    firstName = username; // Student không có firstName, lastName trong bảng
                                    lastName = "";
                                    profilePicture = null;
                                }
                                else // Human Resource
                                {
                                    userId = (int)reader["Id"];
                                    firstName = reader["firstName"].ToString();
                                    lastName = reader["lastName"].ToString();
                                    if (reader["pic"] != DBNull.Value)
                                    {
                                        byte[] imageData = (byte[])reader["pic"];
                                        using (MemoryStream ms = new MemoryStream(imageData))
                                        {
                                            profilePicture = Image.FromStream(ms);
                                        }
                                    }
                                }
                                return true;
                            }
                        }
                    }
                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        public static int GetCurrentUserId()
        {
            return GlobalUser.UserID;
        }
    }
}