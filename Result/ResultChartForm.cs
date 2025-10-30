using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day02
{
    public partial class ResultChartForm: Form
    {

        public ResultChartForm(string passVsFailChartPath, string passClassificationChartPath)
        {
            InitializeComponent();
            LoadCharts(passVsFailChartPath, passClassificationChartPath);
        }



        private void LoadCharts(string passVsFailChartPath, string passClassificationChartPath)
        {
            try
            {
                if (System.IO.File.Exists(passVsFailChartPath))
                {
                    picPassVsFail.Image = Image.FromFile(passVsFailChartPath);
                }
                else
                {
                    MessageBox.Show($"Chart file '{passVsFailChartPath}' not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                if (System.IO.File.Exists(passClassificationChartPath))
                {
                    picPassClassification.Image = Image.FromFile(passClassificationChartPath);
                }
                else
                {
                    MessageBox.Show($"Chart file '{passClassificationChartPath}' not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading charts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
