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
    public partial class AVGScoreByCourse: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        public AVGScoreByCourse()
        {
            InitializeComponent();
        }

        private void AVGScoreByCourse_Load(object sender, EventArgs e)
        {
            SetupDataGridView();

        }

        private void SetupDataGridView()
        {
            dgv_AVGScore.Columns.Clear();
            dgv_AVGScore.AutoGenerateColumns = false;

            dgv_AVGScore.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "label",
                HeaderText = "Label"
            });

            var avgScoreColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AverageGrade",
                HeaderText = "Average Grade"
            };
            avgScoreColumn.DefaultCellStyle.Format = "N2"; 
            dgv_AVGScore.Columns.Add(avgScoreColumn);
        }

        private void LoadAverageScores()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT tc.label, ROUND(AVG(ts.student_score), 2) AS AverageGrade
                        FROM TableCourses tc
                        LEFT JOIN TableScore ts ON tc.Id = ts.course_id
                        GROUP BY tc.Id, tc.label
                        HAVING AVG(ts.student_score) IS NOT NULL";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable avgScoreTable = new DataTable();

                    conn.Open();
                    adapter.Fill(avgScoreTable);

                    dgv_AVGScore.DataSource = avgScoreTable;

                    if (avgScoreTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No average scores available to display!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading average scores: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadAverageScores();
        }
    }
}
