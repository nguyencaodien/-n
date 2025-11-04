using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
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
    public partial class AdminUserManage : Form
    {
        public AdminUserManage()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        ListUser listUser = new ListUser();
        private void AdminUserManage_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add(UserRole.Admin.ToString());
            comboBox1.Items.Add(UserRole.Teacher.ToString());
            comboBox1.Items.Add(UserRole.Student.ToString());
            DataContractSerializer senerialize = new DataContractSerializer(typeof(ListUser));
            using (FileStream fs = new FileStream("users.xml",FileMode.Open))
            {
                listUser = (ListUser)senerialize.ReadObject(fs);
            }
            dataGridView1.DataSource = listUser.Users;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Gán giá trị các ô vào TextBox, ComboBox
                textBox1.Text = selectedRow.Cells[0].Value?.ToString() ?? "";
                textBox2.Text = selectedRow.Cells[1].Value?.ToString() ?? "";
                comboBox1.Text = selectedRow.Cells[2].Value?.ToString() ?? "";
            }
        }

        private void addbt_Click(object sender, EventArgs e)
        {
            UserRole role = UserRole.Student;
            if(comboBox1.Text == "Teacher")
            {
                role = UserRole.Teacher;
            }
            else
            {
                if(comboBox1.Text == "Admin")
                {
                    role = UserRole.Admin;
                }
            }
            listUser.Add(new User(textBox1.Text, textBox2.Text, role));
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listUser.Users;
        }

        private void changebt_Click(object sender, EventArgs e)
        {

        }
    }
}
