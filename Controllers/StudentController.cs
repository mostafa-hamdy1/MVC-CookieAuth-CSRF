using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Day02.Models;
using MVC_Day02.Repositories;
using MVC_Day02.ViewModels;

namespace MVC_Day02.Controllers
{
    // Require an authenticated cookie for all student operations.
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IStudentRepository studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        // 1. /Student/ShowAll
        public IActionResult ShowAll()
        {
            StudentListViewModel viewModel = new StudentListViewModel
            {
                Students = studentRepository.GetAll(),
                Departments = studentRepository.GetAllDepartments()
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult GetByDepartment(int departmentId)
        {
            var students = departmentId == 0
                ? studentRepository.GetAll()
                : studentRepository.GetByDepartment(departmentId);

            return PartialView("_StudentsTable", students);
        }
        // 2. /Student/ShowDetails?id=3
        public IActionResult ShowDetails(int id)
        {
            
            Student student = studentRepository.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View("ShowDetails", student);
        }
        // 1. Add - GET
        [HttpGet]
        public IActionResult Add()
        {
            StudentAddViewModel viewModel = new StudentAddViewModel();
            viewModel.Departments = studentRepository.GetAllDepartments() ?? new List<Department>();
            return View(viewModel);
        }
        // 2. Add - POST
        [HttpPost]
        // Protect the state-changing operation from cross-site request forgery.
        [ValidateAntiForgeryToken]
        public IActionResult Add(StudentAddViewModel viewModel)
        {

            if (ModelState.IsValid)
            {
                Student student = new Student
                {
                    Name = viewModel.Name,
                    Age = viewModel.Age,
                    DepartmentId = viewModel.DepartmentId.Value
                };

                studentRepository.Add(student);
                return RedirectToAction(nameof(ShowAll));
            }

            viewModel.Departments = studentRepository.GetAllDepartments();
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student student = studentRepository.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            StudentEditViewModel viewModel = new StudentEditViewModel
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                DepartmentId = student.DepartmentId,
                Departments = studentRepository.GetAllDepartments()
            };

            return View(viewModel);
        }
        // 2. Edit - POST 
        [HttpPost]
        // Protect the state-changing operation from cross-site request forgery.
        [ValidateAntiForgeryToken]
        public IActionResult Edit(StudentEditViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Student student = new Student
                {
                    Id = viewModel.Id,
                    Name = viewModel.Name,
                    Age = viewModel.Age,
                    DepartmentId = viewModel.DepartmentId.Value
                };

                studentRepository.Update(student);
                return RedirectToAction(nameof(ShowAll));
            }
            var errors = ModelState.Values.SelectMany(v => v.Errors);

            viewModel.Departments = studentRepository.GetAllDepartments() ?? new List<Department>();
            return View(viewModel);
        }

        [HttpPost]
        // Protect the destructive operation from cross-site request forgery.
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            studentRepository.Delete(id);

            return RedirectToAction(nameof(ShowAll));
        }
    }
}
