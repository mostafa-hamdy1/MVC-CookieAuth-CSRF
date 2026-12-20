using MVC_Day02.Models;

namespace MVC_Day02.Repositories
{
    public interface ICourseRepository
    {
        List<Course> GetAll();
        Course GetById(int id);
        void Add(Course course);
    }
}
