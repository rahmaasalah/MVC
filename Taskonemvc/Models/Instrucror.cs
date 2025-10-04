using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Taskonemvc.Models
{
    public class Instrucror
    {
        [Key]
        public int SSN { get; set; }
        public string Name { get; set; }
        public int  Age { get; set; }
        public int Salary { get; set; }
        public string Address { get; set; }
        public string Degree { get; set; }
        public int DeptId { get; set; }
        [ForeignKey(nameof(DeptId))]
        public Department Department { get; set; }
        public virtual List<InstructorCourse> InstructorCourse { get; set; } = new List<InstructorCourse>();

    }
}
