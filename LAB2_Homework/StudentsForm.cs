using BLL; // Gọi tầng BLL
using DAL; // Gọi tầng DAL (để lấy kiểu Student)
using System;
using System.Windows.Forms;

namespace LAB2_Homework
{
    public partial class StudentsForm : Form
    {
        // Khởi tạo Service
        private readonly StudentService _service = new StudentService();

        public StudentsForm()
        {
            InitializeComponent();
        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // Hàm tải dữ liệu dùng Service (Ngắn gọn hơn nhiều so với SQL cũ)
        private void LoadData()
        {
            dataGridView1.DataSource = _service.GetAllStudents();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng Student từ dữ liệu nhập (Bạn nên dùng TextBox thay vì fix cứng)
            Student s = new Student()
            {
                StudentName = "New Student 3-Tier",
                DateOfBirth = DateTime.Now,
                City = "HCMC",
                Age = 20,
                YearOfEnroll = 2026,
                Major = "SE",
                GPA = 9.0m
            };

            _service.AddStudent(s);
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["StudentID"].Value);

                Student s = new Student()
                {
                    StudentID = id,
                    StudentName = "Updated Name",
                    // ... Thêm các trường khác cần update ...
                    DateOfBirth = DateTime.Now,
                    City = "Da Nang",
                    Age = 22,
                    YearOfEnroll = 2024,
                    Major = "IT",
                    GPA = 8.5m
                };

                _service.UpdateStudent(s);
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["StudentID"].Value);
                _service.DeleteStudent(id);
                LoadData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}