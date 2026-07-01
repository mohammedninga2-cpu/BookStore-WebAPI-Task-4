using BookStoreAPI.Data;
using BookStoreAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Get All Categories
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _context.Categories
            .Include(c => c.Books)
            .ToListAsync();

        return Ok(categories);
    }

    // Get Category By Id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound();

        return Ok(category);
    }

    // Add Category
    [HttpPost]
    public async Task<IActionResult> Add(Category category)
    {
        _context.Categories.Add(category);

        await _context.SaveChangesAsync();

        return Ok(category);
    }

    // Update Category
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Category category)
    {
        var oldCategory = await _context.Categories.FindAsync(id);

        if (oldCategory == null)
            return NotFound();

        oldCategory.Name = category.Name;

        await _context.SaveChangesAsync();

        return Ok(oldCategory);
    }

    // Delete Category
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
            return NotFound();

        _context.Categories.Remove(category);

        await _context.SaveChangesAsync();

        return Ok("Category Deleted");
    }
}
