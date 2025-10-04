using System.ComponentModel.DataAnnotations.Schema;
using Taskonemvc.Models;

namespace Taskonemvc.ViewModel
{
    public class StudentwithdeptlistVM
    {
        public int SSN { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string? Image { get; set; }
        public int DeptId { get; set; }
        public Department Department { get; set; }
        public List<Department> DeptList { get; set; }
    }
}
