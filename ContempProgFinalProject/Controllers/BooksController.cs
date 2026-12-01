using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Books
    // Returns the first five books.

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks(
        [FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return await _context.Books
                .OrderBy(b => b.Id)
                .Take(5)
                .ToListAsync();
        }

        var book = await _context.Books.FindAsync(id.Value);

        if (book is null)
        {
            return NotFound($"Book with ID {id.Value} was not found.");
        }

        return Ok(new List<Book> { book });
    }

    // GET: Books

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetBookById(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    // POST: Books

    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(
        [FromBody] Book book)
    {
        book.Id = 0;

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetBookById),
            new { id = book.Id },
            book);
    }

    // PUT: Books

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(
        int id,
        [FromBody] Book updatedBook)
    {
        if (id != updatedBook.Id)
        {
            return BadRequest("Route ID does not match the Book ID.");
        }

        var existingBook = await _context.Books.FindAsync(id);

        if (existingBook is null)
        {
            return NotFound();
        }

        existingBook.Title = updatedBook.Title;
        existingBook.Author = updatedBook.Author;
        existingBook.Genre = updatedBook.Genre;
        existingBook.PublishedYear = updatedBook.PublishedYear;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: Books

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
