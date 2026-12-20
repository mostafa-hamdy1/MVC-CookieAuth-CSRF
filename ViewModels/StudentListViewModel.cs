using MVC_Day02.Models;

namespace MVC_Day02.ViewModels
{
    public class StudentListViewModel
    {
        public List<Student> Students { get; set; } = new();
        public List<Department> Departments { get; set; } = new();
    }
}
