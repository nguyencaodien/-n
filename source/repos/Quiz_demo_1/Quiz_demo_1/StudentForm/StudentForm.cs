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
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }
        private void LoadFormToPanel(Form form)
        {
            panelloadform.Controls.Clear();           // Xóa form cũ trong panel
            form.TopLevel = false;                     // Form con không phải là top-level
            form.FormBorderStyle = FormBorderStyle.None; // Xóa viền form
            form.Dock = DockStyle.Fill;                // Chiếm toàn bộ panel
            panelloadform.Controls.Add(form);         // Thêm form vào panel
            form.Show();                               // Hiển thị form
        }
        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadFormToPanel(new StudentHome());
        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }

        private void trangChủToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new StudentHome());
        }

        private void giáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new StudentTeacher());
        }

        private void danhSáchLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new StudentListClass());
        }

        private void đềThiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new StudentListExam());
        }

        private void lịchSửThiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new StudentExamHistory());
        }
    }
}
