using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class StudentRepository
    {
        private readonly SchoolDbContext _context;
        public StudentRepository() { _context = new SchoolDbContext(); }

        public List<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        public void Add(Student s)
        {
            _context.Students.Add(s);
            _context.SaveChanges();
        }

        public void Update(Student s)
        {
            var existing = _context.Students.Find(s.StudentID);
            if (existing != null)
            {
                existing.StudentName = s.StudentName;
                existing.DateOfBirth = s.DateOfBirth;
                existing.City = s.City;
                existing.Age = s.Age;
                existing.YearOfEnroll = s.YearOfEnroll;
                existing.Major = s.Major;
                existing.GPA = s.GPA;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var existing = _context.Students.Find(id);
            if (existing != null)
            {
                _context.Students.Remove(existing);
                _context.SaveChanges();
            }
        }
    }
}