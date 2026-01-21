# Dapper Custom Map Registry - Quick Reference Card

## One-Page Cheat Sheet

### What is DapperMapRegistry?
A centralized registry pattern for managing Dapper's `SqlMapper.TypeHandler<T>` instances. It provides a single point of configuration for custom type mappings.

```csharp
// Registration (called once at startup)
DapperMapRegistry.RegisterMaps();

// The registry looks like this:
public static class DapperMapRegistry
{
    private static bool _isRegistered = false;
    
    public static void RegisterMaps()
    {
        if (_isRegistered) return;
        
        SqlMapper.AddTypeHandler(new InvoiceMap());
        SqlMapper.AddTypeHandler(new InvoiceItemMap());
        
        _isRegistered = true;
    }
}
```

## File Structure

```
src/Genocs.Dapper.Demo/
├── Models/
│   ├── Invoice.cs               ← Entity
│   └── InvoiceItem.cs           ← Entity
├── Data/
│   ├── DapperContext.cs         ← Connection manager
│   └── Maps/
│       ├── DapperMapRegistry.cs ← Central registry
│       ├── InvoiceMap.cs        ← Type handler
│       └── InvoiceItemMap.cs    ← Type handler
├── Repositories/
│   ├── IInvoiceRepository.cs    ← Interface
│   └── InvoiceRepository.cs     ← Implementation
├── Controllers/
│   └── InvoicesController.cs    ← REST endpoints
└── Program.cs                   ← Startup config
```

## Key Code Snippets

### 1. Model Definition
```csharp
public class Invoice
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public List<InvoiceItem> Items { get; set; } = [];
}
```

### 2. Type Handler Implementation
```csharp
public class InvoiceMap : SqlMapper.TypeHandler<Invoice>
{
    public override Invoice Parse(object value)
    {
        if (value == null || value == DBNull.Value)
            return new Invoice();
        if (value is Invoice invoice)
            return invoice;
        throw new DataException($"Cannot convert to Invoice");
    }

    public override void SetValue(IDbDataParameter parameter, Invoice value)
    {
        parameter.Value = value ?? (object)DBNull.Value;
    }
}
```

### 3. Repository Usage
```csharp
public class InvoiceRepository : IInvoiceRepository
{
    private readonly DapperContext _context;

    public async Task<Invoice?> GetInvoiceByIdAsync(int id)
    {
        var query = "SELECT * FROM Invoices WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Invoice>(
            query, 
            new { Id = id }
        );
    }
}
```

### 4. Program.cs Registration
```csharp
using Genocs.Dapper.Demo.Data.Maps;

var builder = WebApplication.CreateBuilder(args);

// CRITICAL: Register maps before building
DapperMapRegistry.RegisterMaps();

builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();

var app = builder.Build();
```

## API Quick Reference

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/api/invoices` | All invoices |
| GET | `/api/invoices/{id}` | By ID |
| GET | `/api/invoices/customer/{id}` | By customer |
| GET | `/api/invoices/status/{status}` | By status |
| GET | `/api/invoices/revenue/total` | Revenue calc |
| POST | `/api/invoices` | Create |
| PUT | `/api/invoices/{id}` | Update |
| DELETE | `/api/invoices/{id}` | Delete |

## Common Tasks

### Get All Invoices
```csharp
var invoices = await _repository.GetAllInvoicesAsync();
```

### Get Single Invoice
```csharp
var invoice = await _repository.GetInvoiceByIdAsync(id);
```

### Create Invoice with Items
```csharp
var invoice = new Invoice 
{ 
    CustomerId = 1,
    CustomerName = "Acme",
    Items = new List<InvoiceItem> 
    { 
        new() { Description = "Item1", Quantity = 1, UnitPrice = 100 }
    }
};
var id = await _repository.CreateInvoiceAsync(invoice);
```

### Filtered Query
```csharp
// By customer
var invoices = await _repository.GetInvoicesByCustomerIdAsync(1);

// By status
var paidInvoices = await _repository.GetInvoicesByStatusAsync("Paid");
```

### Calculate Revenue
```csharp
var revenue = await _repository.GetTotalRevenueAsync();
```

## Database Tables

### Invoices
| Column | Type | Notes |
|--------|------|-------|
| Id | INT | PK, Identity |
| CustomerId | INT | FK to Customers |
| CustomerName | NVARCHAR(255) | Denormalized |
| InvoiceDate | DATETIME | Creation date |
| DueDate | DATETIME | Payment due |
| TotalAmount | DECIMAL(18,2) | Total |
| Status | NVARCHAR(50) | Draft, Issued, Paid, Overdue |

### InvoiceItems
| Column | Type | Notes |
|--------|------|-------|
| Id | INT | PK, Identity |
| InvoiceId | INT | FK to Invoices |
| Description | NVARCHAR(MAX) | Item details |
| Quantity | INT | How many |
| UnitPrice | DECIMAL(18,2) | Per unit |
| TotalPrice | DECIMAL(18,2) | Quantity × UnitPrice |

## Best Practices Checklist

✓ Call `DapperMapRegistry.RegisterMaps()` at startup  
✓ Register maps BEFORE `app.Build()`  
✓ Use thread-safe singleton pattern  
✓ Handle null values in Parse()  
✓ Use parameterized queries  
✓ Use async/await throughout  
✓ Close connections properly (using statement)  
✓ Implement error handling  
✓ Use transactions for multi-entity operations  
✓ Document custom type handlers  

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Type handler not found | Call `DapperMapRegistry.RegisterMaps()` in Program.cs |
| Null reference in Parse() | Add null/DBNull.Value check |
| Duplicate handler registration | Use `_isRegistered` flag in registry |
| Query not using handler | Ensure using `Query<T>()` not `Query<dynamic>()` |
| Connection not closing | Use `using` statement around connection |

## Testing Pattern

```csharp
[Fact]
public async Task GetInvoiceByIdAsync_WithValidId_ReturnsInvoice()
{
    // Arrange
    var repository = new InvoiceRepository(_mockContext.Object);
    var invoiceId = 1;

    // Act
    var result = await repository.GetInvoiceByIdAsync(invoiceId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(invoiceId, result.Id);
}
```

## Http Testing Example

```http
### Get all invoices
GET http://localhost:5000/api/invoices

### Create invoice
POST http://localhost:5000/api/invoices
Content-Type: application/json

{
  "customerId": 1,
  "customerName": "Acme",
  "invoiceDate": "2026-01-21",
  "dueDate": "2026-02-21",
  "subTotal": 1000,
  "taxAmount": 100,
  "totalAmount": 1100,
  "status": "Draft",
  "items": [
    {
      "description": "Service",
      "quantity": 1,
      "unitPrice": 1000,
      "totalPrice": 1000
    }
  ]
}
```

## Performance Tips

1. **Indexing** - Create indexes on frequently queried columns
   ```sql
   CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
   CREATE INDEX IX_Invoices_Status ON Invoices(Status);
   ```

2. **Connection Pooling** - Automatic with SqlConnection
3. **Async All The Way** - Don't block threads
4. **Batch Operations** - Use transactions for multiple inserts
5. **Select Only Needed Columns** - Reduce data transfer

## Common Patterns

### Multi-Result Mapping
```csharp
var query = "SELECT i.*, ii.* FROM Invoices i LEFT JOIN InvoiceItems ii ON i.Id = ii.InvoiceId";

var invoiceDictionary = new Dictionary<int, Invoice>();

var invoices = await connection.QueryAsync<Invoice, InvoiceItem, Invoice>(
    query,
    (invoice, invoiceItem) =>
    {
        if (!invoiceDictionary.TryGetValue(invoice.Id, out var currentInvoice))
        {
            currentInvoice = invoice;
            invoiceDictionary.Add(currentInvoice.Id, currentInvoice);
        }
        if (invoiceItem != null)
            currentInvoice.Items.Add(invoiceItem);
        return currentInvoice;
    },
    splitOn: "Id"
);
```

### Transaction Support
```csharp
using var connection = _context.CreateConnection();
connection.Open();
using var transaction = connection.BeginTransaction();

try
{
    // Execute operations
    await connection.ExecuteAsync(sql, parameters, transaction);
    transaction.Commit();
}
catch
{
    transaction.Rollback();
    throw;
}
```

## Documentation Links

| Resource | URL |
|----------|-----|
| Dapper Docs | https://github.com/DapperLib/Dapper |
| TypeHandler | https://github.com/DapperLib/Dapper/tree/main/Dapper.Tests |
| Repository Pattern | https://martinfowler.com/eaaCatalog/repository.html |
| Async/Await | https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/ |

## Project Statistics

- **19** total files created/modified
- **10** C# code files
- **1** SQL database script
- **1** HTTP test file
- **4** documentation files
- **3** configuration updates
- **8** API endpoints
- **8** repository methods
- **100%** async/await coverage
- **100%** parameterized queries

---

**Quick Start:**
1. Execute `InvoiceSystem.sql`
2. Update `appsettings.json`
3. `dotnet run`
4. Test with `InvoiceSystem.http`

Created: January 21, 2026
