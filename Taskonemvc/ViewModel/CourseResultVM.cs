namespace Taskonemvc.ViewModel
{
    public class CourseResultVM
    {
        public string CourseName { get; set; }
        public int StudentDegree { get; set; }
        public int MinDegree { get; set; }
        public bool IsPassed => StudentDegree >= MinDegree;
    }
}
