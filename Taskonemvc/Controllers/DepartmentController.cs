using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Context;
using Taskonemvc.ViewModel;

namespace Taskonemvc.Controllers
{
    public class DepartmentController : Controller
    {
        MVCOneDBContext db = new MVCOneDBContext();
        public IActionResult DeaiwithVM(int id)
        {
            var dept = db.Departments.Include(e=> e.students).FirstOrDefault(d => d.Id == id);
            DepInfoVM depInfo = new DepInfoVM();
            depInfo.Name = dept.Name;
            depInfo.Manager = dept.Manager;
            depInfo.StudentCount = dept.students.Count;
            //depInfo.InstructorCount = dept.Instrucrors.Count;
            //depInfo.InsNames = dept.Instrucrors.Select(i=> i.Name).ToList();
            depInfo.StdNames = dept.students.Select(s=> s.Name).ToList();
            return View(depInfo);
        }
    }
}
