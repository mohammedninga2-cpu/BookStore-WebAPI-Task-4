
using BookStoreAPI.Data;
using BookStoreAPI.DTOs;
using BookStoreAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    // =====================================
// Get All Books
// =====================================

[HttpGet]
public async Task<IActionResult> GetAllBooks()
{
    var books = await _context.Books
        .Include(b => b.Author)
        .Include(b => b.Category)
        .ToListAsync();

    return Ok(books);
}

// =====================================
// Get Book By Id
// =====================================

[HttpGet("{id}")]
public async Task<IActionResult> GetBookById(int id)
{
    var book = await _context.Books
        .Include(b => b.Author)
        .Include(b => b.Category)
        .FirstOrDefaultAsync(b => b.Id == id);

    if (book == null)
        return NotFound("Book Not Found");

    return Ok(book);
}
// =====================================
// Add Book
// =====================================

[HttpPost]
public async Task<IActionResult> AddBook(BookDto dto)
{
    var book = new Book
    {
        Title = dto.Title,
        Price = dto.Price,
        Stock = dto.Stock,
        AuthorId = dto.AuthorId,
        CategoryId = dto.CategoryId
    };

    _context.Books.Add(book);

    await _context.SaveChangesAsync();

    return Ok(book);
}

// =====================================
// Update Book
// =====================================

[HttpPut("{id}")]
public async Task<IActionResult> UpdateBook(int id, BookDto dto)
{
    var book = await _context.Books.FindAsync(id);

    if (book == null)
        return NotFound("Book Not Found");

    book.Title = dto.Title;
    book.Price = dto.Price;
    book.Stock = dto.Stock;
    book.AuthorId = dto.AuthorId;
    book.CategoryId = dto.CategoryId;

    await _context.SaveChangesAsync();

    return Ok(book);
}

// =====================================
// Delete Book
// =====================================


[HttpDelete("{id}")]
[Authorize(Roles = "Admin")]
public async Task<IActionResult> DeleteBook(int id)
{
    var book = await _context.Books.FindAsync(id);

    if (book == null)
        return NotFound("Book Not Found");

    _context.Books.Remove(book);

    await _context.SaveChangesAsync();

    return Ok("Book Deleted Successfully");
}
// =====================================
// Search Book
// =====================================

[HttpGet("search")]
public async Task<IActionResult> Search(string title)
{
    var books = await _context.Books
        .Include(b => b.Author)
        .Include(b => b.Category)
        .Where(b => b.Title.Contains(title))
        .ToListAsync();

    return Ok(books);
}

// =====================================
// Pagination
// =====================================

[HttpGet("page")]
public async Task<IActionResult> GetPagedBooks(
    int page = 1,
    int pageSize = 5)
{
    var books = await _context.Books
        .OrderBy(b => b.Id)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return Ok(books);
}

// =====================================
// Filter By Category
// =====================================

[HttpGet("category/{categoryId}")]
public async Task<IActionResult> GetByCategory(int categoryId)
{
    var books = await _context.Books
        .Where(b => b.CategoryId == categoryId)
        .ToListAsync();

    return Ok(books);
}

// =====================================
// Filter By Author
// =====================================

[HttpGet("author/{authorId}")]
public async Task<IActionResult> GetByAuthor(int authorId)
{
    var books = await _context.Books
        .Where(b => b.AuthorId == authorId)
        .ToListAsync();

    return Ok(books);
}


}
