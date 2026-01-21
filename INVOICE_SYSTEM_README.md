# Dapper Custom Map Registry - Invoice System Demo

## Overview

This is a comprehensive demonstration of implementing a **Dapper custom map registry** to manage an invoice system. The solution showcases best practices for building scalable, maintainable C# web applications using Dapper ORM with custom type handlers.

## Architecture

### Project Structure

```
src/
├── Genocs.Dapper.Demo/
│   ├── Models/
│   │   ├── Invoice.cs
│   │   ├── InvoiceItem.cs
│   │   └── ... (other models)
│   ├── Data/
│   │   ├── DapperContext.cs
│   │   └── Maps/
│   │       ├── DapperMapRegistry.cs      # Registry for managing all type handlers
│   │       ├── InvoiceMap.cs              # Custom type handler for Invoice
│   │       └── InvoiceItemMap.cs          # Custom type handler for InvoiceItem
│   ├── Repositories/
│   │   ├── IInvoiceRepository.cs
│   │   ├── InvoiceRepository.cs
│   │   └── ... (other repositories)
│   ├── Controllers/
│   │   ├── InvoicesController.cs
│   │   └── ... (other controllers)
│   └── Program.cs                        # Application entry point
└── db/
    └── InvoiceSystem.sql                 # Database schema and sample data
```

## Key Components

### 1. Models

#### Invoice.cs
Represents an invoice entity with the following properties:
- `Id`: Unique identifier
- `CustomerId`: Reference to customer
- `CustomerName`: Name of the customer
- `InvoiceDate`: Date the invoice was created
- `DueDate`: Payment due date
- `SubTotal`: Sum of all items before tax
- `TaxAmount`: Tax calculation
- `TotalAmount`: Final total
- `Status`: Current status (Draft, Issued, Paid, Overdue)
- `Description`: Additional notes
- `Items`: List of invoice items

#### InvoiceItem.cs
Represents line items on an invoice:
- `Id`: Unique identifier
- `InvoiceId`: Reference to parent invoice
- `Description`: Item description
- `Quantity`: Number of items
- `UnitPrice`: Price per unit
- `TotalPrice`: Line total

### 2. Custom Type Handlers (Maps)

#### InvoiceMap.cs
Custom Dapper type handler for Invoice mapping:
```csharp
public class InvoiceMap : SqlMapper.TypeHandler<Invoice>
{
    public override Invoice Parse(object value) { ... }
    public override void SetValue(IDbDataParameter parameter, Invoice value) { ... }
}
```

**Responsibilities:**
- Converts database values to Invoice objects
- Handles parameter binding for database operations
- Provides custom deserialization logic

#### InvoiceItemMap.cs
Similar to InvoiceMap but for InvoiceItem entities.

### 3. Dapper Map Registry

#### DapperMapRegistry.cs
Central registry for managing all custom type handlers:

```csharp
public static class DapperMapRegistry
{
    public static void RegisterMaps()
    {
        SqlMapper.AddTypeHandler(new InvoiceMap());
        SqlMapper.AddTypeHandler(new InvoiceItemMap());
    }
}
```

**Features:**
- Prevents duplicate registrations
- Thread-safe initialization
- Centralized management of all type handlers
- Easy to extend with new mappings

### 4. Repository Pattern

#### IInvoiceRepository.cs
Interface defining data access operations:
- `GetAllInvoicesAsync()`: Retrieve all invoices
- `GetInvoiceByIdAsync(int id)`: Get specific invoice
- `GetInvoicesByCustomerIdAsync(int customerId)`: Filter by customer
- `GetInvoicesByStatusAsync(string status)`: Filter by status
- `CreateInvoiceAsync(Invoice invoice)`: Create new invoice with items
- `UpdateInvoiceAsync(Invoice invoice)`: Update invoice
- `DeleteInvoiceAsync(int id)`: Delete invoice and items
- `GetTotalRevenueAsync()`: Calculate total revenue

#### InvoiceRepository.cs
Implementation using Dapper with advanced features:
- Multi-result set mapping (Invoice + InvoiceItems)
- Transaction support for atomic operations
- Parameterized queries to prevent SQL injection
- Error handling and rollback on failure

**Key Methods:**
```csharp
// Multi-result mapping example
var invoices = await connection.QueryAsync<Invoice, InvoiceItem, Invoice>(
    query,
    (invoice, invoiceItem) => { ... },
    splitOn: "Id"
);

// Transaction support
using var transaction = connection.BeginTransaction();
try 
{
    // Operations
    transaction.Commit();
}
catch 
{
    transaction.Rollback();
    throw;
}
```

### 5. REST API Controller

#### InvoicesController.cs
Exposes RESTful endpoints for invoice management:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/invoices` | Get all invoices |
| GET | `/api/invoices/{id}` | Get invoice by ID |
| GET | `/api/invoices/customer/{customerId}` | Get invoices for customer |
| GET | `/api/invoices/status/{status}` | Get invoices by status |
| POST | `/api/invoices` | Create new invoice |
| PUT | `/api/invoices/{id}` | Update invoice |
| DELETE | `/api/invoices/{id}` | Delete invoice |
| GET | `/api/invoices/revenue/total` | Get total revenue |

## Setup Instructions

### 1. Database Setup

Execute the SQL script to create tables and sample data:

```bash
sqlcmd -S your_server -d your_database -i src/db/InvoiceSystem.sql
```

Or use SQL Server Management Studio (SSMS) to execute [InvoiceSystem.sql](src/db/InvoiceSystem.sql).

### 2. Configuration

Update `appsettings.json` with your connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USER;Password=YOUR_PASSWORD;"
  }
}
```

### 3. Application Startup

The Dapper map registry is automatically registered in `Program.cs`:

```csharp
// Register Dapper custom type handlers
DapperMapRegistry.RegisterMaps();
```

This happens before the application builds, ensuring all custom mappings are available.

## Usage Examples

### Creating an Invoice

```http
POST /api/invoices
Content-Type: application/json

{
  "customerId": 1,
  "customerName": "Acme Corp",
  "invoiceDate": "2026-01-21",
  "dueDate": "2026-02-21",
  "subTotal": 1000.00,
  "taxAmount": 100.00,
  "totalAmount": 1100.00,
  "status": "Draft",
  "description": "Monthly subscription",
  "items": [
    {
      "description": "Software License",
      "quantity": 1,
      "unitPrice": 1000.00,
      "totalPrice": 1000.00
    }
  ]
}
```

### Retrieving Invoices

```http
GET /api/invoices
GET /api/invoices/1
GET /api/invoices/customer/1
GET /api/invoices/status/Paid
GET /api/invoices/revenue/total
```

### Updating Invoice Status

```http
PUT /api/invoices/1
Content-Type: application/json

{
  "id": 1,
  "customerId": 1,
  "customerName": "Acme Corp",
  "invoiceDate": "2026-01-21",
  "dueDate": "2026-02-21",
  "subTotal": 1000.00,
  "taxAmount": 100.00,
  "totalAmount": 1100.00,
  "status": "Paid",
  "description": "Monthly subscription"
}
```

## Design Patterns Used

### 1. Repository Pattern
Encapsulates data access logic, providing a clean abstraction over the database.

### 2. Dependency Injection
Services are injected through constructors, promoting loose coupling and testability.

### 3. Type Handler Pattern (Custom Dapper)
Extends Dapper's capabilities with custom type mappings for complex objects.

### 4. Registry Pattern
Centralizes the registration and management of type handlers.

### 5. Unit of Work Pattern
Transactions ensure atomic operations across multiple entities.

## Best Practices Implemented

✅ **Async/Await**: All database operations are asynchronous
✅ **Parameterized Queries**: Protection against SQL injection
✅ **Transaction Support**: Atomicity for multi-entity operations
✅ **Error Handling**: Comprehensive exception handling with logging
✅ **Separation of Concerns**: Clear layering (Models, Data, Repositories, Controllers)
✅ **Dependency Injection**: Loose coupling and testability
✅ **XML Documentation**: Comprehensive code comments
✅ **Custom Type Handlers**: Flexible ORM mapping
✅ **Database Indexing**: Performance optimization
✅ **Views for Reporting**: Efficient data aggregation

## Performance Considerations

1. **Indexes**: Created on frequently queried columns (CustomerId, Status, InvoiceDate)
2. **Batch Operations**: Multi-item inserts use batch processing
3. **Dictionary-based Mapping**: Efficient multi-result set mapping
4. **Lazy Loading**: Items loaded only when invoice is retrieved
5. **Connection Pooling**: Handled by SqlConnection

## Testing

The repository can be tested using xUnit and Moq:

```csharp
public class InvoiceRepositoryTests
{
    private readonly Mock<DapperContext> _mockContext;
    private readonly InvoiceRepository _repository;

    public InvoiceRepositoryTests()
    {
        _mockContext = new Mock<DapperContext>();
        _repository = new InvoiceRepository(_mockContext.Object);
    }

    [Fact]
    public async Task GetInvoiceByIdAsync_WithValidId_ReturnsInvoice()
    {
        // Arrange
        var invoiceId = 1;
        var expectedInvoice = new Invoice { Id = invoiceId, CustomerName = "Test" };

        // Act & Assert
        var result = await _repository.GetInvoiceByIdAsync(invoiceId);
    }
}
```

## Extension Points

1. **Add New Models**: Create model class + corresponding TypeHandler + register in DapperMapRegistry
2. **Add New Repositories**: Implement interface following the same pattern
3. **Add New Endpoints**: Create controller extending the established patterns
4. **Add Validation**: Implement FluentValidation or DataAnnotations
5. **Add Caching**: Integrate Redis or in-memory caching layer
6. **Add Logging**: Use Serilog or other logging frameworks

## Database Schema

### Invoices Table
- **Id** (PK): Primary key
- **CustomerId**: Foreign key reference
- **CustomerName**: Denormalized for performance
- **InvoiceDate**: When invoice was created
- **DueDate**: Payment due date
- **Amounts**: SubTotal, TaxAmount, TotalAmount
- **Status**: Draft, Issued, Paid, Overdue
- **Timestamps**: CreatedAt, UpdatedAt

### InvoiceItems Table
- **Id** (PK): Primary key
- **InvoiceId** (FK): References Invoices
- **Description**: Line item description
- **Quantity & UnitPrice**: For calculations
- **TotalPrice**: Pre-calculated line total
- **CreatedAt**: Timestamp

## SQL Views for Reporting

### vw_InvoiceSummary
Provides quick summary with item count for each invoice.

### vw_RevenueSummary
Aggregates revenue by status (Paid, Issued, Overdue).

## Running the Application

1. **Build the solution**
   ```bash
   dotnet build
   ```

2. **Run the application**
   ```bash
   dotnet run
   ```

3. **Access Swagger UI**
   ```
   https://localhost:5001/swagger
   ```

4. **Test endpoints**
   Use the interactive Swagger UI or any HTTP client (Postman, curl, etc.)

## Troubleshooting

### Issue: Connection string not found
**Solution**: Verify `appsettings.json` contains valid connection string.

### Issue: Tables not created
**Solution**: Execute the SQL script in InvoiceSystem.sql before running the application.

### Issue: Type handler not registered
**Solution**: Ensure `DapperMapRegistry.RegisterMaps()` is called in Program.cs before building the app.

### Issue: Foreign key constraint violation
**Solution**: Ensure parent invoice exists before creating invoice items, or use cascading deletes.

## References

- [Dapper Documentation](https://github.com/DapperLib/Dapper)
- [Dapper Custom Type Handlers](https://github.com/DapperLib/Dapper/tree/main/Dapper.Tests)
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)
- [Unit of Work Pattern](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Async/Await Best Practices](https://docs.microsoft.com/en-us/archive/msdn-magazine/2013/march/async-await-best-practices-in-asynchronous-programming)

## License

This project is provided for demonstration purposes.

## Author

Created: January 21, 2026
Demonstration of Dapper Custom Map Registry for Invoice System Management
