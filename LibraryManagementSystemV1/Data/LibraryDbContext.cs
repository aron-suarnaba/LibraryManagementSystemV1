using Microsoft.EntityFrameworkCore;
using LibraryManagementSystemV1.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using BCrypt.Net;

namespace LibraryManagementSystemV1.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options) { }

        public DbSet<Authors> Authors { get; set; }
        public DbSet<Books> Books { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<BookInventory> BookInventories { get; set; }
        public DbSet<Authentication> Authentications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Authentication>()
                .Property(u => u.UserRole)
                .HasConversion<string>();

            modelBuilder.Entity<Authentication>().HasData(
                new Authentication
                {
                    Id = 1,
                    Username = "Super Admin",
                    Email = "superadmin@library.com",
                    // Pre-computed BCrypt hash for "Password01"
                    PasswordHash = "$2a$11$hBca3//Dj470/EmhTgMll.5/qwdA6IIDQglUSrF0iYiHNtB4B0aYW",
                    UserRole = Role.Superadmin,
                    CreatedAt = new DateTime(2026, 5, 22, 0, 0, 0, DateTimeKind.Utc),
                },
                new Authentication
                {
                    Id = 2,
                    Username = "Admin",
                    Email = "admin@library.com",
                    PasswordHash = "$2a$11$4kXqj3H95IHYAbUD9EZMPOZTO6XWNlEw2Ceg4G4LeLPx3zI5YcKjO",
                    UserRole = Role.Admin,
                    CreatedAt = new DateTime(2026, 5, 22, 0, 0, 0, DateTimeKind.Utc),
                },
                new Authentication
                {
                    Id = 3,
                    Username = "User",
                    Email = "user@library.com",
                    PasswordHash = "$2a$11$e5383GLFV2QngfYGF8feguwPlfbb3g920EWq1WIS22TZJ40UnEO7q",
                    UserRole = Role.User,
                    CreatedAt = new DateTime(2026, 5, 22, 0, 0, 0, DateTimeKind.Utc),
                }
        );

            // 1. Seed Categories
            modelBuilder.Entity<Categories>().HasData(
                new Categories { CategoryId = 1, CategoryName = "Science Fiction" },
                new Categories { CategoryId = 2, CategoryName = "Technology" },
                new Categories { CategoryId = 3, CategoryName = "Philosophy" }
            );

            // 2. Seed Authors
            modelBuilder.Entity<Authors>().HasData(
                new Authors
                {
                    AuthorId = 1,
                    FirstName = "Isaac",
                    LastName = "Asimov",
                    Bio = "A prolific writer of science fiction and popular science books."
                },
                new Authors
                {
                    AuthorId = 2,
                    FirstName = "Ada",
                    LastName = "Lovelace",
                    Bio = "The world's first computer programmer."
                }
            );

            // 3. Seed Books (FIXED: Explicitly set the DateOnly PublishDate fields)
            modelBuilder.Entity<Books>().HasData(
                new Books
                {
                    BookId = 1,
                    Title = "Foundation",
                    ISBN = "978-0553293357",
                    Price = 15.99m,
                    PublishDate = new DateOnly(1951, 6, 1),
                    AuthorId = 1,
                    CategoryId = 1
                },
                new Books
                {
                    BookId = 2,
                    Title = "The Analytical Engine",
                    ISBN = "978-1234567890",
                    Price = 25.50m,
                    PublishDate = new DateOnly(1843, 1, 1),
                    AuthorId = 2,
                    CategoryId = 2
                }
            );

            // 4. Seed Inventory
            modelBuilder.Entity<BookInventory>().HasData(
                new BookInventory
                {
                    InventoryId = 1,
                    BookId = 1,
                    StockQuantity = 50,
                    WarehouseLocation = "Aisle 4, Shelf B"
                },
                new BookInventory
                {
                    InventoryId = 2,
                    BookId = 2,
                    StockQuantity = 12,
                    WarehouseLocation = "Aisle 1, Shelf A"
                }
            );
        }
    }
}
