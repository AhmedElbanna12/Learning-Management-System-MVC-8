namespace LM.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int QuizId { get; set; }

        public string QuestionText { get; set; } = null!;
        public string Type { get; set; } = null!; // MCQ / TrueFalse / Essay
        public int Marks { get; set; }

        public Quiz Quiz { get; set; } = null!;
        public ICollection<QuestionOption>? Options { get; set; }
    }
}
