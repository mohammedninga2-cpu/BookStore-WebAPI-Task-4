namespace BookStoreAPI.Models;

public class Book
{
    // رقم الكتاب
    public int Id { get; set; }

    // اسم الكتاب
    public string Title { get; set; } = string.Empty;

    // السعر
    public decimal Price { get; set; }

    // الكمية
    public int Stock { get; set; }

    // Author
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    // Category
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    // الطلبات
    public List<OrderItem> OrderItems { get; set; } = new();
}