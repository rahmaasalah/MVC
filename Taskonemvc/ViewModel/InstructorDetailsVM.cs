using System.ComponentModel.DataAnnotations.Schema;
using Taskonemvc.Models;

namespace Taskonemvc.ViewModel
{
    public class InstructorDetailsVM
    {
        public int InsSSN { get; set; }
        public string InsName { get; set; }
        public int InsAge { get; set; }
        public int InsSalary { get; set; }
        public string InsAddress { get; set; }
        public string InsDegree { get; set; }
        public int DepartId { get; set; }
        public List<Department> Departmentlist { get; set; }
        public string DepartmentName { get; set; }
    }
}
