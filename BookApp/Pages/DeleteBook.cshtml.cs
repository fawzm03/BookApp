using BookApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace BookApp.Pages
{
    public class DeleteBookModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public string connectionString;

        public int bookId;

        public DeleteBookModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet()
        {
            bookId = Convert.ToInt32(Request.Query["bookid"]);

            string connectionString = _configuration.GetConnectionString("MyDbConnection");

            Book book = new Book();

            book.DeleteBook(connectionString, bookId);

            Response.Redirect("./Books");
        }
    }
}