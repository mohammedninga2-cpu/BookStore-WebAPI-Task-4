namespace BookStoreAPI.DTOs;

public class BookDto
{
    public string Title { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int AuthorId { get; set; }

    public int CategoryId { get; set; }
}