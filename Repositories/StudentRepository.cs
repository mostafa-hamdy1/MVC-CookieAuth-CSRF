using Microsoft.EntityFrameworkCore;
using MVC_Day02.Data.DbContexts;
using MVC_Day02.Models;

namespace MVC_Day02.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DigitalDbContext context;

        public StudentRepository(DigitalDbContext context)
        {
            this.context = context;
        }

        public List<Student> GetAll()
        {
            return context.Students
                .Include(s => s.Department)
                .Include(s => s.StuCrsReses)
                .ThenInclude(scr => scr.Course)
                .ToList();
        }

        public List<Student> GetByDepartment(int departmentId)
        {
            return context.Students
                .Where(s => s.DepartmentId == departmentId)
                .Include(s => s.Department)
                .Include(s => s.StuCrsReses)
                .ThenInclude(scr => scr.Course)
                .ToList();
        }

        public Student GetById(int id)
        {
            return context.Students
                .Include(s => s.Department)
                .Include(s => s.StuCrsReses)
                .ThenInclude(scr => scr.Course)
                .FirstOrDefault(s => s.Id == id);
        }

        public List<Department> GetAllDepartments()
        {
            return context.Departments.ToList();
        }

        public void Add(Student student)
        {
            context.Students.Add(student);
            context.SaveChanges();
        }

        public void Update(Student student)
        {
            context.Students.Update(student);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            var student = GetById(id);
            if (student != null)
            {
                context.Students.Remove(student);
                context.SaveChanges();
            }
        }
    }
}
