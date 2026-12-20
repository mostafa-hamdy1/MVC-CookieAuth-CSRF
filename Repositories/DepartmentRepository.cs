using Microsoft.EntityFrameworkCore;
using MVC_Day02.Data.DbContexts;
using MVC_Day02.Models;

namespace MVC_Day02.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly DigitalDbContext context;

        public DepartmentRepository(DigitalDbContext context)
        {
            this.context = context;
        }

        public List<Department> GetAll()
        {
            return context.Departments.Include(d => d.Students).ToList();
        }

        public Department GetById(int id)
        {
            return context.Departments
                .Include(d => d.Students)
                .FirstOrDefault(d => d.Id == id);
        }

        public void Add(Department dept)
        {
            context.Departments.Add(dept);
            context.SaveChanges();
        }
    }
}
