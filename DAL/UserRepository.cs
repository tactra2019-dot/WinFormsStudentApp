using System.Linq;

namespace DAL
{
    public class UserRepository
    {
        private readonly SchoolDbContext _context;

        public UserRepository()
        {
            _context = new SchoolDbContext();
        }

        public bool CheckLogin(string username, string password)
        {
            return _context.Users.Any(u => u.Username == username && u.Password == password);
        }
    }
}