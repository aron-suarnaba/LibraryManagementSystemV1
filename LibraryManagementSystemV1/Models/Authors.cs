using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemV1.Models
{
    public class Authors
    {
        [Key]
        public int AuthorId { get; set; }

        [StringLength(50)]
        [Required]
        public required string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? LastName { get; set; }

        public string? Bio { get; set; }

        public virtual ICollection<Books> Books { get; set; } = new List<Books>();
    }
}
