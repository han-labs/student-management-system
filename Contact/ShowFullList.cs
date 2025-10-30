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
    public partial class ShowFullList: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        public ShowFullList()
        {
            InitializeComponent();
            LoadGroups();
            LoadContacts();
            listBoxGroups.SelectedIndexChanged += listBoxGroups_SelectedIndexChanged;
            dgvContacts.CellDoubleClick += dgvContacts_CellDoubleClick;
        }

        private void LoadGroups()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT DISTINCT groupID FROM TableContact WHERE groupID IS NOT NULL";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    listBoxGroups.Items.Clear();
                    while (reader.Read())
                    {
                        string groupId = reader["groupID"].ToString().Trim();
                        if (!string.IsNullOrEmpty(groupId))
                        {
                            listBoxGroups.Items.Add(groupId);
                        }
                    }

                    if (listBoxGroups.Items.Count == 0)
                    {
                        listBoxGroups.Items.Add("No groups available.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading groups: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadContacts(string groupId = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, firstName, lastName, groupID, phone, email, address, pic, userID FROM TableContact";
                    if (!string.IsNullOrEmpty(groupId))
                    {
                        query += " WHERE groupID = @GroupId";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(groupId))
                    {
                        cmd.Parameters.AddWithValue("@GroupId", groupId);
                    }

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Thêm cột để hiển thị ảnh
                    if (!dt.Columns.Contains("ImageDisplay"))
                    {
                        dt.Columns.Add("ImageDisplay", typeof(Image));
                    }

                    // Chuyển đổi dữ liệu ảnh từ byte[] sang Image
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["pic"] != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])row["pic"];
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                row["ImageDisplay"] = Image.FromStream(ms);
                            }
                        }
                    }

                    dgvContacts.DataSource = dt;

                    // Cấu hình DataGridView
                    if (!dgvContacts.Columns.Contains("ImageDisplay"))
                    {
                        DataGridViewImageColumn imageColumn = new DataGridViewImageColumn
                        {
                            Name = "ImageDisplay",
                            HeaderText = "Picture",
                            DataPropertyName = "ImageDisplay",
                            Width = 100,
                            ImageLayout = DataGridViewImageCellLayout.Zoom
                        };
                        dgvContacts.Columns.Add(imageColumn);
                    }

                    // Ẩn cột pic gốc (vì đã có cột ImageDisplay)
                    if (dgvContacts.Columns.Contains("pic"))
                    {
                        dgvContacts.Columns["pic"].Visible = false;
                    }

                    // Đặt tiêu đề cho các cột
                    if (dgvContacts.Columns.Contains("Id")) dgvContacts.Columns["Id"].HeaderText = "ID";
                    if (dgvContacts.Columns.Contains("firstName")) dgvContacts.Columns["firstName"].HeaderText = "First Name";
                    if (dgvContacts.Columns.Contains("lastName")) dgvContacts.Columns["lastName"].HeaderText = "Last Name";
                    if (dgvContacts.Columns.Contains("groupID")) dgvContacts.Columns["groupID"].HeaderText = "Group ID";
                    if (dgvContacts.Columns.Contains("phone")) dgvContacts.Columns["phone"].HeaderText = "Phone";
                    if (dgvContacts.Columns.Contains("email")) dgvContacts.Columns["email"].HeaderText = "Email";
                    if (dgvContacts.Columns.Contains("address")) dgvContacts.Columns["address"].HeaderText = "Address";
                    if (dgvContacts.Columns.Contains("userID")) dgvContacts.Columns["userID"].HeaderText = "User ID";

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No contacts found!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contacts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBoxGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedGroup = listBoxGroups.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGroup) || selectedGroup == "No groups available.")
            {
                LoadContacts(); // Load tất cả nếu không có group được chọn hoặc không có group
            }
            else
            {
                LoadContacts(selectedGroup); // Load theo groupID được chọn
            }
        }


        private void dgvContacts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvContacts.Rows[e.RowIndex];
                int contactId = Convert.ToInt32(row.Cells["Id"].Value);
                string contactName = $"{row.Cells["firstName"].Value} {row.Cells["lastName"].Value}".Trim();

                AssignmentList form = new AssignmentList(contactId, contactName);
                form.ShowDialog();
            }
        }

    }
}
