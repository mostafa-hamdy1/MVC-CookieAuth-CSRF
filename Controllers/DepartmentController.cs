using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_Day02.Models;
using MVC_Day02.Repositories;
using MVC_Day02.ViewModels;

namespace MVC_Day02.Controllers
{
    // Require an authenticated cookie for all department operations.
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        // /Department/ShowAll
        public IActionResult ShowAll()
        {

            List<Department> DeptList = departmentRepository.GetAll();
            return View("ShowAll", DeptList); // Model : List<Department>
        }

        // /Department/ShowDetails?id=2
        public IActionResult ShowDetails(int id)
        {
            // 1- Resources
            Department dept = departmentRepository.GetById(id);
            if (dept == null) return NotFound();

            // 2- Destination (Manual Mapping : resource -> Destination)
            DeptWithStudentsViewModel DVM = new DeptWithStudentsViewModel();
            DVM.DeptName = dept.Name;
            DVM.State = dept.Students.Count > 50 ? "Main" : "Branch";
            DVM.StudentNames = dept.Students
                .Where(S => S.Age > 25)
                .Select(S => S.Name)
                .ToList();

            // 3- Send to FE (View) > ViewModel
            return View("ShowDetails", DVM); // ViewModel : DeptWithStudentsViewModel
        }

        // /Department/Add  (GET: show form)
        [HttpGet]
        public IActionResult Add()
        {
            return View("Add");
        }

        // /Department/Add  (POST: save)
        [HttpPost]
        // Protect the state-changing operation from cross-site request forgery.
        [ValidateAntiForgeryToken]
        public IActionResult Add(Department dept)
        {
            if (ModelState.IsValid)
            {
                departmentRepository.Add(dept);
                return RedirectToAction("ShowAll");
            }
            return View("Add", dept);
        }
    }
}