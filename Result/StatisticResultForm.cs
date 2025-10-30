using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day02
{
    public partial class StatisticResultForm: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private DataTable avgScoreByCourseTable;

        public StatisticResultForm()
        {
            InitializeComponent();
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT s.studentId, AVG(ts.student_score) AS AverageScore
                        FROM TableStudents s
                        LEFT JOIN TableScore ts ON s.studentId = ts.student_id
                        GROUP BY s.studentId
                        HAVING AVG(ts.student_score) IS NOT NULL";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    int totalStudents = 0;
                    int passCount = 0;
                    int failCount = 0;
                    int excellentCount = 0;
                    int goodCount = 0;
                    int fairCount = 0;
                    int averageCount = 0;

                    while (reader.Read())
                    {
                        double avgScore = reader.GetDouble(reader.GetOrdinal("AverageScore"));
                        totalStudents++;

                        if (avgScore >= 5)
                        {
                            passCount++;
                            string result = GetResult(avgScore);
                            switch (result)
                            {
                                case "Excellent":
                                    excellentCount++;
                                    break;
                                case "Good":
                                    goodCount++;
                                    break;
                                case "Fair":
                                    fairCount++;
                                    break;
                                case "Average":
                                    averageCount++;
                                    break;
                            }
                        }
                        else
                        {
                            failCount++;
                        }
                    }
                    reader.Close();

                    if (totalStudents == 0)
                    {
                        MessageBox.Show("No data available to display charts!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Tính tỷ lệ Pass và Fail
                    double passPercentage = (double)passCount / totalStudents * 100;
                    double failPercentage = (double)failCount / totalStudents * 100;

                    // Tính tỷ lệ trong nhóm Pass
                    double excellentPercentage = passCount > 0 ? (double)excellentCount / passCount * 100 : 0;
                    double goodPercentage = passCount > 0 ? (double)goodCount / passCount * 100 : 0;
                    double fairPercentage = passCount > 0 ? (double)fairCount / passCount * 100 : 0;
                    double averagePercentage = passCount > 0 ? (double)averageCount / passCount * 100 : 0;

                    // Tạo biểu đồ 1: Pass vs Fail
                    string chart1Script = @"
import matplotlib.pyplot as plt

# Dữ liệu cho biểu đồ Pass vs Fail
labels = ['Pass', 'Fail']
percentages = [" + passPercentage.ToString("F2") + ", " + failPercentage.ToString("F2") + @"]
colors = ['#4CAF50', '#F44336']

# Tạo biểu đồ cột
plt.figure(figsize=(6, 4))
plt.bar(labels, percentages, color=colors)
plt.title('Pass vs Fail Percentage')
plt.ylabel('Percentage (%)')
plt.ylim(0, 100)

# Thêm giá trị trên mỗi cột
for i, v in enumerate(percentages):
    plt.text(i, v + 2, f'{v:.2f}%', ha='center', va='bottom')

plt.savefig('pass_vs_fail_chart.png')
plt.close()
";

                    // Tạo biểu đồ 2: Phân loại trong nhóm Pass
                    string chart2Script = @"
import matplotlib.pyplot as plt

# Dữ liệu cho biểu đồ phân loại trong nhóm Pass
labels = ['Excellent', 'Good', 'Fair', 'Average']
percentages = [" + excellentPercentage.ToString("F2") + ", " + goodPercentage.ToString("F2") + ", " + fairPercentage.ToString("F2") + ", " + averagePercentage.ToString("F2") + @"]
colors = ['#2196F3', '#FFC107', '#FF9800', '#4CAF50']

# Tạo biểu đồ cột
plt.figure(figsize=(8, 4))
plt.bar(labels, percentages, color=colors)
plt.title('Pass Classification Percentage')
plt.ylabel('Percentage (%)')
plt.ylim(0, 100)

# Thêm giá trị trên mỗi cột
for i, v in enumerate(percentages):
    plt.text(i, v + 2, f'{v:.2f}%', ha='center', va='bottom')

plt.savefig('pass_classification_chart.png')
plt.close()
";

                    // Ghi 2 script vào 2 file riêng
                    string chart1Path = "pass_vs_fail_chart.png";
                    string chart2Path = "pass_classification_chart.png";
                    string script1File = "pass_vs_fail_chart_script.py";
                    string script2File = "pass_classification_chart_script.py";
                    File.WriteAllText(script1File, chart1Script);
                    File.WriteAllText(script2File, chart2Script);

                    // Thực thi script Python để tạo biểu đồ
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "python",
                        Arguments = $"\"{script1File}\"",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }).WaitForExit();

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "python",
                        Arguments = $"\"{script2File}\"",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }).WaitForExit();

                    // Kiểm tra xem file đã được tạo chưa
                    if (File.Exists(chart1Path) && File.Exists(chart2Path))
                    {
                        // Mở form mới để hiển thị biểu đồ
                        ResultChartForm chartForm = new ResultChartForm(chart1Path, chart2Path);
                        chartForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("One or more chart files were not generated correctly!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating charts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }
        
       

        private void StatisticResultForm_Load(object sender, EventArgs e)
        {
            LoadStatisticByCourse();
            LoadStatisticForResult();
        }


        private void LoadStatisticByCourse()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT tc.label, ROUND(AVG(ts.student_score), 2) AS AverageGrade
                        FROM TableCourses tc
                        JOIN StudentCourse sc ON tc.Id = sc.CourseId
                        LEFT JOIN TableScore ts ON tc.Id = ts.course_id AND sc.StudentId = ts.student_id
                        GROUP BY tc.Id, tc.label
                        HAVING AVG(ts.student_score) IS NOT NULL";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    avgScoreByCourseTable = new DataTable();

                    conn.Open();
                    adapter.Fill(avgScoreByCourseTable);

                    dgvStatisticByCourse.DataSource = avgScoreByCourseTable;

                    if (avgScoreByCourseTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No average scores available to display!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading average scores by course: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatisticForResult()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Bước 1: Lấy tất cả điểm trung bình của sinh viên
                    string query = @"
                        SELECT s.studentId, AVG(ts.student_score) AS AverageScore
                        FROM TableStudents s
                        LEFT JOIN TableScore ts ON s.studentId = ts.student_id
                        GROUP BY s.studentId
                        HAVING AVG(ts.student_score) IS NOT NULL";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    int totalStudents = 0;
                    int passCount = 0;
                    int failCount = 0;
                    int excellentCount = 0;
                    int goodCount = 0;
                    int fairCount = 0;
                    int averageCount = 0;

                    while (reader.Read())
                    {
                        double avgScore = reader.GetDouble(reader.GetOrdinal("AverageScore"));
                        totalStudents++;

                        if (avgScore >= 5)
                        {
                            passCount++;
                            string result = GetResult(avgScore);
                            switch (result)
                            {
                                case "Excellent":
                                    excellentCount++;
                                    break;
                                case "Good":
                                    goodCount++;
                                    break;
                                case "Fair":
                                    fairCount++;
                                    break;
                                case "Average":
                                    averageCount++;
                                    break;
                            }
                        }
                        else
                        {
                            failCount++;
                        }
                    }
                    reader.Close();

                    if (totalStudents == 0)
                    {
                        MessageBox.Show("No student scores available to analyze!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Tính tỷ lệ Pass và Fail
                    double passPercentage = (double)passCount / totalStudents * 100;
                    double failPercentage = (double)failCount / totalStudents * 100;

                    lblPass.Text = $"Pass: {passPercentage:N2}%";
                    lblFail.Text = $"Fail: {failPercentage:N2}%";

                    // Tính tỷ lệ trong nhóm Pass
                    if (passCount > 0)
                    {
                        double excellentPercentage = (double)excellentCount / passCount * 100;
                        double goodPercentage = (double)goodCount / passCount * 100;
                        double fairPercentage = (double)fairCount / passCount * 100;
                        double averagePercentage = (double)averageCount / passCount * 100;

                        lblExcellent.Text = $"Excellent: {excellentPercentage:N2}%";
                        lblGood.Text = $"Good: {goodPercentage:N2}%";
                        lblFair.Text = $"Fair: {fairPercentage:N2}%";
                        lblAverage.Text = $"Average: {averagePercentage:N2}%";
                    }
                    else
                    {
                        lblExcellent.Text = "Excellent: 0.00%";
                        lblGood.Text = "Good: 0.00%";
                        lblFair.Text = "Fair: 0.00%";
                        lblAverage.Text = "Average: 0.00%";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading statistic for result: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetResult(double averageScore)
        {
            if (averageScore >= 9 && averageScore <= 10)
                return "Excellent";
            else if (averageScore >= 8 && averageScore < 9)
                return "Good";
            else if (averageScore >= 6.5 && averageScore < 8)
                return "Fair";
            else if (averageScore >= 5 && averageScore < 6.5)
                return "Average";
            else
                return "Fail";
        }




    }
}
