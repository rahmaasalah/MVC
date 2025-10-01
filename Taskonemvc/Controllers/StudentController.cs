using Microsoft.AspNetCore.Mvc;
using Taskonemvc.Context;
using Taskonemvc.Models;

namespace Taskonemvc.Controllers
{
    public class StudentController : Controller
    {
        MVCOneDBContext db = new MVCOneDBContext();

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
        public IActionResult Addnew(Student s)
        {
            if (s.Name != null)
            {
                db.Students.Add(s);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View("Add", s);
            }
        }
        public IActionResult Index()
        {
            var stds = db.Students.ToList();
            return View("index", stds);
        }
    }
}
