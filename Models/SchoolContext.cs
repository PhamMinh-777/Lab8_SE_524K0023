using Microsoft.EntityFrameworkCore;
namespace SchoolAppCoreRazor.Models;
public class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options) {
 public DbSet<Department> Departments => Set<Department>(); public DbSet<Instructor> Instructors => Set<Instructor>(); public DbSet<Course> Courses => Set<Course>(); public DbSet<Student> Students => Set<Student>(); public DbSet<Enrollment> Enrollments => Set<Enrollment>();
 protected override void OnModelCreating(ModelBuilder modelBuilder) { base.OnModelCreating(modelBuilder); modelBuilder.Entity<Course>().HasOne(c=>c.Department).WithMany(d=>d.Courses).HasForeignKey(c=>c.DepartmentID).OnDelete(DeleteBehavior.Restrict); modelBuilder.Entity<Enrollment>().HasOne(e=>e.Course).WithMany(c=>c.Enrollments).HasForeignKey(e=>e.CourseID).OnDelete(DeleteBehavior.Restrict); modelBuilder.Entity<Enrollment>().HasOne(e=>e.Student).WithMany(s=>s.Enrollments).HasForeignKey(e=>e.StudentID).OnDelete(DeleteBehavior.Restrict); }
}
