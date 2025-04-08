using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day02
{
    public partial class FormAdmin: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";

        public FormAdmin()
        {
            InitializeComponent();
            LoadUserRequests();

        }

        private void LoadUserRequests()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id, Username, Password, Email, Role, Status FROM TableUsers WHERE Status = 'Pending'";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvRequestReview.DataSource = dataTable;

                    // Kiểm tra xem các cột nút đã tồn tại chưa
                    if (dgvRequestReview.Columns["Approve"] == null)
                    {
                        DataGridViewButtonColumn approveButtonColumn = new DataGridViewButtonColumn();
                        approveButtonColumn.HeaderText = "Approve";
                        approveButtonColumn.Name = "Approve"; // Đặt tên cho cột
                        approveButtonColumn.Text = "Approve";
                        approveButtonColumn.UseColumnTextForButtonValue = true;
                        dgvRequestReview.Columns.Add(approveButtonColumn);
                    }

                    if (dgvRequestReview.Columns["Delete"] == null)
                    {
                        DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
                        deleteButtonColumn.HeaderText = "Delete";
                        deleteButtonColumn.Name = "Delete"; // Đặt tên cho cột
                        deleteButtonColumn.Text = "Delete";
                        deleteButtonColumn.UseColumnTextForButtonValue = true;
                        dgvRequestReview.Columns.Add(deleteButtonColumn);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRequestReview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewColumn column = dgvRequestReview.Columns[e.ColumnIndex];
                if (column.HeaderText == "Approve")
                {
                    ApproveUser(e.RowIndex);
                }
                else if (column.HeaderText == "Delete")
                {
                    DeleteUser(e.RowIndex);
                }
            }
        }

        private void ApproveUser(int rowIndex)
        {
            int userId = Convert.ToInt32(dgvRequestReview.Rows[rowIndex].Cells["Id"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE TableUsers SET Status = 'Approved' WHERE Id = @Id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", userId);
                        command.ExecuteNonQuery();
                    }
                }
                LoadUserRequests(); // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteUser(int rowIndex)
        {
            int userId = Convert.ToInt32(dgvRequestReview.Rows[rowIndex].Cells["Id"].Value);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM TableUsers WHERE Id = @Id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", userId);
                        command.ExecuteNonQuery();
                    }
                }
                LoadUserRequests(); // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }







    }
}
