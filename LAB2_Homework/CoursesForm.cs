using BLL;
using DAL;
using System;
using System.Windows.Forms;

namespace LAB2_Homework
{
    public partial class CoursesForm : Form
    {
        private readonly CourseService _service = new CourseService();

        public CoursesForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dataGridView1.DataSource = _service.GetAllCourses();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Course c = new Course { CourseName = "New Course" }; 
            _service.AddCourse(c);
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CourseID"].Value);
                Course c = new Course { CourseID = id, CourseName = "Updated Name" };
                _service.UpdateCourse(c);
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CourseID"].Value);
                _service.DeleteCourse(id);
                LoadData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
    }
}