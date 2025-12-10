using LM.Models;

namespace LM.ViewModel
{
    public class GroupViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Schedule { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int GradeId { get; set; }

        public List<Grade>? GradesList { get; set; }
    }
}
