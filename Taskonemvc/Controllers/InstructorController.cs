using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Context;
using Taskonemvc.Models;
using Taskonemvc.ViewModel;
using Microsoft.AspNetCore.Http;

namespace Taskonemvc.Controllers
{
    public class InstructorController : Controller
    {
        //MVCOneDBContext db = new MVCOneDBContext();

        private readonly MVCOneDBContext db; 
        private readonly ILogger<InstructorController> _logger;
        public InstructorController(MVCOneDBContext context, ILogger<InstructorController> logger)
        {
            this.db = context;
            _logger = logger;
        }
        public IActionResult getAll()
        {
            var inst = db.Instrucrors.Include(i => i.Department).ToList();
            return View("Index", inst);
        }
        public IActionResult getById(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var inst = db.Instrucrors.Include(i => i.Department).FirstOrDefault(i => i.SSN == id);
            return View("GetByID", inst);
        }
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var inst = db.Instrucrors.Include(i => i.Department).FirstOrDefault(i => i.SSN == id);
            var dept = db.Departments.FirstOrDefault(d => d.Id == inst.DeptId);

            InstructorDetailsVM instvm = new InstructorDetailsVM();
            instvm.InsSSN = inst.SSN;
            instvm.InsName = inst.Name;
            instvm.InsAge = inst.Age;
            instvm.InsSalary = inst.Salary;
            instvm.InsAddress = inst.Address;
            instvm.InsDegree = inst.Degree;
            instvm.DepartId = inst.DeptId;
            instvm.DepartmentName = dept?.Name ?? "N/A";

            return View(instvm);
        }
        public IActionResult Add()
        {
            var dept = db.Departments.ToList();
            ViewBag.DepartmentList = new SelectList(dept, "Id", "Name");
            return View();
        }
        [HttpPost]
        public IActionResult Addnew(Instrucror i)
        {
            if (i.Name != null)
            {
                db.Instrucrors.Add(i);
                db.SaveChanges();
                _logger.LogInformation("Instructor with SSN {SSN} and Name {Name} has been successfully added.", i.SSN, i.Name);
                TempData["SuccessMessage"] = $"Instructor {i.Name} has been added!";
                return RedirectToAction(nameof(getAll));
            }
            _logger.LogWarning("Attempted to add a new instructor but Name was missing or invalid. Model state invalid.");
            var dept = db.Departments.ToList();
            ViewBag.DepartmentList = new SelectList(dept, "Id", "Name");
            return View("Add", i);
        }
        public IActionResult Edit(int? id)
        {
            var ins = db.Instrucrors.FirstOrDefault(i => i.SSN == id);
            List<Department> dept = db.Departments.ToList();
            InstructorEditVM insvm = new InstructorEditVM();

            insvm.InsSSN = ins.SSN;
            insvm.InsName = ins.Name;
            insvm.InsAge = ins.Age;
            insvm.InsSalary = ins.Salary;
            insvm.InsAddress = ins.Address;
            insvm.InsDegree = ins.Degree;
            insvm.DepartmentId = ins.DeptId;
            insvm.DeptList = dept;
            return View(insvm);
        }
        public IActionResult EditSave(InstructorEditVM insvm)
        {
            var ins = db.Instrucrors.FirstOrDefault(d => d.SSN == insvm.InsSSN);

            if (ins != null)
            {
                ins.Name = insvm.InsName;
                ins.Age = insvm.InsAge;
                ins.Address = insvm.InsAddress;
                ins.Salary = insvm.InsSalary;
                ins.Degree = insvm.InsDegree;
                ins.DeptId = insvm.DepartmentId;

                db.SaveChanges();

                return RedirectToAction(nameof(getAll));
            }
            return NotFound();
        }
        public IActionResult Delete(int id)
        {
            var ins = db.Instrucrors.FirstOrDefault(i => i.SSN == id);
            if (ins == null)
            {
                return NotFound();
            }
            return View(ins); 
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var ins = db.Instrucrors.FirstOrDefault(i => i.SSN == id);

            if (ins != null)
            {
                db.Instrucrors.Remove(ins);
                db.SaveChanges();
                return RedirectToAction(nameof(getAll));
            }
            return NotFound();
        }

        public IActionResult SetUserPreference(string username)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(30),
                IsEssential = true
            };

            Response.Cookies.Append("LastUserName", username, options);

            return Content($"Cookie Was Saved Successfully: {username}");
        }

        public IActionResult GetPreference()
        {
            string lastUser = Request.Cookies["LastUserName"];

            if (string.IsNullOrEmpty(lastUser))
            {
                return Content("There is no saved name");
            }

            return Content($"Welcome! The last saved name is: {lastUser}");
        }


        public IActionResult SetSessionData()
        {
            HttpContext.Session.SetString("ManagerName", "Dr. Ahmed");
            return Content("Manager name has been saved in session.");
        }

        public IActionResult GetSessionData()
        {
            string manager = HttpContext.Session.GetString("ManagerName");

            if (string.IsNullOrEmpty(manager))
            {
                return Content("Manager name couldn't be found in session.");
            }

            return Content($"The Manager is: {manager}");
        }
    }
}