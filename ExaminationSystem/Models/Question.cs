using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Models
{
    [PrimaryKey("Q_Id")]
    public class Question
    {
        public Guid Q_Id { get; set; }

        [Required(ErrorMessage = "Question text can't be empy.")]
        public string Q_Text { get; set; } = string.Empty;
        public int Point { get; set; }

        [ForeignKey("Exam")]
        public Guid ExamId { get; set;}
        public Exam Exam { get; set; } = null!;
        public ICollection<Answer> Answers { get; set; } = new HashSet<Answer>();
    }
}
