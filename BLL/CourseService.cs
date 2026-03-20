using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class CourseService
    {
        private readonly CourseRepository _repo = new CourseRepository();

        public List<Course> GetAllCourses() => _repo.GetAll();
        public void AddCourse(Course c) => _repo.Add(c);
        public void UpdateCourse(Course c) => _repo.Update(c);
        public void DeleteCourse(int id) => _repo.Delete(id);
    }
}