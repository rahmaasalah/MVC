using System.ComponentModel.DataAnnotations;

namespace Taskonemvc.Models
{
    public class Course
    {
        [Key]
        public int Num { get; set; }
        public int Degree { get; set; }
        public int MinDegree { get; set; }
        public string Name { get; set; }
        public string Topic { get; set; }
        public virtual List<StudentCourse> StudentCourse { get; set; } = new List<StudentCourse>();
        public virtual List<InstructorCourse> InstructorCourse { get; set; } = new List<InstructorCourse>();
    }
}
