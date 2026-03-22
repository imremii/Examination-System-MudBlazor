using ExaminationSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Models
{
    [PrimaryKey("Std_Id")]
    public class Student
    {
        public Guid Std_Id { get; set; }

        [Required(ErrorMessage = "Student name can't be empty.")]
        public string Std_Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Std_Phone { get; set; } = string.Empty;

        public ICollection<StudentCourse> StudentCourses = new HashSet<StudentCourse>();

        [ForeignKey(nameof(ApplicationUser))]
        public string ApplicationUserId { get; set; } = default!;
        public ApplicationUser ApplicationUser { get; set; } = null!;
    }
}
