using System.Data.Entity;

namespace DAL
{
    public class SchoolDbContext : DbContext
    {
        // Dùng chung tên chuỗi kết nối "SchoolDBConnectionString" trong App.config cũ của bạn
        public SchoolDbContext() : base("name=SchoolDBConnectionString") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
    }
}
