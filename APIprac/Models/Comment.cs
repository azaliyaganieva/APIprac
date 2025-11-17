using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIprac.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Foreign keys
        public int TaskId { get; set; }
        public int AuthorId { get; set; }

        // Navigation properties
        [ForeignKey("TaskId")]
        public virtual ProjectTask Task { get; set; } = null!; // ИЗМЕНИТЬ на ProjectTask

        [ForeignKey("AuthorId")]
        public virtual Employee Author { get; set; } = null!;
    }
}