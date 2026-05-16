using BookApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookApp.Pages
{
    public class BooksModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public List<Book> books = new List<Book>();

        public BooksModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet()
        {
            books = GetBookList();
        }

        private List<Book> GetBookList()
        {
            string connectionString = _configuration.GetConnectionString("MyDbConnection");

            Book book = new Book();
            return book.GetBooks(connectionString);
        }
    }
}