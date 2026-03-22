using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>()
               .HasOne(u => u.StudentProfile)
               .WithOne(s => s.ApplicationUser)
               .HasForeignKey<Student>(s => s.ApplicationUserId);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.InstructorProfile)
                .WithOne(i => i.ApplicationUser)
                .HasForeignKey<Instructor>(i => i.ApplicationUserId);

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId);

            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Course)
                .WithOne(c => c.Exam)
                .HasForeignKey<Exam>(e => e.CourseId);

            
            modelBuilder.Entity<Instructor>()
                .Property(i => i.Salary)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<StudentCourse>()
                .Property(sc => sc.Grade)
                .HasColumnType("decimal(5,2)");

            modelBuilder.Entity<Course>()
           .HasOne(c => c.Instructor)
           .WithMany(i => i.Courses)
           .HasForeignKey(c => c.InstructorId)
           .OnDelete(DeleteBehavior.NoAction);


            var instructorUserId = "Inst-01";
            var instructorRoleId = "InstructorRole-01";
            var studentRoleId = "StudentRole-01";

            
            var instructorPasswordHash = "AQAAAAIAAYagAAAAEGqVhd2ur1G4hpGkzaHj3kt5ifnQB7YdzARY+R9hm8YP6VORjC8cb1Opmp9J+IvN5A==";

            var instructor = new ApplicationUser
            {
                Id = instructorUserId,
                UserName = "reem0120@gmail.com",
                NormalizedUserName = "REEM0120@GMAIL.COM",
                Email = "reem0120@gmail.com",
                NormalizedEmail = "REEM0120@GMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = instructorPasswordHash,
                SecurityStamp = "22222222-2222-2222-2222-222222222222",
                ConcurrencyStamp = "33333333-3333-3333-3333-333333333333"
            };
            modelBuilder.Entity<ApplicationUser>().HasData(instructor);

            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = instructorRoleId,
                    Name = "Instructor",
                    NormalizedName = "INSTRUCTOR",
                    ConcurrencyStamp = "11111111-1111-1111-1111-111111111111"
                },
                new IdentityRole
                {
                    Id = studentRoleId,
                    Name = "Student",
                    NormalizedName = "STUDENT",
                    ConcurrencyStamp = "22222222-2222-2222-2222-222222222222"
                });

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                UserId = instructorUserId,
                RoleId = instructorRoleId
            });

            var instructorProfile = new Instructor
            {
                Ins_Id = new Guid("11111111-1111-1111-1111-111111111111"),
                Ins_Name = "Reem Rashad",
                Ins_Phone = "01202025847",
                Salary = 12000m, 
                ApplicationUserId = instructorUserId
            };
            modelBuilder.Entity<Instructor>().HasData(instructorProfile);
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
    }
}