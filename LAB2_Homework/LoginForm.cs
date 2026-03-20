using System;
using System.Windows.Forms;
using BLL; // Gọi tầng BLL

namespace LAB2_Homework
{
    public partial class LoginForm : Form
    {
        // Khởi tạo Service
        private readonly UserService _userService = new UserService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPasswork.Text; // Giữ nguyên tên biến txtPasswork như code cũ của bạn

            try
            {
                // Gọi hàm Login từ tầng BLL thay vì viết SQL trực tiếp
                if (_userService.Login(username, password))
                {
                    MessageBox.Show("Login successful!", "Notification");

                    this.Hide();
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Login failed. Please check your username and password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}