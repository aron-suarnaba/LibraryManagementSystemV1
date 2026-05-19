using LibraryManagementSystemV1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemV1.Controllers
{
    public class AuthorsController : Controller
    {
        private readonly LibraryDbContext _context;

        public AuthorsController(LibraryDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            var authors = await _context.Authors.ToListAsync();

            return View(authors);
        }
    }
}
