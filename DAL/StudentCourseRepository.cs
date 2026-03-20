using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class StudentCourseRepository
    {
        private readonly SchoolDbContext _context = new SchoolDbContext();

        public List<StudentCourse> GetByCourse(int courseId)
        {
            return _context.StudentCourses.Where(x => x.CourseID == courseId).ToList();
        }

        public void Add(StudentCourse sc)
        {
            _context.StudentCourses.Add(sc);
            _context.SaveChanges();
        }

        public void Delete(int studentId, int courseId)
        {
            var item = _context.StudentCourses.FirstOrDefault(x => x.StudentID == studentId && x.CourseID == courseId);
            if (item != null)
            {
                _context.StudentCourses.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}