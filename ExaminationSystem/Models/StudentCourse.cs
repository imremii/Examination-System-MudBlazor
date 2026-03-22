
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Models
{
    [PrimaryKey("CourseId", "StudentId")]
    public class StudentCourse
    {
        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public decimal? Grade { get; set; }
    }
}
