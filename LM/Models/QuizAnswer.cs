namespace LM.Models
{
    public class QuizAnswer
    {
        public int Id { get; set; }
        public int ResultId { get; set; }
        public int QuestionId { get; set; }
        public int? SelectedOptionId { get; set; }
        public string? TextAnswer { get; set; }

        public QuizResult Result { get; set; } = null!;
        public Question Question { get; set; } = null!;

    }
}
