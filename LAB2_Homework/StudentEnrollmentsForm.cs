using BLL;
using DAL;
using System;
using System.Windows.Forms;

namespace LAB2_Homework
{
    public partial class StudentEnrollmentsForm : Form
    {
        private readonly StudentCourseService _service = new StudentCourseService();

        public StudentEnrollmentsForm()
        {
            InitializeComponent();
        }

        private void StudentEnrollmentsForm_Load(object sender, EventArgs e)
        {
            LoadComboBox();
        }

        private void LoadComboBox()
        {
            comboBoxCourses.DataSource = _service.GetAllCourses();
            comboBoxCourses.DisplayMember = "CourseName";
            comboBoxCourses.ValueMember = "CourseID";
        }

        private void LoadData()
        {
            if (comboBoxCourses.SelectedValue != null)
            {
                int courseId;
                if (int.TryParse(comboBoxCourses.SelectedValue.ToString(), out courseId))
                {
                    dataGridView1.DataSource = _service.GetEnrollmentsByCourse(courseId);
                }
            }
        }

        private void comboBoxCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxCourses.SelectedValue == null) return;
            int courseId = (int)comboBoxCourses.SelectedValue;

            _service.AddEnrollment(1, courseId);
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && comboBoxCourses.SelectedValue != null)
            {
                int studentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["StudentID"].Value);
                int courseId = (int)comboBoxCourses.SelectedValue;

                _service.RemoveEnrollment(studentId, courseId);
                LoadData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
    }
}