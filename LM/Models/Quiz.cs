namespace LM.Models
{
    public class Quiz
    {
        public int Id { get; set; }
        public int GradeId { get; set; }

        public string Title { get; set; } = null!;
        public int TimeLimitMinutes { get; set; }
        public int TotalMarks { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Grade Grade { get; set; } = null!;
        public ICollection<Question>? Questions { get; set; }
        public ICollection<QuizResult>? QuizResults { get; set; }
    }
}
