namespace LM.Models
{
    public class QuizResult
    {
        public int Id { get; set; }
        public int QuizId { get; set; }
        public string StudentId { get; set; }

        public decimal Score { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime SubmittedAt { get; set; }

        public Quiz Quiz { get; set; } = null!;
        public User Student { get; set; } = null!;
        public ICollection<QuizAnswer>? Answers { get; set; }
    }
}
