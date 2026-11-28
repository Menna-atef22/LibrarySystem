using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;
using LibrarySystem.Dtos.BookDtos;
using LibrarySystem.Entities;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")] // GET: https://localhost:7113/api/books/get-all-books
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public BooksController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // CRUD (Create - Get All - Get By Id - Update - Delete)
        [HttpGet("get-all-books")]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _dbContext.Books
                                        .Include(b => b.Author)
                                        .AsNoTracking()
                                        .ToListAsync();

            var response = new List<GetBookResponse>();

            foreach (var book in books)
            {
                response.Add(new GetBookResponse
                {
                    BookId = book.Id,
                    Title = book.Title,
                    ISBN = book.ISBN,
                    AuthorId = book.AuthorId,
                    AuthorName = book.Author.Name
                });
            }

            return Ok(response);
        }

        [HttpGet("get-by-id/{id:int}")] // GET: https://localhost:7113/api/books/get-by-id/1
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _dbContext.Books
                                       .Include(b => b.Author)
                                       .AsNoTracking()
                                       .FirstOrDefaultAsync(b => b.Id == id);

            if (book is null)
                return NotFound($"Book with Id = {id} is not found.");

            var response = new GetBookResponse
            {
                BookId = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                AuthorId = book.AuthorId,
                AuthorName = book.Author.Name
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookRequest request)
        {
            var book = new Book
            {
                Title = request.Title,
                ISBN = request.ISBN,
                AuthorId = request.AuthorId
            };

            await _dbContext.Books.AddAsync(book);
            await _dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateBookRequest request)
        {
            var book = await _dbContext.Books.FindAsync(request.Id);

            if (book is null)
                return NotFound($"Book with Id = {request.Id} is not found.");

            book.Title = request.Title;
            book.ISBN = request.ISBN;
            book.AuthorId = request.AuthorId;

            _dbContext.Books.Update(book);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(int id)
        {
            var book = await _dbContext.Books.FindAsync(id);

            if (book is null)
                return NotFound($"Book with Id = {id} is not found.");

            _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
