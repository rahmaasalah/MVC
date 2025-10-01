using Microsoft.EntityFrameworkCore;
using Taskonemvc.Models;

namespace Taskonemvc.Context
{
    public class MVCOneDBContext : DbContext
    {
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Instrucror> Instrucrors { get; set; }
        public virtual DbSet<Course> Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=firsttask;Integrated Security=True;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>(sc =>
            {
                sc.HasKey(s=> new {s.stdID, s.crsID });
            });
            modelBuilder.Entity<InstructorCourse>(ic =>
            {
                ic.HasKey(i => new { i.InsID, i.CrsID });
            });        {
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.students) 
                .HasForeignKey(s => s.DeptId);
        }
            base.OnModelCreating(modelBuilder);
        }
    }
}
