using LibraryManagementSystemV1.Data;
using LibraryManagementSystemV1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemV1.Services
{
    public class BookServices : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookServices(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<BookIndexViewModel> GetBookIndexDataAsync()
        {
            var books = await _context.Books
            .Include(a => a.Authors)
            .Include(c => c.Categories)
            .ToListAsync();

            var categories = await _context.Categories.ToListAsync();
            var authors = await _context.Authors.ToListAsync();

            var categoryList = new SelectList(categories, "CategoryId", "CategoryName");

            var authorDropdownData = authors.Select(a => new
            {
                AuthorId = a.AuthorId,
                FullName = $"{a.FirstName} {a.LastName}"
            });
            var authorList = new SelectList(authorDropdownData, "AuthorId", "FullName");

            return new BookIndexViewModel
            {
                Books = books,
                CategoryList = categoryList,
                AuthorList = authorList
            };
        }

        public async Task<bool> CreateBookAsync(Books book)
        {
            await _context.AddAsync(book);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<Books?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Authors)
                .Include(c => c.Categories)
                .FirstOrDefaultAsync(b => b.BookId == id);
        }

    }
}
