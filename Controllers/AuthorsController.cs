using BookStoreAPI.Data;
using BookStoreAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AuthorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Get All Authors
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var authors = await _context.Authors
            .Include(a => a.Books)
            .ToListAsync();

        return Ok(authors);
    }

    // Get Author By Id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var author = await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author == null)
            return NotFound();

        return Ok(author);
    }

    // Add Author
    [HttpPost]
    public async Task<IActionResult> Add(Author author)
    {
        _context.Authors.Add(author);

        await _context.SaveChangesAsync();

        return Ok(author);
    }

    // Update Author
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Author author)
    {
        var oldAuthor = await _context.Authors.FindAsync(id);

        if (oldAuthor == null)
            return NotFound();

        oldAuthor.Name = author.Name;

        await _context.SaveChangesAsync();

        return Ok(oldAuthor);
    }

    // Delete Author
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _context.Authors.FindAsync(id);

        if (author == null)
            return NotFound();

        _context.Authors.Remove(author);

        await _context.SaveChangesAsync();

        return Ok("Author Deleted");
    }
}
