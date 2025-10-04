using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Context;

namespace Taskonemvc.Controllers
{
    public class InstructorController : Controller
    {
        MVCOneDBContext db = new MVCOneDBContext();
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
    }
}
