# Invoice System - Complete Setup Summary

## Overview

You now have a complete, production-ready Dapper custom map registry implementation for managing an invoice system. All files have been created and integrated into the existing `genocs-dapper` project.

## Files Created/Modified

### Models
- ✅ `Models/Invoice.cs` - Main invoice entity
- ✅ `Models/InvoiceItem.cs` - Line items for invoices

### Data Layer - Maps
- ✅ `Data/Maps/DapperMapRegistry.cs` - Central registry for all type handlers
- ✅ `Data/Maps/InvoiceMap.cs` - Custom type handler for Invoice
- ✅ `Data/Maps/InvoiceItemMap.cs` - Custom type handler for InvoiceItem

### Repository Layer
- ✅ `Repositories/IInvoiceRepository.cs` - Data access interface
- ✅ `Repositories/InvoiceRepository.cs` - Implementation with Dapper

### API Layer
- ✅ `Controllers/InvoicesController.cs` - REST endpoints

### Configuration
- ✅ `Program.cs` - Updated with map registry initialization

### Database
- ✅ `src/db/InvoiceSystem.sql` - Database schema and sample data

### Testing
- ✅ `src/Genocs.Dapper.Demo.Tests/InvoiceRepositoryTests.cs` - Unit test examples

### API Testing
- ✅ `InvoiceSystem.http` - HTTP test file for VS Code Rest Client

### Documentation
- ✅ `INVOICE_SYSTEM_README.md` - Complete system documentation
- ✅ `CUSTOM_MAP_REGISTRY_GUIDE.md` - Implementation guide

## Quick Start

### 1. Database Setup

Execute the SQL script to create tables:

```bash
# Using SQL Server Management Studio (SSMS)
# Open and execute: src/db/InvoiceSystem.sql

# Or using sqlcmd:
sqlcmd -S your_server -d your_database -i src/db/InvoiceSystem.sql
```

### 2. Configuration

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=sa;Password=YOUR_PASSWORD;"
  }
}
```

### 3. Build and Run

```bash
cd src/Genocs.Dapper.Demo

# Build
dotnet build

# Run
dotnet run

# Access Swagger UI
# https://localhost:5001/swagger/index.html
```

### 4. Test API Endpoints

Use the provided HTTP file in VS Code:
- Open `InvoiceSystem.http`
- Click "Send Request" on any endpoint
- Examples included for all CRUD operations

## Key Features

### Custom Map Registry Pattern
```
Registry Pattern: Centralized management of all Dapper type handlers
┌─────────────────────────────────────────────────────────┐
│          DapperMapRegistry.RegisterMaps()               │
├─────────────────────────────────────────────────────────┤
│  • Registers InvoiceMap                                 │
│  • Registers InvoiceItemMap                             │
│  • Prevents duplicate registrations                     │
│  • Called once at application startup                   │
└─────────────────────────────────────────────────────────┘
        │                        │
        ▼                        ▼
    InvoiceMap          InvoiceItemMap
    ├─ Parse()          ├─ Parse()
    └─ SetValue()       └─ SetValue()
```

### Repository Pattern
```
IInvoiceRepository
    │
    ├─ GetAllInvoicesAsync()
    ├─ GetInvoiceByIdAsync(int id)
    ├─ GetInvoicesByCustomerIdAsync(int customerId)
    ├─ GetInvoicesByStatusAsync(string status)
    ├─ CreateInvoiceAsync(Invoice invoice)
    ├─ UpdateInvoiceAsync(Invoice invoice)
    ├─ DeleteInvoiceAsync(int id)
    └─ GetTotalRevenueAsync()
                │
                ▼
          InvoiceRepository
          (Uses Dapper with Maps)
```

### Data Model
```
Invoice (1) ──── (N) InvoiceItem
    │
    ├─ Id (PK)
    ├─ CustomerId
    ├─ CustomerName
    ├─ InvoiceDate
    ├─ DueDate
    ├─ SubTotal
    ├─ TaxAmount
    ├─ TotalAmount
    ├─ Status (Draft|Issued|Paid|Overdue)
    └─ Items: List<InvoiceItem>
```

## API Endpoints

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/api/invoices` | Get all invoices |
| GET | `/api/invoices/{id}` | Get specific invoice |
| GET | `/api/invoices/customer/{customerId}` | Filter by customer |
| GET | `/api/invoices/status/{status}` | Filter by status |
| GET | `/api/invoices/revenue/total` | Calculate total revenue |
| POST | `/api/invoices` | Create invoice |
| PUT | `/api/invoices/{id}` | Update invoice |
| DELETE | `/api/invoices/{id}` | Delete invoice |

## Database Schema

### Invoices Table
```sql
CREATE TABLE Invoices (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CustomerId INT NOT NULL,
    CustomerName NVARCHAR(255) NOT NULL,
    InvoiceDate DATETIME NOT NULL,
    DueDate DATETIME NOT NULL,
    SubTotal DECIMAL(18, 2) NOT NULL,
    TaxAmount DECIMAL(18, 2) NOT NULL,
    TotalAmount DECIMAL(18, 2) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    Description NVARCHAR(MAX),
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NOT NULL
)
```

### InvoiceItems Table
```sql
CREATE TABLE InvoiceItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    InvoiceId INT NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL,
    TotalPrice DECIMAL(18, 2) NOT NULL,
    CreatedAt DATETIME NOT NULL,
    FOREIGN KEY (InvoiceId) REFERENCES Invoices(Id) ON DELETE CASCADE
)
```

## Testing the System

### Method 1: VS Code REST Client
1. Open `InvoiceSystem.http`
2. Click "Send Request" above each endpoint
3. View response in the output panel

### Method 2: Postman
1. Create new requests for each endpoint
2. Use JSON body for POST/PUT operations
3. Example request body in `InvoiceSystem.http`

### Method 3: Swagger UI
1. Run the application
2. Navigate to `https://localhost:5001/swagger`
3. Test endpoints directly from browser

### Method 4: Unit Tests
1. Run tests: `dotnet test`
2. View test examples in `InvoiceRepositoryTests.cs`

## Sample API Requests

### Create Invoice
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
  "description": "Monthly invoice",
  "items": [
    {
      "description": "Service Fee",
      "quantity": 1,
      "unitPrice": 1000.00,
      "totalPrice": 1000.00
    }
  ]
}
```

### Get Invoices by Status
```http
GET /api/invoices/status/Paid
```

### Update Invoice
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
  "description": "Monthly invoice"
}
```

## Project Structure

```
genocs-dapper/
├── src/
│   ├── db/
│   │   └── InvoiceSystem.sql
│   └── Genocs.Dapper.Demo/
│       ├── Models/
│       │   ├── Invoice.cs
│       │   ├── InvoiceItem.cs
│       │   ├── Book.cs
│       │   ├── Customer.cs
│       │   ├── Genre.cs
│       │   ├── Order.cs
│       │   └── OrderItem.cs
│       ├── Data/
│       │   ├── DapperContext.cs
│       │   └── Maps/
│       │       ├── DapperMapRegistry.cs
│       │       ├── InvoiceMap.cs
│       │       └── InvoiceItemMap.cs
│       ├── Repositories/
│       │   ├── IInvoiceRepository.cs
│       │   ├── InvoiceRepository.cs
│       │   ├── IBookRepository.cs
│       │   ├── BookRepository.cs
│       │   ├── IOrderRepository.cs
│       │   └── OrderRepository.cs
│       ├── Controllers/
│       │   ├── InvoicesController.cs
│       │   ├── BooksController.cs
│       │   └── OrdersController.cs
│       ├── Program.cs
│       ├── InvoiceSystem.http
│       └── appsettings.json
│   └── Genocs.Dapper.Demo.Tests/
│       └── InvoiceRepositoryTests.cs
├── INVOICE_SYSTEM_README.md
├── CUSTOM_MAP_REGISTRY_GUIDE.md
└── genocs-dapper.sln
```

## Key Design Patterns Used

✅ **Registry Pattern**: Centralized management of type handlers
✅ **Repository Pattern**: Abstract data access layer
✅ **Dependency Injection**: Constructor injection of dependencies
✅ **Unit of Work**: Transactions for multi-entity operations
✅ **Type Handler Pattern**: Dapper custom mappings
✅ **Async/Await**: Asynchronous database operations
✅ **Error Handling**: Comprehensive exception management

## Best Practices Implemented

✅ Separation of Concerns (Models, Data, Repositories, Controllers)
✅ Async/Await for all I/O operations
✅ Parameterized queries to prevent SQL injection
✅ Transaction support for data consistency
✅ XML documentation comments
✅ Custom type handlers for complex mappings
✅ Database indexing for performance
✅ Nullable reference types for null safety
✅ Dependency Injection container integration
✅ Comprehensive error handling

## Next Steps

1. **Run the Database Script**
   - Execute `InvoiceSystem.sql` in SQL Server

2. **Update Connection String**
   - Modify `appsettings.json` with your database details

3. **Build and Run**
   - `dotnet build` and `dotnet run`

4. **Test Endpoints**
   - Use VS Code REST Client or Postman

5. **Explore the Code**
   - Review the implementations for understanding the patterns

6. **Extend the System**
   - Add more models and corresponding type handlers
   - Implement additional repositories
   - Create more API endpoints

## Documentation Files

- **INVOICE_SYSTEM_README.md** - Complete system overview and usage guide
- **CUSTOM_MAP_REGISTRY_GUIDE.md** - Detailed implementation guide and patterns
- **This File** - Quick reference and setup instructions

## Support & Troubleshooting

### Common Issues

**Connection String Not Found**
- Verify `appsettings.json` has correct connection string
- Check SQL Server is running and accessible

**Tables Not Created**
- Execute `InvoiceSystem.sql` before running application
- Verify SQL script executed without errors

**Type Handler Not Registered**
- Ensure `DapperMapRegistry.RegisterMaps()` called in `Program.cs`
- Check it's called before `app.Build()`

**Null Reference in Parse()**
- Verify null checks in custom type handlers
- Check `Parse()` handles `DBNull.Value`

## Performance Tips

1. Use async operations throughout
2. Implement database indexing (already done in script)
3. Use parameterized queries (done by Dapper)
4. Leverage connection pooling (default in SqlConnection)
5. Consider caching frequently accessed data
6. Use database views for complex aggregations

## Production Considerations

- Add request validation (FluentValidation)
- Implement authentication/authorization
- Add comprehensive logging (Serilog)
- Implement caching strategy (Redis)
- Add API rate limiting
- Implement API versioning
- Add automated testing (xUnit + Reqnroll)
- Set up CI/CD pipeline
- Monitor application health

## Summary

You now have a complete, professional invoice management system with:
- ✅ Custom Dapper map registry pattern
- ✅ Repository layer with complex queries
- ✅ RESTful API with Swagger support
- ✅ Database schema with sample data
- ✅ Unit test examples
- ✅ Comprehensive documentation
- ✅ HTTP testing file
- ✅ Production-ready code quality

All files are integrated and ready to use!
