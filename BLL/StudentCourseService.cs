using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class StudentCourseService
    {
        private readonly StudentCourseRepository _repo = new StudentCourseRepository();
        private readonly CourseRepository _courseRepo = new CourseRepository();

        public List<Course> GetAllCourses() => _courseRepo.GetAll();

        public List<StudentCourse> GetEnrollmentsByCourse(int courseId)
        {
            return _repo.GetByCourse(courseId);
        }

        public void AddEnrollment(int studentId, int courseId)
        {
            _repo.Add(new StudentCourse { StudentID = studentId, CourseID = courseId });
        }

        public void RemoveEnrollment(int studentId, int courseId)
        {
            _repo.Delete(studentId, courseId);
        }
    }
}