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
    public partial class UpdateContactForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        private int contactId;
        private bool isEditMode;
        private byte[] imageData;

        public UpdateContactForm(int contactId)
        {
            InitializeComponent();
            this.contactId = contactId;
            this.isEditMode = contactId != -1; // Nếu contactId != -1, là Edit mode
            ConfigureForm();
        }
        private void ConfigureForm()
        {
            if (isEditMode)
            {
                LoadContactDetails();
            }
        }
        private void LoadContactsIntoGrid()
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

                    // Thêm cột ảnh vào DataTable nếu chưa có
                    if (!dt.Columns.Contains("ImageDisplay"))
                    {
                        dt.Columns.Add("ImageDisplay", typeof(Image));
                    }

                    // Chuyển đổi dữ liệu ảnh từ byte[] sang Image
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["pic"] != DBNull.Value)
                        {
                            try
                            {
                                byte[] imageBytes = (byte[])row["pic"];
                                using (MemoryStream ms = new MemoryStream(imageBytes))
                                {
                                    Image img = Image.FromStream(ms);
                                    // Resize ảnh để hiển thị đẹp hơn (ví dụ: 100x100)
                                    row["ImageDisplay"] = ResizeImage(img, 100, 100);
                                }
                            }
                            catch (Exception)
                            {
                                row["ImageDisplay"] = null; // Xử lý lỗi khi ảnh không hợp lệ
                            }
                        }
                    }

                    // Xóa cột ảnh cũ (nếu có) để tránh trùng lặp
                    if (dgvContact.Columns.Contains("ImageDisplay"))
                    {
                        dgvContact.Columns.Remove("ImageDisplay");
                    }

                    // Gán DataSource
                    dgvContact.DataSource = dt;

                    // Thêm cột ảnh mới
                    DataGridViewImageColumn imageColumn = new DataGridViewImageColumn
                    {
                        Name = "ImageDisplay",
                        HeaderText = "Picture",
                        DataPropertyName = "ImageDisplay",
                        Width = 120, // Tăng chiều rộng để hiển thị đẹp hơn
                        ImageLayout = DataGridViewImageCellLayout.Zoom, // Giữ tỷ lệ ảnh
                        DefaultCellStyle = { NullValue = null } // Không hiển thị ảnh mặc định nếu null
                    };
                    dgvContact.Columns.Add(imageColumn);

                    // Tùy chỉnh các cột khác để nhất quán
                    dgvContact.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvContact.Columns["pic"].Visible = false; // Ẩn cột pic gốc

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
        private Image ResizeImage(Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                using (var wrapMode = new System.Drawing.Imaging.ImageAttributes())
                {
                    wrapMode.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }
        private void LoadContactDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT firstName, lastName, groupID, phone, email, address, pic FROM TableContact WHERE Id = @Id AND userID = @UserID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", contactId);
                    cmd.Parameters.AddWithValue("@UserID", GlobalUser.UserID);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtFirstName.Text = reader["firstName"].ToString();
                        txtLastName.Text = reader["lastName"].ToString();
                        txtGroupID.Text = reader["groupID"].ToString();
                        txtPhone.Text = reader["phone"].ToString();
                        txtEmail.Text = reader["email"].ToString();
                        txtAddress.Text = reader["address"].ToString();
                        if (reader["pic"] != DBNull.Value)
                        {
                            byte[] imageData = (byte[])reader["pic"];
                            using (MemoryStream ms = new MemoryStream(imageData))
                            {
                                pictureBox1.Image = Image.FromStream(ms);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Contact not found or not authorized!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contact: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateContactForm_Load(object sender, EventArgs e)
        {
            LoadContactsIntoGrid();
        }

        private void btn_selectContact_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtContactId.Text, out int selectedId))
            {
                contactId = selectedId;
                LoadContactDetails();
                isEditMode = true;
                btnAddContact.Visible = false;
                btn_EditContact.Visible = true;
                MessageBox.Show($"Selected Contact ID: {contactId}", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please enter a valid Contact ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName); // Giả định bạn có PictureBox tên pictureBox1
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pictureBox1.Image.Save(ms, pictureBox1.Image.RawFormat);
                        imageData = ms.ToArray();
                    }
                }
            }
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            try
            {
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string groupID = txtGroupID.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string email = txtEmail.Text.Trim();
                string address = txtAddress.Text.Trim();

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                {
                    MessageBox.Show("First Name and Last Name are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Tạo ID mới cho liên hệ
                    string getMaxIdQuery = "SELECT ISNULL(MAX(Id), 0) + 1 FROM TableContact";
                    SqlCommand getMaxIdCmd = new SqlCommand(getMaxIdQuery, conn);
                    int newContactId = (int)getMaxIdCmd.ExecuteScalar();

                    string insertQuery = @"INSERT INTO TableContact (Id, firstName, lastName, groupID, phone, email, address, userID, pic)
                                        VALUES (@Id, @FirstName, @LastName, @GroupID, @Phone, @Email, @Address, @UserID, @Pic)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@Id", newContactId);
                    insertCmd.Parameters.AddWithValue("@FirstName", firstName);
                    insertCmd.Parameters.AddWithValue("@LastName", lastName);
                    insertCmd.Parameters.AddWithValue("@GroupID", groupID);
                    insertCmd.Parameters.AddWithValue("@Phone", phone);
                    insertCmd.Parameters.AddWithValue("@Email", email);
                    insertCmd.Parameters.AddWithValue("@Address", address);
                    insertCmd.Parameters.AddWithValue("@UserID", GlobalUser.UserID);
                    insertCmd.Parameters.AddWithValue("@Pic", (object)imageData ?? DBNull.Value);

                    insertCmd.ExecuteNonQuery();
                    MessageBox.Show("Contact added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadContactsIntoGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding contact: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_EditContact_Click(object sender, EventArgs e)
        {
            try
            {
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string groupID = txtGroupID.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string email = txtEmail.Text.Trim();
                string address = txtAddress.Text.Trim();

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                {
                    MessageBox.Show("First Name and Last Name are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = @"UPDATE TableContact 
                                        SET firstName = @FirstName, lastName = @LastName, groupID = @GroupID, 
                                            phone = @Phone, email = @Email, address = @Address, pic = @Pic
                                        WHERE Id = @Id AND userID = @UserID";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@FirstName", firstName);
                    updateCmd.Parameters.AddWithValue("@LastName", lastName);
                    updateCmd.Parameters.AddWithValue("@GroupID", groupID);
                    updateCmd.Parameters.AddWithValue("@Phone", phone);
                    updateCmd.Parameters.AddWithValue("@Email", email);
                    updateCmd.Parameters.AddWithValue("@Address", address);
                    updateCmd.Parameters.AddWithValue("@Pic", (object)imageData ?? DBNull.Value);
                    updateCmd.Parameters.AddWithValue("@Id", contactId);
                    updateCmd.Parameters.AddWithValue("@UserID", GlobalUser.UserID);

                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Contact updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Không đóng form ngay, chỉ thông báo
                        LoadContactDetails(); // Tải lại thông tin để đồng bộ với dữ liệu mới
                        LoadContactsIntoGrid();
                    }
                    else
                    {
                        MessageBox.Show("Contact not found or not authorized!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating contact: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void ClearFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtGroupID.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            pictureBox1.Image = null;
            imageData = null;
        }
        private void dgvContact_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvContact.Rows[e.RowIndex];
                contactId = Convert.ToInt32(row.Cells["Id"].Value);
                // Điền dữ liệu từ hàng được chọn vào các trường
                txtFirstName.Text = row.Cells["firstName"].Value?.ToString();
                txtLastName.Text = row.Cells["lastName"].Value?.ToString();
                txtGroupID.Text = row.Cells["groupID"].Value?.ToString();
                txtPhone.Text = row.Cells["phone"].Value?.ToString();
                txtEmail.Text = row.Cells["email"].Value?.ToString();
                txtAddress.Text = row.Cells["address"].Value?.ToString();

                // Chuyển sang chế độ chỉnh sửa
                isEditMode = true;
                btnAddContact.Visible = false;
                btn_EditContact.Visible = true;
                LoadContactDetails(); // Đảm bảo tải đầy đủ thông tin, bao gồm ảnh nếu có
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (contactId == -1)
            {
                MessageBox.Show("Please select a contact to assign courses!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            AssignWorkForm form = new AssignWorkForm(contactId);
            form.ShowDialog();
        }
    }
}
