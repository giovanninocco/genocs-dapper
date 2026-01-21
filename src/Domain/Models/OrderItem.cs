namespace Genocs.DapperDemo.Domain.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    // Optional navigation property for display
    public Book? Book { get; set; } 
}
