using LibraryManagementSystemV1.Data;
using LibraryManagementSystemV1.Models;
using LibraryManagementSystemV1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemV1.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var viewModel = await _bookService.GetBookIndexDataAsync();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title, ISBN, Price, PublishDate, AuthorId, CategoryId")] Books book)
        {
            if (ModelState.IsValid)
            {
                await _bookService.CreateBookAsync(book);
                return RedirectToAction(nameof(Index));
            }

            ViewData["OpenModalOnLoad"] = true;
            var viewModel = await _bookService.GetBookIndexDataAsync();
            return View("Index", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            var lookupData = await _bookService.GetBookIndexDataAsync();
            ViewData["Authors"] = lookupData.AuthorList;
            ViewData["Categories"] = lookupData.CategoryList;

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("BookId,Title,ISBN,Price,PublishDate,AuthorId,CategoryId")] Books book)
        {
            if(book.BookId <= 0)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var success = await _bookService.UpdateBookAsync(book);
                if (success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "The book could not be updated. It may have been modified or deleted by another user.");
            }

            ViewData["OpenEditModalOnLoad"] = book.BookId;

            var viewModel = await _bookService.GetBookIndexDataAsync();
            ViewData["Authors"] = viewModel.AuthorList;
            ViewData["Categories"] = viewModel.CategoryList;

            return View("Index", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);

            if(book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _bookService.DeleteBookAsync(id);

            if (!isDeleted)
            {
                TempData["ErrorMEssage"] = "Unable to delete the book. It may be missing or protected by system constraints.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Book was successfully removed from the system. ";
            return RedirectToAction(nameof(Index));
        }
    }
}
