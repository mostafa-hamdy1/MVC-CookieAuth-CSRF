using MVC_Day02.Models;

namespace MVC_Day02.Repositories
{
    public interface IStudentRepository
    {
        List<Student> GetAll();
        List<Student> GetByDepartment(int departmentId);
        Student GetById(int id);
        List<Department> GetAllDepartments();
        void Add(Student student);
        void Update(Student student);
        void Delete(int id);
    }
}
