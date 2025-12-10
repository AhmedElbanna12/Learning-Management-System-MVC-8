namespace LM.Models
{
    public class GroupStudent
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string StudentId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public StudyGroup Group { get; set; } = null!;
        public User Student { get; set; } = null!;
    }
}
