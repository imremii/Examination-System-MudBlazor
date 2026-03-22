using ExaminationSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Models
{
    [PrimaryKey("Ins_Id")]
    public class Instructor
    {
        public Guid Ins_Id { get; set; }

        [Required(ErrorMessage = "Instructor name can't be empty.")]
        public string Ins_Name { get; set; } = string.Empty;
        public string Ins_Phone { get; set; } = string.Empty;
        public decimal Salary { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();

        [ForeignKey(nameof(ApplicationUser))]
        public string ApplicationUserId { get; set; } = default!;
        public ApplicationUser ApplicationUser { get; set; } = null!;
    }
}
