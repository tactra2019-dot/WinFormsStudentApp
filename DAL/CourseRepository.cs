using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class CourseRepository
    {
        private readonly SchoolDbContext _context = new SchoolDbContext();

        public List<Course> GetAll() => _context.Courses.ToList();

        public void Add(Course c)
        {
            _context.Courses.Add(c);
            _context.SaveChanges();
        }

        public void Update(Course c)
        {
            var existing = _context.Courses.Find(c.CourseID);
            if (existing != null)
            {
                existing.CourseName = c.CourseName;
                // Update các trường khác nếu có
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var existing = _context.Courses.Find(id);
            if (existing != null)
            {
                _context.Courses.Remove(existing);
                _context.SaveChanges();
            }
        }
    }
}