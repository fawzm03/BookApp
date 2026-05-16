using BookApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookApp.Pages
{
    public class NewBookModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public string connectionString;

        public NewBookModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            Book book = new Book();

            book.Title = Request.Form["bookTitle"];
            book.Isbn = Request.Form["bookIsbn"];
            book.PublisherName = Request.Form["bookPublisher"];
            book.AuthorName = Request.Form["bookAuthor"];
            book.CategoryName = Request.Form["bookCategory"];

            string connectionString = _configuration.GetConnectionString("MyDbConnection");

            book.CreateBook(connectionString, book);

            Response.Redirect("./Books");
        }
    }
}