using Day02.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day02
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (Environment.OSVersion.Version.Major >= 6)
                SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Application.Run(new AVGScoreByCourse());
            //Application.Run(new AVGResultByScore());
            //Application.Run(new StatisticResultForm());
            //Application.Run(new PrintCourseForm());
            //Application.Run(new MainForm());
            Application.Run(new Form1());
            //Application.Run(new ManageScoreForm());
            //Application.Run(new FormUpdateStudent());


        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}
