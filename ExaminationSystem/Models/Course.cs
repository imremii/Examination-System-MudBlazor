using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Models
{
    [PrimaryKey("Crs_Id")]
    public class Course
    {
        public Guid Crs_Id { get; set; }

        [Required(ErrorMessage = "Course name can't be empty.")]
        [MinLength(2, ErrorMessage = "Course name must be at least 2 characters")]
        public string Crs_Name { get; set; } = string.Empty;
        public string Crs_Description { get; set;} = string.Empty;

        public ICollection<StudentCourse> StudentCourses = new HashSet<StudentCourse>();
        public Guid? ExamId { get; set; }
        public Exam? Exam { get; set; } = null!;
        public Guid InstructorId { get; set; }
        public Instructor? Instructor { get; set; } = null!;


    }
}
