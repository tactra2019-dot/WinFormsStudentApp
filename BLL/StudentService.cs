using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repo = new StudentRepository();

        public List<Student> GetAllStudents()
        {
            return _repo.GetAll();
        }

        public void AddStudent(Student s)
        {
            _repo.Add(s);
        }

        public void UpdateStudent(Student s)
        {
            _repo.Update(s);
        }

        public void DeleteStudent(int id)
        {
            _repo.Delete(id);
        }
    }
}