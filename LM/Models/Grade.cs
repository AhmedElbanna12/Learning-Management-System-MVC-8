namespace LM.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<StudyGroup>? StudyGroups { get; set; }
        public ICollection<Material>? Materials { get; set; }
        public ICollection<Quiz>? Quizzes { get; set; }
    }
}
