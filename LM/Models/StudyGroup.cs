using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LM.Models
{
    public class StudyGroup
    {
        public int Id { get; set; }
        public int GradeId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Schedule { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }



        [ValidateNever]
        public Grade Grade { get; set; } = null!;
        public ICollection<GroupStudent>? GroupStudents { get; set; }
    }
}
