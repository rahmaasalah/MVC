//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;
//using Taskonemvc.Models;

//namespace Taskonemvc.Context
//{
//    public class MVCOneDBContext : IdentityDbContext
//    {
//        public MVCOneDBContext(DbContextOptions<MVCOneDBContext> options)
//            : base(options)
//        {
//        }
//        public MVCOneDBContext()
//        {
//        }

//        //public virtual DbSet<Student> Students { get; set; }
//        //public virtual DbSet<Department> Departments { get; set; }
//        //public virtual DbSet<Instrucror> Instrucrors { get; set; }
//        //public virtual DbSet<Course> Courses { get; set; }
//        //public DbSet<StudentCourse> StudentCourses { get; set; }
//        //public virtual DbSet<InstructorCourse> InstructorCourses { get; set; }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {

//            base.OnModelCreating(modelBuilder);

//            modelBuilder.Entity<StudentCourse>(sc =>
//            {
//                sc.HasKey(s => new { s.stdID, s.crsID });
//                sc.HasOne(sc => sc.student)
//                  .WithMany(s => s.StudentCourse)
//                  .HasForeignKey(sc => sc.stdID);

//                sc.HasOne(sc => sc.course)
//                  .WithMany(c => c.StudentCourse)
//                  .HasForeignKey(sc => sc.crsID);
//            });

//            modelBuilder.Entity<InstructorCourse>(ic =>
//            {
//                ic.HasKey(i => new { i.InsID, i.CrsID });
//                ic.HasOne(ic => ic.instrucror)
//                  .WithMany(i => i.InstructorCourse)
//                  .HasForeignKey(ic => ic.InsID);
//                ic.HasOne(ic => ic.course)
//                  .WithMany(c => c.InstructorCourse)
//                  .HasForeignKey(ic => ic.CrsID);
//            });

//            modelBuilder.Entity<Student>()
//                .HasOne(s => s.Department)
//                .WithMany(d => d.students)
//                .HasForeignKey(s => s.DeptId);

//            modelBuilder.Entity<Instrucror>()
//                .HasOne(i => i.Department)
//                .WithMany(d => d.Instrucrors)
//                .HasForeignKey(i => i.DeptId);
//        }
//    }
//}





using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Taskonemvc.Models;

namespace Taskonemvc.Context
{
    // يرث من IdentityDbContext لدمج جداول Identity
    public class MVCOneDBContext : IdentityDbContext
    {
        // 🚨 يجب إبقاء هذا المُنشئ فقط لدعم حقن التبعية (DI)
        public MVCOneDBContext(DbContextOptions<MVCOneDBContext> options)
            : base(options)
        {
        }

        // تم حذف المُنشئ الفارغ هنا لتجنب المشاكل مع Identity وحقن التبعية

        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Instrucror> Instrucrors { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public virtual DbSet<InstructorCourse> InstructorCourses { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // استدعاء الأساس (base) ضروري جداً لإعداد جداول Identity
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentCourse>(sc =>
            {
                sc.HasKey(s => new { s.stdID, s.crsID });
                sc.HasOne(sc => sc.student)
                  .WithMany(s => s.StudentCourse)
                  .HasForeignKey(sc => sc.stdID);

                sc.HasOne(sc => sc.course)
                  .WithMany(c => c.StudentCourse)
                  .HasForeignKey(sc => sc.crsID);
            });

            modelBuilder.Entity<InstructorCourse>(ic =>
            {
                ic.HasKey(i => new { i.InsID, i.CrsID });
                ic.HasOne(ic => ic.instrucror)
                  .WithMany(i => i.InstructorCourse)
                  .HasForeignKey(ic => ic.InsID);
                ic.HasOne(ic => ic.course)
                  .WithMany(c => c.InstructorCourse)
                  .HasForeignKey(ic => ic.CrsID);
            });

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.students)
                .HasForeignKey(s => s.DeptId);

            modelBuilder.Entity<Instrucror>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instrucrors)
                .HasForeignKey(i => i.DeptId);
        }
    }
}

