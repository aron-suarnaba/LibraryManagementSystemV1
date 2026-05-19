using Microsoft.EntityFrameworkCore;
using LibraryManagementSystemV1.Models;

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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            // 3. Seed Books
            modelBuilder.Entity<Books>().HasData(
                new Books
                {
                    BookId = 1,
                    Title = "Foundation",
                    ISBN = "978-0553293357",
                    Price = 15.99m,
                    AuthorId = 1,
                    CategoryId = 1
                },
                new Books
                {
                    BookId = 2,
                    Title = "The Analytical Engine",
                    ISBN = "978-1234567890",
                    Price = 25.50m,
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