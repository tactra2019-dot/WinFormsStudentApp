using System;
using System.Windows.Forms;
using BLL; 
using DAL; 

namespace LAB2_Homework
{
    public partial class InstructorsForm : Form
    {
        private readonly InstructorService _service = new InstructorService();

        public InstructorsForm()
        {
            InitializeComponent();
        }

        private void InstructorsForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridView1.DataSource = _service.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Instructor newInstructor = new Instructor()
            {
                InstructorName = "New Instructor Name", 
                DepartmentID = 1 
            };

            _service.Add(newInstructor);
            MessageBox.Show("Added successfully!");
            LoadData(); 
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["InstructorID"].Value);

                Instructor updatedInstructor = new Instructor()
                {
                    InstructorID = id, 
                    InstructorName = "Updated Name", 
                    DepartmentID = 1 
                };

                _service.Update(updatedInstructor);
                MessageBox.Show("Updated successfully!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Please select an instructor to update.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["InstructorID"].Value);

                    _service.Delete(id);

                    MessageBox.Show("Deleted successfully!");
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Please select an instructor to delete.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}