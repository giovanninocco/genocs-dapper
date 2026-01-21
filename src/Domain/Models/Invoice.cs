namespace Genocs.DapperDemo.Domain.Models;

public class Invoice
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Draft"; // Draft, Issued, Paid, Overdue
    public string Description { get; set; } = string.Empty;
    public List<InvoiceItem> Items { get; set; } = [];
}
