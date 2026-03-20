using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class CustomerService
    {
        private readonly CustomerRepository _repo = new CustomerRepository();

        public List<Customer> GetAllCustomers()
        {
            return _repo.GetAll();
        }

        public void AddCustomer(Customer cus)
        {
            _repo.Add(cus);
        }
    }
}