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
    public partial class AssignmentList: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf"";Integrated Security=True";
        private int contactId;
        private string contactName;
        public AssignmentList(int contactId, string contactName)
        {
            InitializeComponent();
            this.contactId = contactId; // Gán contactId
            this.contactName = contactName; // Gán contactName
            txtContactID.Text = contactId.ToString(); // Hiển thị contactId
            txtContactID.ReadOnly = true;
            txtContactName.Text = contactName; // Hiển thị contactName
            txtContactName.ReadOnly = true;
            PopulateSemesterComboBox();
            comboBoxSemester.SelectedIndexChanged += comboBoxSemester_SelectedIndexChanged;
            dgvAssignments.CellDoubleClick += dgvAssignments_CellDoubleClick;
        }

        private void PopulateSemesterComboBox()
        {
            comboBoxSemester.Items.AddRange(new string[]
            {
                "Semester 1", "Semester 2", "Semester 3", "Semester 4",
                "Semester 5", "Semester 6", "Semester 7", "Semester 8"
            });
            comboBoxSemester.SelectedIndex = 0;
            LoadAssignments();
        }

        private void comboBoxSemester_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAssignments();
        }

        private void LoadAssignments()
        {
            string selectedSemester = comboBoxSemester.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedSemester))
            {
                MessageBox.Show("Please select a semester!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT tc.CourseId, tco.label
                        FROM TeacherCourse tc
                        JOIN TableCourses tco ON tc.CourseId = tco.Id
                        WHERE tc.ContactId = @ContactId AND tc.Semester = @Semester";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ContactId", contactId);
                    cmd.Parameters.AddWithValue("@Semester", selectedSemester);

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvAssignments.DataSource = dt;

                    // Đặt tiêu đề cho các cột
                    if (dgvAssignments.Columns.Contains("CourseId")) dgvAssignments.Columns["CourseId"].HeaderText = "Course ID";
                    if (dgvAssignments.Columns.Contains("label")) dgvAssignments.Columns["label"].HeaderText = "Course Name";

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No assignments found for this semester!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assignments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAssignments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAssignments.Rows[e.RowIndex];
                int courseId = Convert.ToInt32(row.Cells["CourseId"].Value);
                string courseName = row.Cells["label"].Value.ToString();
                string semester = comboBoxSemester.SelectedItem.ToString();

                ClassList form = new ClassList(courseId, courseName, semester, contactName);
                form.ShowDialog();
            }
        }
    }
}
