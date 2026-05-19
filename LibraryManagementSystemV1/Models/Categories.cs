using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemV1.Models
{
    public class Categories
    {
        [Key]
        public int CategoryId { get; set; }

        [StringLength(50)]
        [Required]
        public required string CategoryName { get; set; }
    }
}
