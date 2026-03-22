using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Models
{
    [PrimaryKey("Ans_Id")]
    public class Answer
    {
        public Guid Ans_Id { get; set; }

        [Required(ErrorMessage = "Answer text can't be empty.")]
        [MinLength(1 , ErrorMessage = "Answer text must be at least 1 character.")]
        public string Ans_Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "Correct / worng answer must be specified.")]
        public bool IsCorrect { get; set; }
        public Guid QuestionId { get; set; }
        public Question Question { get; set; } = null!;
    }
}
