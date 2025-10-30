using Day02.Course;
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
    public partial class MainForm: Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        //STUDENT
        private void addNewStudeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddStudent formAddStudent = new FormAddStudent();
            formAddStudent.ShowDialog();
        }

        private void studentListToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormStudentList formStudentList = new FormStudentList();
            formStudentList.ShowDialog();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormUpdateStudent formUpdateStudent = new FormUpdateStudent();
            formUpdateStudent.ShowDialog();
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.ShowDialog();
           // Application.Exit();
        }

        private void statisticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormStatistics formStatistics = new FormStatistics();
            formStatistics.ShowDialog();
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormPrint = new FormPrint();
            FormPrint.ShowDialog();
        }

        private void manageStudentFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form ManageStudentsForm= new ManageStudentsForm();
            ManageStudentsForm.ShowDialog();
        }

        //ADMIN
        private void approveDeleteRegisterRequestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormAdmin = new FormAdmin();
            FormAdmin.ShowDialog();
        }

        private void updateContactToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        //COURSE
        private void manageCourseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormManageCourse = new FormManageCourse();
            FormManageCourse.ShowDialog();

        }
        private void printToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PrintCourseForm printCourseForm = new PrintCourseForm();
            printCourseForm.ShowDialog();
        }



        //SCORE
        private void manageScoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form ManageScoreForm = new ManageScoreForm();
            ManageScoreForm.ShowDialog();
        }

        private void aVGScoreByCourseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form AVGScoreByCourse = new AVGScoreByCourse();
            AVGScoreByCourse.ShowDialog();
        }

        private void printToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }


        //RESULT
        private void aVGResultByScoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AVGResultByScore formAVGResultByScore = new AVGResultByScore();
            formAVGResultByScore.ShowDialog();
        }

        private void statisticResultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StatisticResultForm statisticResultForm = new StatisticResultForm();
            statisticResultForm.ShowDialog();
        }


    }
}
