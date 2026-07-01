namespace BookStoreAPI.Models;

public class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    // العميل
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    // الكتب داخل الطلب
    public List<OrderItem> OrderItems { get; set; } = new();
}
