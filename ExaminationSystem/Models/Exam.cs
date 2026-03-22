using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.Models
{
    [PrimaryKey("Ex_Id")]
    public class Exam
    {
        public Guid Ex_Id { get; set; }

        [Required(ErrorMessage = "Exam title can't be empty.")]
        [MinLength(2 , ErrorMessage = "Exam title must be at least 2 charcaters.")]
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Exam mark can't be empty.")]
        [Range(5 , 50 , ErrorMessage = "Exam mark should be between 1 : 50")]
        public int Mark { get; set; }

        [Required(ErrorMessage = "Exam duration can't be empty.")]
        public TimeSpan Duration { get; set; }
        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public ICollection<Question> Questions { get; set; } = new HashSet<Question>();

    }
}
