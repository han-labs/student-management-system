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
using System.Windows.Forms.DataVisualization.Charting;

namespace Day02
{
    public partial class FormStatistics: Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\huynh\Study\Backend Learning\C_sharp\WIPR\Day02\Day02\DB_Users.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        public FormStatistics()
        {
            InitializeComponent();
            panelMale.Visible = false;
            panelFemale.Visible = false;
            panelOther.Visible = false;
            chartGender.Visible = false;
        }

        private void btnShowStats_Click(object sender, EventArgs e)
        {
            LoadStatistics();
            // Hiển thị các panel khi nhấn nút
            panelMale.Visible = true;
            panelFemale.Visible = true;
            panelOther.Visible = true;
            chartGender.Visible = false;

        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            LoadChart();
            // Hiển thị chart, ẩn các panel
            chartGender.Visible = true;
            panelMale.Visible = false;
            panelFemale.Visible = false;
            panelOther.Visible = false;
        }

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy tổng số sinh viên
                    string queryTotal = "SELECT COUNT(*) FROM TableStudents";
                    SqlCommand cmdTotal = new SqlCommand(queryTotal, conn);
                    int totalStudents = (int)cmdTotal.ExecuteScalar();

                    // Lấy số lượng sinh viên theo từng giới tính
                    string queryGender = "SELECT gender, COUNT(*) as Count FROM TableStudents GROUP BY gender";
                    SqlCommand cmdGender = new SqlCommand(queryGender, conn);
                    SqlDataReader reader = cmdGender.ExecuteReader();

                    int maleCount = 0, femaleCount = 0, otherCount = 0;

                    // Gỡ lỗi: Hiển thị giá trị gender từ cơ sở dữ liệu
                    string debugMessage = "Gender values from database:\n";
                    while (reader.Read())
                    {
                        string gender = reader["gender"]?.ToString()?.Trim(); // Bỏ khoảng trắng thừa
                        int count = (int)reader["Count"];
                        debugMessage += $"Gender: '{gender}', Count: {count}\n";

                        // Chuẩn hóa giá trị gender (không phân biệt hoa thường)
                        if (string.IsNullOrEmpty(gender))
                        {
                            continue; // Bỏ qua nếu gender là NULL
                        }

                        gender = gender.ToLower();
                        if (gender == "male") maleCount = count;
                        else if (gender == "female") femaleCount = count;
                        else if (gender == "other") otherCount = count;
                    }
                    reader.Close();


                    // Tính tỷ lệ phần trăm
                    double malePercentage = totalStudents > 0 ? (maleCount * 100.0 / totalStudents) : 0;
                    double femalePercentage = totalStudents > 0 ? (femaleCount * 100.0 / totalStudents) : 0;
                    double otherPercentage = totalStudents > 0 ? (otherCount * 100.0 / totalStudents) : 0;

                    // Cập nhật giao diện
                    lblTotalStudents.Text = $"TOTAL Students: {totalStudents}";
                    lblMale.Text = $"Male: {malePercentage:F1}%";
                    lblFemale.Text = $"Female: {femalePercentage:F1}%";
                    lblOther.Text = $"Other: {otherPercentage:F1}%";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading statistics: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChart()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy tổng số sinh viên
                    string queryTotal = "SELECT COUNT(*) FROM TableStudents";
                    SqlCommand cmdTotal = new SqlCommand(queryTotal, conn);
                    int totalStudents = (int)cmdTotal.ExecuteScalar();

                    // Cập nhật tổng số sinh viên
                    lblTotalStudents.Text = $"TOTAL Students: {totalStudents}";

                    // Lấy số lượng sinh viên theo từng giới tính
                    string queryGender = "SELECT gender, COUNT(*) as Count FROM TableStudents GROUP BY gender";
                    SqlCommand cmdGender = new SqlCommand(queryGender, conn);
                    SqlDataReader reader = cmdGender.ExecuteReader();

                    // Xóa dữ liệu cũ trong chart
                    chartGender.Series.Clear();
                    chartGender.ChartAreas.Clear();

                    // Tạo ChartArea
                    ChartArea chartArea = new ChartArea();
                    chartGender.ChartAreas.Add(chartArea);

                    // Tạo Series cho biểu đồ cột
                    Series series = new Series("Gender Distribution")
                    {
                        ChartType = SeriesChartType.Column
                    };
                    chartGender.Series.Add(series);

                    // Lưu trữ số lượng để tính tỷ lệ phần trăm
                    Dictionary<string, int> genderCounts = new Dictionary<string, int>();

                    // Thêm dữ liệu vào Series
                    while (reader.Read())
                    {
                        string gender = reader["gender"].ToString();
                        int count = (int)reader["Count"];
                        genderCounts[gender] = count;
                        series.Points.AddXY(gender, count);
                    }
                    reader.Close();

                    // Tính và hiển thị tỷ lệ phần trăm trên biểu đồ
                    foreach (DataPoint point in series.Points)
                    {
                        string gender = point.AxisLabel;
                        int count = genderCounts[gender];
                        double percentage = totalStudents > 0 ? (count * 100.0 / totalStudents) : 0;
                        point.Label = $"{percentage:F1}%"; // Hiển thị tỷ lệ phần trăm trên cột
                    }

                    // Tùy chỉnh giao diện biểu đồ
                    chartGender.Titles.Clear();
                    chartGender.Titles.Add("Student Gender Distribution");
                    chartGender.ChartAreas[0].AxisX.Title = "Gender";
                    chartGender.ChartAreas[0].AxisY.Title = "Number of Students";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading chart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        }



}
