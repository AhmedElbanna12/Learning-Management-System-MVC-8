using Microsoft.AspNetCore.Identity;

namespace LM.Models
{
    public class User :  IdentityUser
    {
        public string FullName { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<GroupStudent>? GroupStudents { get; set; }
        public ICollection<QuizResult>? QuizResults { get; set; }
    }
}
