using BLL;
using DAL;
using System;
using System.Windows.Forms;

namespace LAB2_Homework
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerService _service = new CustomerService();

        public CustomerForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgvCustomers.DataSource = _service.GetAllCustomers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Customer cus = new Customer()
            {
                Name = txtName.Text,
                Email = txtEmail.Text
            };
            _service.AddCustomer(cus);
            LoadData(); // Tải lại bảng sau khi thêm
        }
    }
}