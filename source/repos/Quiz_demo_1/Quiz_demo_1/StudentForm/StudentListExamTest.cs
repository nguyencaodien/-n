using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_demo_1
{
    public partial class StudentListExamTest : Form
    {
        private Exam currentExam;
        private int currentIndex = 0;
        private int[] selectedAnswers;

        internal StudentListExamTest(Exam exam)
        {
            InitializeComponent();
            currentExam = exam;
            selectedAnswers = new int[currentExam.Questions.Count];
            for (int i = 0; i < selectedAnswers.Length; i++) selectedAnswers[i] = -1;
        }

        private void ExamTakingForm_Load(object sender, EventArgs e)
        {
            LoadQuestionNumbers();
            DisplayQuestion(0);
        }

        private void LoadQuestionNumbers()
        {
            pnlQuestionNumbers.Controls.Clear();
            for (int i = 0; i < currentExam.Questions.Count; i++)
            {
                Button btn = new Button();
                btn.Text = (i + 1).ToString();
                btn.Width = 40;
                btn.Height = 40;
                btn.Margin = new Padding(5);
                btn.Tag = i;
                btn.Click += QuestionNumber_Click;
                pnlQuestionNumbers.Controls.Add(btn);
            }
        }

        private void QuestionNumber_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int index = (int)btn.Tag;
            DisplayQuestion(index);
        }

        private void DisplayQuestion(int index)
        {
            currentIndex = index;
            Question q = currentExam.Questions[index];
            lblQuestion.Text = $"Câu {index + 1}: {q.Content}";

            rdoA.Text = q.Options[0];
            rdoB.Text = q.Options[1];
            rdoC.Text = q.Options[2];
            rdoD.Text = q.Options[3];

            // bỏ chọn hết
            rdoA.Checked = rdoB.Checked = rdoC.Checked = rdoD.Checked = false;
            if (selectedAnswers[index] != -1)
            {
                switch (selectedAnswers[index])
                {
                    case 0: rdoA.Checked = true; break;
                    case 1: rdoB.Checked = true; break;
                    case 2: rdoC.Checked = true; break;
                    case 3: rdoD.Checked = true; break;
                }
            }

            lblIndex.Text = $"Câu {index + 1}/{currentExam.Questions.Count}";
        }

        private void SaveAnswer()
        {
            if (rdoA.Checked) selectedAnswers[currentIndex] = 0;
            else if (rdoB.Checked) selectedAnswers[currentIndex] = 1;
            else if (rdoC.Checked) selectedAnswers[currentIndex] = 2;
            else if (rdoD.Checked) selectedAnswers[currentIndex] = 3;
            else selectedAnswers[currentIndex] = -1;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            SaveAnswer();
            if (currentIndex < currentExam.Questions.Count - 1)
                DisplayQuestion(currentIndex + 1);
            else
                MessageBox.Show("Bạn đã đến câu cuối!");
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            SaveAnswer();
            if (currentIndex > 0)
                DisplayQuestion(currentIndex - 1);
            else
                MessageBox.Show("Đây là câu đầu tiên!");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
