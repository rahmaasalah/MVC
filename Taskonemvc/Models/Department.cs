namespace Taskonemvc.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Manager { get; set; }
        public List<Student> students { get; set; } = new List<Student>();
        public List<Instrucror> Instrucrors { get; set; } = new List<Instrucror>();
        public string Location { get; set; }
    }
}
