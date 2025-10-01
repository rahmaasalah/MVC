namespace Taskonemvc.Models
{
    public class StudentCourse
    {
        public int stdID { get; set; }
        public int crsID { get; set; }
        public int grade { get; set; }
        public virtual Student student { get; set; }
        public virtual Course course { get; set; }

    }
}
