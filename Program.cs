using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using MVC_Day02.Data.DbContexts;
using MVC_Day02.Repositories;

namespace MVC_Day02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Protect unsafe HTTP methods globally against cross-site request forgery.
            builder.Services.AddControllersWithViews(options =>
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
            // Configure cookie authentication as the application's authentication scheme.
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    // Redirect unauthenticated users to the public login page.
                    options.LoginPath = "/Account/Login";
                    // Redirect authenticated users without permission to the login page.
                    options.AccessDeniedPath = "/Account/Login";
                    // Expire non-persistent authentication cookies after thirty minutes.
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                });
            builder.Services.AddDbContext<DigitalDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");
            app.UseStaticFiles();

            app.UseRouting();

            // Populate HttpContext.User from the authentication cookie before authorization runs.
            app.UseAuthentication();
            // Enforce [Authorize] on protected controllers and actions.
            app.UseAuthorization();

            // Handles /students and displays all students.
            app.MapControllerRoute(
                name: "students-list",
                pattern: "students",
                defaults: new { controller = "Student", action = "ShowAll" });

            // Handles /students/5 and displays one student.
            app.MapControllerRoute(
                name: "student-details",
                pattern: "students/{id:int}",
                defaults: new { controller = "Student", action = "ShowDetails" });

            // Handles /departments and displays all departments.
            app.MapControllerRoute(
                name: "departments-list",
                pattern: "departments",
                defaults: new { controller = "Department", action = "ShowAll" });

            // Handles /departments/5 and displays one department.
            app.MapControllerRoute(
                name: "department-details",
                pattern: "departments/{id:int}",
                defaults: new { controller = "Department", action = "ShowDetails" });

            // Handles /courses and displays all courses.
            app.MapControllerRoute(
                name: "courses-list",
                pattern: "courses",
                defaults: new { controller = "Course", action = "ShowAll" });

            // Handles /courses/5 and displays one course.
            app.MapControllerRoute(
                name: "course-details",
                pattern: "courses/{id:int}",
                defaults: new { controller = "Course", action = "ShowDetails" });

            // Handles /courses and /courses/5 with an optional integer id.
            app.MapControllerRoute(
                name: "courses-optional-id",
                pattern: "courses/{id:int?}",
                defaults: new { controller = "Course", action = "ShowDetails" });

            // Handles /result/5/3 and displays a student's result for a course.
            app.MapControllerRoute(
                name: "student-course-result",
                pattern: "result/{studentId:int}/{courseId:int}",
                defaults: new { controller = "Student", action = "StudentCourseResult" });

            // Handles conventional controller/action URLs with an optional id.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=ShowAll}/{id?}");

            app.Run();
        }
    }
}
