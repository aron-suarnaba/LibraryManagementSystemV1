using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagementSystemV1.Models
{
    public class BookIndexViewModel
    {
        public IEnumerable<Books> Books { get; set; } = new List<Books>();
        public SelectList? CategoryList { get; set; }
        public SelectList? AuthorList { get; set; }
    }
}
