using Microsoft.EntityFrameworkCore;
using MVC_Day02.Data.DbContexts;
using MVC_Day02.Models;

namespace MVC_Day02.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly DigitalDbContext context;

        public CourseRepository(DigitalDbContext context)
        {
            this.context = context;
        }

        public List<Course> GetAll()
        {
            return context.Courses
                .Include(c => c.Department)
                .ToList();
        }

        public Course GetById(int id)
        {
            return context.Courses
                .Include(c => c.Department)
                .FirstOrDefault(c => c.Id == id);
        }

        public void Add(Course course)
        {
            context.Courses.Add(course);
            context.SaveChanges();
        }
    }
}
