using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class InstructorRepository
    {
        private readonly SchoolDbContext _context = new SchoolDbContext();

        public List<Instructor> GetAll() => _context.Instructors.ToList();

        public void Add(Instructor i)
        {
            _context.Instructors.Add(i);
            _context.SaveChanges();
        }

        public void Update(Instructor c)
        {
            var existing = _context.Instructors.Find(c.InstructorID);
            if (existing != null)
            {
                existing.InstructorName = c.InstructorName;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var existing = _context.Instructors.Find(id);
            if (existing != null)
            {
                _context.Instructors.Remove(existing);
                _context.SaveChanges();
            }
        }
    }
}