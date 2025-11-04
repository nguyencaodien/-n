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
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace Quiz_demo_1
{
    public partial class Login : Form
    {
        private bool checkLogin(string name, string pass, out UserRole role)
        {
            role = UserRole.Student;
            string filepath = "users.xml";

            if (!File.Exists(filepath))
            {
                MessageBox.Show("Chương trình chưa có tài khoản.");
                return false;
            }

            // Kiểm tra file có bị rỗng không
            FileInfo fi = new FileInfo(filepath);
            if (fi.Length == 0)
            {
                MessageBox.Show("File dữ liệu người dùng bị rỗng!");
                return false;
            }

            DataContractSerializer serializer = new DataContractSerializer(typeof(ListUser));
            ListUser listUser;

            try
            {
                using (FileStream fs = new FileStream(filepath, FileMode.Open))
                {
                    listUser = (ListUser)serializer.ReadObject(fs);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đọc file người dùng: " + ex.Message);
                return false;
            }

            for (int i = 0; i < listUser.Users.Count; i++)
            {
                User currentUser = listUser.Users[i];

                if (currentUser.Username == name)
                {
                    if (currentUser.Password == pass)
                    {
                        role = currentUser.Role;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Sai mật khẩu!");
                        return false;
                    }
                }
            }

            MessageBox.Show("Không tìm thấy tài khoản này!");
            return false;
        }
        public Login()
        {
            InitializeComponent();
            ListUser users = new ListUser();
            users.Add(new User("Nguyen Cao Dien","123",UserRole.Admin));
            users.Add(new User("Pham Tuan Dat", "123", UserRole.Student));
            users.Add(new User("Tran Le Quan","123",UserRole.Teacher));
            string path = "users.xml";
            DataContractSerializer serializer = new DataContractSerializer(typeof(ListUser));

            if (!File.Exists(path))
            {
                using (FileStream fs = new FileStream(path, FileMode.Create))
                    serializer.WriteObject(fs, users);
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            UserRole role;

            bool success = checkLogin(username, password, out role);

            if (success)
            {
                Form nextForm = null;
                if (role == UserRole.Admin)
                    nextForm = new AdminForm();
                else if (role == UserRole.Teacher)
                    nextForm = new TeacherForm();
                else
                    nextForm = new StudentForm();

                // Đăng ký sự kiện khi form mới đóng -> thoát chương trình
                nextForm.FormClosed += (s, args) => Application.Exit();

                nextForm.Show();
                this.Hide();
            }
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
