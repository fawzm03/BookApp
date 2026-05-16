using BookApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookApp.Pages
{
    public class EditBookModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public Book bookdb = new Book();

        public string connectionString;

        public int bookId;

        public EditBookModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet()
        {
            bookId = Convert.ToInt32(Request.Query["bookid"]);

            Book book = new Book();

            string connectionString = _configuration.GetConnectionString("MyDbConnection");

            bookdb = book.GetBookData(connectionString, bookId);
        }

        public void OnPost()
        {
            Book book = new Book();

            book.BookId = Convert.ToInt32(Request.Form["bookId"]);
            book.Title = Request.Form["bookTitle"];
            book.Isbn = Request.Form["bookIsbn"];
            book.PublisherName = Request.Form["bookPublisher"];
            book.AuthorName = Request.Form["bookAuthor"];
            book.CategoryName = Request.Form["bookCategory"];

            string connectionString = _configuration.GetConnectionString("MyDbConnection");

            book.EditBook(connectionString, book);

            Response.Redirect("./Books");
        }
    }
}