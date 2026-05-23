using LibraryManagementSystemV1.Models;

namespace LibraryManagementSystemV1.Services
{
    public interface IBookService
    {
        Task<BookIndexViewModel> GetBookIndexDataAsync();
        Task<bool> CreateBookAsync(Books book);
        Task<Books?> GetBookByIdAsync(int id);
        Task<bool> UpdateBookAsync(Books book);
        Task<bool> DeleteBookAsync(int id);
    }
}
