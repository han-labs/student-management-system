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
    public partial class ContactMainForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        private int selectedContactId = -1;
        public ContactMainForm()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadContacts();
        }

        private void LoadUserInfo()
        {
            lblFullName.Text = $"{GlobalUser.FirstName} {GlobalUser.LastName}";
            lblUsername.Text = $"Username: {GlobalUser.Username}";
            if (GlobalUser.ProfilePicture != null)
            {
                picProfile.Image = GlobalUser.ProfilePicture;
            }
            else
            {
                picProfile.Image = null; 
            }
        }

        private void LoadContacts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, firstName, lastName, groupID, phone, email, address, pic FROM TableContact WHERE userID = @UserID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", GlobalUser.UserID);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Thêm cột ảnh vào DataTable nếu không có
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

                    dgvContact.DataSource = dt;

                    // Đảm bảo DataGridView có cột ảnh
                    if (!dgvContact.Columns.Contains("ImageDisplay"))
                    {
                        DataGridViewImageColumn imageColumn = new DataGridViewImageColumn
                        {
                            Name = "ImageDisplay",
                            HeaderText = "Picture",
                            DataPropertyName = "ImageDisplay",
                            Width = 100,
                            ImageLayout = DataGridViewImageCellLayout.Zoom
                        };
                        dgvContact.Columns.Add(imageColumn);
                    }

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No contacts found for this user!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contacts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
  

        private void btn_selectContact_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtContactId.Text, out int contactId))
            {
                selectedContactId = contactId;
                LoadContacts(); // Reload để đảm bảo dữ liệu đúng
            }
            else
            {
                MessageBox.Show("Please enter a valid Contact ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Add_Click_1(object sender, EventArgs e)
        {
            UpdateContactForm form = new UpdateContactForm(-1); // -1 để biểu thị thêm mới
            form.FormClosed += (s, args) => LoadContacts(); // Tải lại danh sách sau khi form đóng
            form.ShowDialog();
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (selectedContactId != -1)
            {
                UpdateContactForm form = new UpdateContactForm(selectedContactId); // Truyền contactId để chỉnh sửa
                form.FormClosed += (s, args) => LoadContacts(); // Tải lại danh sách sau khi form đóng
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a contact to edit!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ShowFullList_Click(object sender, EventArgs e)
        {
            Form showFullList = new ShowFullList();
            showFullList.FormClosed += (s, args) => LoadContacts(); // Tải lại danh sách sau khi form đóng
            showFullList.ShowDialog();

        }

        private void dgvContact_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvContact.Rows[e.RowIndex];
                selectedContactId = Convert.ToInt32(row.Cells["Id"].Value);
                txtContactId.Text = selectedContactId.ToString();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (selectedContactId != -1)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM TableContact WHERE Id = @Id AND userID = @UserID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Id", selectedContactId);
                        cmd.Parameters.AddWithValue("@UserID", GlobalUser.UserID);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Contact removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadContacts();
                        }
                        else
                        {
                            MessageBox.Show("Contact not found or not authorized!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error removing contact: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a contact to remove!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
