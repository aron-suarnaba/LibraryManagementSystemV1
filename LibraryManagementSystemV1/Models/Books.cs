using MathNet.Numerics;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemV1.Models
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; } = decimal.Zero;

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateOnly PublishDate { get; set; }

        [ForeignKey("Authors")]
        public int AuthorId { get; set; }
        public virtual Authors? Authors { get; set; }

        [ForeignKey("Categories")]
        public int CategoryId { get; set; }
        public virtual Categories? Categories { get; set; }
    }
}
