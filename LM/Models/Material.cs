using System.ComponentModel.DataAnnotations.Schema;

namespace LM.Models
{
    public class Material
    {
        public int Id { get; set; }
        public int GradeId { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string MaterialType { get; set; } = null!; // Video / PDF
        public string FileUrl { get; set; } = null!;
        public int OrderIndex { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;



        [ForeignKey("GradeId")]
        public Grade Grade { get; set; } = null!;
    }
}
