namespace Taskonemvc.Models
{
    public class InstructorCourse
    {
        public int InsID { get; set; }
        public int CrsID { get; set; }
        public int Hours { get; set; }
        public virtual Instrucror instrucror { get; set; }
        public virtual Course course { get; set; }
    }
}
