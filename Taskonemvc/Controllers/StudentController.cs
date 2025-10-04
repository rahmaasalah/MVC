using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Context;
using Taskonemvc.Models;
using Taskonemvc.ViewModel;

namespace Taskonemvc.Controllers
{
    public class StudentController : Controller
    {
        MVCOneDBContext db = new MVCOneDBContext();


        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var std = db.Students.Include(s=> s.Department).FirstOrDefault(s=> s.SSN ==  id);
            var dept = db.Departments.FirstOrDefault(d => d.Id == std.DeptId);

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
            svm.Name = std.Name;
            svm.Address = std.Address;
            svm.Age = std.Age;
            svm.Image = std.Image;
            svm.DeptId = std.DeptId;
            svm.DeptList = DepartmentList;

            return View("Edit", svm);
        }
        public IActionResult EditSave(Student s, int id)
        {
            if (s.Name != null)
            {
                Student stud = db.Students.FirstOrDefault(s=> s.SSN == id);
                if(stud != null)
                {
                    stud.Name = s.Name;
                    stud.Age = s.Age;
                    stud.Address = s.Address;
                    stud.Image = s.Image;
                    stud.DeptId = s.DeptId;
                    db.SaveChanges();
                }
                else
                {
                    return NotFound();
                }
            }
            return View("Edit", s);
        }
    }
}
