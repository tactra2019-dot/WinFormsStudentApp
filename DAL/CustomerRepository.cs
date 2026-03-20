using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class CustomerRepository
    {
        private readonly SchoolDbContext _context;
        public CustomerRepository() { _context = new SchoolDbContext(); }

        public List<Customer> GetAll()
        {
            return _context.Customers.ToList();
        }

        public void Add(Customer cus)
        {
            _context.Customers.Add(cus);
            _context.SaveChanges();
        }
    }
}