using MVC_Day02.Models;

namespace MVC_Day02.Repositories
{
    public interface IDepartmentRepository
    {
        List<Department> GetAll();
        Department GetById(int id);
        void Add(Department dept);
    }
}
