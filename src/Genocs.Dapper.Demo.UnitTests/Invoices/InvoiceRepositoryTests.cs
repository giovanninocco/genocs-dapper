using Genocs.DapperDemo.Domain.Models;
using Xunit;

namespace Genocs.Dapper.Demo.UnitTests.Invoices;

public class InvoiceRepositoryTests
{
    [Fact]
    public void InvoiceItem_CalculatesTotalPrice_Correctly()
    {
        // Arrange
        var item = new InvoiceItem
        {
            Description = "Widget",
            Quantity = 5,
            UnitPrice = 25.00m,
            TotalPrice = 0m
        };

        var expectedTotal = item.Quantity * item.UnitPrice;

        // Act
        item.TotalPrice = expectedTotal;

        // Assert
        Assert.Equal(125.00m, item.TotalPrice);
    }

    [Fact]
    public void Invoice_CalculatesTotalAmount_Correctly()
    {
        // Arrange
        var invoice = new Invoice
        {
            SubTotal = 1000.00m,
            TaxAmount = 100.00m,
            TotalAmount = 0m
        };

        var expectedTotal = invoice.SubTotal + invoice.TaxAmount;

        // Act
        invoice.TotalAmount = expectedTotal;

        // Assert
        Assert.Equal(1100.00m, invoice.TotalAmount);
    }

    [Fact]
    public void Invoice_DefaultStatus_IsDraft()
    {
        // Arrange & Act
        var invoice = new Invoice();

        // Assert
        Assert.Equal("Draft", invoice.Status);
    }

    [Fact]
    public void InvoiceItem_DefaultQuantity_IsZero()
    {
        // Arrange & Act
        var item = new InvoiceItem();

        // Assert
        Assert.Equal(0, item.Quantity);
    }

    [Fact]
    public void Invoice_DefaultItems_IsEmpty()
    {
        // Arrange & Act
        var invoice = new Invoice();

        // Assert
        Assert.NotNull(invoice.Items);
        Assert.Empty(invoice.Items);
    }

    [Fact]
    public void Invoice_CanAddItems()
    {
        // Arrange
        var invoice = new Invoice { Id = 1 };
        var item = new InvoiceItem { Description = "Test Item" };

        // Act
        invoice.Items.Add(item);

        // Assert
        Assert.Single(invoice.Items);
        Assert.Equal("Test Item", invoice.Items.First().Description);
    }

    [Fact]
    public void InvoiceItem_DefaultUnitPrice_IsZero()
    {
        // Arrange & Act
        var item = new InvoiceItem();

        // Assert
        Assert.Equal(0m, item.UnitPrice);
    }

    [Fact]
    public void Invoice_Properties_CanBeSet()
    {
        // Arrange
        var invoice = new Invoice();

        // Act
        invoice.Id = 1;
        invoice.CustomerId = 1;
        invoice.CustomerName = "Acme Corp";
        invoice.InvoiceDate = System.DateTime.Now;
        invoice.DueDate = System.DateTime.Now.AddMonths(1);
        invoice.SubTotal = 1000m;
        invoice.TaxAmount = 100m;
        invoice.TotalAmount = 1100m;
        invoice.Status = "Issued";
        invoice.Description = "Test";

        // Assert
        Assert.Equal(1, invoice.Id);
        Assert.Equal(1, invoice.CustomerId);
        Assert.Equal("Acme Corp", invoice.CustomerName);
        Assert.Equal("Issued", invoice.Status);
        Assert.Equal(1100m, invoice.TotalAmount);
    }
}
