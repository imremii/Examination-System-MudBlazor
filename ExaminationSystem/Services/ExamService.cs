using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Services
{
    public class ExamService : IExamService
    {
        private readonly ApplicationDbContext db;

        public ExamService(ApplicationDbContext _db)
        {
            db = _db;
        }
        public async Task<List<Exam>> GetAllExamsAsync()
        {
            return await db.Exams
               .Include(e => e.Course)
               .Include(e => e.Questions)
               .ToListAsync();
        }

        public async Task<int> GetTotalCoursesAsync()
        {
            return await db.Courses.CountAsync();
        }

        public async Task<int> GetTotalQuestionsAsync()
        {
            return await db.Questions.CountAsync();
        }

        public async Task DeleteExamAsync(Guid id)
        {
            var exam = await db.Exams.FindAsync(id);
            if (exam != null)
            {
                db.Exams.Remove(exam);
                await db.SaveChangesAsync();
            }
        }
    }
}
