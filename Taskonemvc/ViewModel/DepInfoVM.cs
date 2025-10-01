namespace Taskonemvc.ViewModel
{
    public class DepInfoVM
    {
        public string Name { get; set; }
        public string Manager { get; set; }
        public int StudentCount { get; set; }
        public int InstructorCount { get; set; }
        public List<string> StdNames { get; set; } = new List<string>();
        public List<string> InsNames { get; set; } = new List<string>();
    }
}
