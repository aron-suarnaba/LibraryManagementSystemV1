using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace LibraryManagementSystemV1.Models
{
    [Index(nameof(BookId), IsUnique = true)]
    public class BookInventory
    {
        [Key]
        public int InventoryId { get; set; }
        [ForeignKey("Books")]
        public required int BookId { get; set; }
        public required int StockQuantity { get; set; }
        [StringLength(50)]
        public string? WarehouseLocation { get; set; }
    }
}
