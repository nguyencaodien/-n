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
    public partial class TeacherForm : Form
    {
        public TeacherForm()
        {
            InitializeComponent();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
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
        private void TeacherForm_Load(object sender, EventArgs e)
        {

        }

        private void trangChủToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new TeacherHome());
        }

        private void họcSinhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new TeacherClass());
        }

        private void đềThiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new TeacherExam());
        }

        private void kìThiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new TeacherTest());
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new TeacherStatistics());
        }
    }
}
