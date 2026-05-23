using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemV1.Models
{
    public class Authentication
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public required string Username { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public required string Email { get; set; }
        [Required]
        public required string PasswordHash { get; set; }
        [Required]
        public required Role UserRole { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
    }

    public enum Role
    {
        User = 0,
        Admin = 1,
        Superadmin = 2,
    }
}
