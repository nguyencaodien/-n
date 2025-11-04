using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_demo_1
{
    public partial class StudentListExam : Form
    {
        List<Exam> exams = new List<Exam>();
        public StudentListExam()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void StudentListExam_Load(object sender, EventArgs e)
        {
            string filepath = "ExamData.xml";
            exams = DataHelper.LoadData<List<Exam>>(filepath);

            if (exams == null)
            {
                MessageBox.Show("Chưa có bài thi nào được tạo!");
                exams = new List<Exam>();
            }

            dataGridView1.DataSource = exams;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (index < 0)
            {
                return;
            }
            DataGridViewRow selectedRow = dataGridView1.Rows[index];
            testTextBox.Text = selectedRow.Cells[0].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool a = false;
            int index = 0;
            for (int i = 0; i < exams.Count(); i++)
            {
                if(testTextBox.Text == exams[i].Title)
                {
                    a = true;
                    index = i;
                    break;
                }
            }
            if (a)
            {
                new StudentListExamTest(exams[index]).ShowDialog();
            }
        }
    }
}
