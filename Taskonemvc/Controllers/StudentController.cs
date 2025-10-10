using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Context;
using Taskonemvc.Models;
using Taskonemvc.ViewModel;
using Taskonemvc.Filters;

namespace Taskonemvc.Controllers
{
    public class StudentController : Controller
    {
        //MVCOneDBContext db = new MVCOneDBContext();

        private readonly MVCOneDBContext db;

        public StudentController(MVCOneDBContext context)
        {
            this.db = context;
        }

        [CheckUserFilter]
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var std = db.Students.Include(s=> s.Department).FirstOrDefault(s=> s.SSN ==  id);
            if (std == null) return NotFound();
            var dept = db.Departments.FirstOrDefault(d => d.Id == std.DeptId);
            var studentCourses = db.StudentCourses.Where(sc => sc.stdID == id).Include(sc => sc.course).ToList();

            StudentDetailsVM stdvm = new StudentDetailsVM();
            stdvm.StudentSSN = std.SSN;
            stdvm.StudentName = std.Name;
            stdvm.StudentAge = std.Age;
            stdvm.Address = std.Address;
            if (!string.IsNullOrEmpty(std.Image))
            {
                stdvm.Image = "/images/" + std.Image;
            }
            else
            {
                stdvm.Image = null;
            }
            stdvm.StudentDepartment = std.DeptId;
            stdvm.DepartmentName = dept?.Name ?? "N/A";

            foreach (var sc in studentCourses)
            {
                stdvm.CoursesResults.Add(new CourseResultVM
                {
                    CourseName = sc.course.Name,
                    StudentDegree = sc.grade,
                    MinDegree = sc.course.MinDegree
                });
            }
            return View(stdvm);
        }
        public IActionResult getAll()
        {
            var stds = db.Students.ToList();
            return View("index", stds);
        }

        public IActionResult getById(int ssn)
        {
            var std = db.Students.FirstOrDefault(d=> d.SSN == ssn);
            return View("getbyid",std);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Addnew(Student s)
        {
            if (s.Name != null)
            {
                db.Students.Add(s);
                db.SaveChanges();
                return RedirectToAction(nameof(getAll));
            }
            else
            {
                return View("Add", s);
            }
        }
        public IActionResult Edit(int id)
        {
            var std = db.Students.FirstOrDefault(s=> s.SSN == id);
            List<Department> DepartmentList = db.Departments.ToList();
            StudentwithdeptlistVM svm = new StudentwithdeptlistVM();
            svm.SSN = std.SSN;
            svm.Name = std.Name;
            svm.Address = std.Address;
            svm.Age = std.Age;
            svm.Image = std.Image;
            svm.DeptId = std.DeptId;
            svm.DeptList = DepartmentList;

            return View("EditSave", svm);
        }
        public IActionResult EditSave(StudentwithdeptlistVM svm)
        {
            if (svm.Name != null)
            {
                Student stud = db.Students.FirstOrDefault(s => s.SSN == svm.SSN);

                if (stud != null)
                {
                    stud.Name = svm.Name;
                    stud.Age = svm.Age;
                    stud.Address = svm.Address;
                    stud.Image = svm.Image;
                    stud.DeptId = svm.DeptId;
                    db.SaveChanges();
                    return RedirectToAction(nameof(getAll));
                }
                else
                {
                    return NotFound();
                }
            }
            return View("Edit", svm);
        }
        public IActionResult Delete(int id)
        {
            var std = db.Students.FirstOrDefault(s => s.SSN == id);

            if (std == null)
            {
                return NotFound();
            }
            return View(std);
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var std = db.Students.FirstOrDefault(s => s.SSN == id);

            if (std != null)
            {
                db.Students.Remove(std);
                db.SaveChanges();
                return RedirectToAction(nameof(getAll));
            }

            return NotFound();
        }
    }
}
