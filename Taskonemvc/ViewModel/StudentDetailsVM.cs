using Taskonemvc.Models;

namespace Taskonemvc.ViewModel
{
    public class StudentDetailsVM
    {
        public int StudentSSN { get; set; }
        public string StudentName { get; set; }
        public int StudentAge { get; set; }
        public string Address { get; set; }
        public string? Image {  get; set; }
        public int StudentDepartment { get; set; }
        public List<Department> Departmentlist {  get; set; }
        public string DepartmentName { get; set; }
        public List<CourseResultVM> CoursesResults { get; set; } = new List<CourseResultVM>();

    }
}
