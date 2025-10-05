using System.ComponentModel.DataAnnotations.Schema;
using Taskonemvc.Models;

namespace Taskonemvc.ViewModel
{
    public class InstructorEditVM
    {
        public int InsSSN { get; set; }
        public string InsName { get; set; }
        public int InsAge { get; set; }
        public int InsSalary { get; set; }
        public string InsAddress { get; set; }
        public string InsDegree { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public List<Department> DeptList { get; set; }
    }
}
