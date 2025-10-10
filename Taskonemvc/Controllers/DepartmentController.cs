using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Context;
using Taskonemvc.Filters;
using Taskonemvc.Models;
using Taskonemvc.ViewModel;

namespace Taskonemvc.Controllers
{
    public class DepartmentController : Controller
    {
        //MVCOneDBContext db = new MVCOneDBContext();
        private readonly MVCOneDBContext db;

        public DepartmentController(MVCOneDBContext context)
        {
            this.db = context;
        }
        public IActionResult DeaiwithVM(int id)
        {
            var dept = db.Departments.Include(e=> e.students).Include(i=> i.Instrucrors).FirstOrDefault(d => d.Id == id);
            DepInfoVM depInfo = new DepInfoVM();
            depInfo.Name = dept.Name;
            depInfo.Manager = dept.Manager;
            depInfo.StudentCount = dept.students.Count;
            depInfo.InstructorCount = dept.Instrucrors.Count;
            depInfo.InsNames = dept.Instrucrors.Select(i=> i.Name).ToList();
            depInfo.StdNames = dept.students.Select(s=> s.Name).ToList();
            return View(depInfo);
        }
        public IActionResult GetAll()
        {
            var depts = db.Departments.Include(e => e.students).Include(i => i.Instrucrors).ToList();
            return View("Index", depts);
        }

        public IActionResult GetbyID(int? id)
        {
            var dep = db.Departments.FirstOrDefault(d=> d.Id == id);
            return View("GetbyID", dep);
        }
        [HttpGet]
        [AddFooterFilter]
        public IActionResult Add()
        {
            return View("Add");
        }
        [HttpPost]
        public IActionResult SaveNew(Department dep)
        {
            if (dep.Name != null)
            {
                db.Departments.Add(dep);
                db.SaveChanges();
                return RedirectToAction(nameof(GetAll));
            }
            else
            {
                return View("Add", dep);
            }
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if(id==null || id == 0)
            {
                return NotFound();
            }
            var dep = db.Departments.FirstOrDefault(d => d.Id == id);
            if(dep == null)
            {
                return NotFound();
            }
            return View("Edit", dep);
        }
        [HttpPost]
        public IActionResult EditSave(Department d) 
        {
            if (d.Id == 0)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                Department dep = db.Departments.FirstOrDefault(e => e.Id == d.Id);

                if (dep == null)
                {
                    return NotFound(); 
                }
                dep.Name = d.Name;
                dep.Manager = d.Manager;
                db.SaveChanges();
                return RedirectToAction(nameof(GetAll));
            }

            return View("Edit", d);
        }
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var dep = db.Departments.FirstOrDefault(d => d.Id == id);

            if (dep == null)
            {
                return NotFound();
            }
            return View("Delete", dep);
        }

        [HttpPost]
        [ActionName("Delete")] 
        public IActionResult DeleteConfirmed(int id)
        {
            var dep = db.Departments.FirstOrDefault(d => d.Id == id);

            if (dep == null)
            {
                return NotFound();
            }

            db.Departments.Remove(dep);

            db.SaveChanges();

            return RedirectToAction(nameof(GetAll));
        }

        [HttpGet]
        public IActionResult Add2()
        {
            return View("Add2");
        }

        [HttpPost]
        [CheckDepartmentLocationFilter]
        public IActionResult Add2(Department dep)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Departments.Add(dep);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = $"Department has been added {dep.Name} successfully!";
                    return RedirectToAction(nameof(GetAll));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving the department.");
                }
            }
            return View("Add2", dep);
        }
    }
}
