using Microsoft.EntityFrameworkCore;
using MVC_Day02.Data.Configurations;
using MVC_Day02.Models;

namespace MVC_Day02.Data.DbContexts
{
    public class DigitalDbContext : DbContext
    {
        public DigitalDbContext(DbContextOptions<DigitalDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StuCrsRes> StuCrsReses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new DepartmentConfigurations());
            modelBuilder.ApplyConfiguration(new TeacherConfigurations());
            modelBuilder.ApplyConfiguration(new CourseConfigurations());
            modelBuilder.ApplyConfiguration(new StudentConfigurations());
            modelBuilder.ApplyConfiguration(new StuCrsResConfigurations());
        }
    }
}
