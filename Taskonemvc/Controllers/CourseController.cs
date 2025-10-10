using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Context;
using Taskonemvc.Models;

namespace Taskonemvc.Controllers
{
    public class CourseController : Controller
    {
        //MVCOneDBContext db = new MVCOneDBContext();
        private readonly MVCOneDBContext db;

        public CourseController(MVCOneDBContext context)
        {
            this.db = context;
        }

        public IActionResult Index()
        {
            var courses = db.Courses.ToList();
            return View(courses);
        }
        public IActionResult Create()
        {
            return View(new Course());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course)
        {
            if (course.MinDegree >= course.Degree)
            {
                ModelState.AddModelError("MinDegree", "MinDegree must be less than Degree");
            }
            var nameExists = db.Courses.Any(c => c.Name == course.Name);

            if (nameExists)
            {
                ModelState.AddModelError("Name", "Name must be Unique");
            }
            if (ModelState.IsValid)
            {
                db.Add(course);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var course = db.Courses.Find(id);
            if (course == null) return NotFound();

            return View(course);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Course course)
        {
            if (id != course.Num) return NotFound();
            if (course.MinDegree >= course.Degree)
            {
                ModelState.AddModelError("MinDegree", "MinDegree must be less than Degree");
            }
            var nameExists = db.Courses.Any(c => c.Name == course.Name && c.Num != id);

            if (nameExists)
            {
                ModelState.AddModelError("Name", "Name must be Unique");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    db.Update(course);
                    db.SaveChanges();
                }
                catch (Exception)
                {
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var course = db.Courses.FirstOrDefault(m => m.Num == id);
            if (course == null) return NotFound();
            return View(course);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = db.Courses.Find(id);
            if (course != null)
            {
                db.Courses.Remove(course);
            }
            db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
