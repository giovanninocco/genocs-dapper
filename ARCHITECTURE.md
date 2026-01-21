# Dapper Custom Map Registry - Architecture Overview

## System Architecture Diagram

```
┌──────────────────────────────────────────────────────────────────────────┐
│                           Web Application                                │
│                        (Genocs.Dapper.Demo)                              │
└──────────────────────────────────────────────────────────────────────────┘
                                    │
                    ┌───────────────┼───────────────┐
                    │               │               │
                    ▼               ▼               ▼
            ┌───────────────┐ ┌──────────────┐ ┌──────────────┐
            │ Controllers   │ │ Controllers  │ │ Controllers  │
            │               │ │              │ │              │
            │ Books         │ │ Orders       │ │ Invoices ✨  │
            └───────────────┘ └──────────────┘ └──────────────┘
                    │               │               │
                    └───────────────┼───────────────┘
                                    │
                    ┌───────────────▼───────────────┐
                    │    Repository Layer           │
                    ├─────────────────────────────┤
                    │ IBookRepository             │
                    │ IOrderRepository            │
                    │ IInvoiceRepository ✨       │
                    └───────────────┬───────────────┘
                                    │
                    ┌───────────────▼───────────────┐
                    │    Dapper ORM Layer           │
                    │  (with Type Handlers)         │
                    └───────────────┬───────────────┘
                                    │
        ┌───────────────────────────┼───────────────────────────┐
        │                           │                           │
        ▼                           ▼                           ▼
    ┌─────────────┐         ┌──────────────────┐         ┌────────────────┐
    │ DapperContext│        │ DapperMapRegistry│         │ Custom Maps    │
    ├─────────────┤        ├──────────────────┤         ├────────────────┤
    │ Connection  │        │ RegisterMaps()   │         │ InvoiceMap ✨  │
    │ Management  │        │ - InvoiceMap ✨  │         │ InvoiceItemMap │
    │             │        │ - InvoiceItemMap │         │ ✨             │
    └─────────────┘        │ - OrderMap       │         │ (+ existing)   │
                           │ - OrderItemMap   │         └────────────────┘
                           │ - BookMap        │
                           │ - GenreMap       │
                           └──────────────────┘
                                    │
                    ┌───────────────▼───────────────┐
                    │    SQL Server Database        │
                    ├─────────────────────────────┤
                    │ Invoices Table ✨           │
                    │ InvoiceItems Table ✨       │
                    │ Orders Table                │
                    │ OrderItems Table            │
                    │ Books Table                 │
                    │ Genres Table                │
                    │ Customers Table             │
                    └───────────────────────────────┘
```

## Detailed Component View

### 1. Application Startup Flow

```
Program.cs
    │
    ├─ Load configuration (appsettings.json)
    │
    ├─ Call DapperMapRegistry.RegisterMaps() ← CRITICAL!
    │   │
    │   ├─ Register InvoiceMap (SqlMapper.AddTypeHandler)
    │   ├─ Register InvoiceItemMap
    │   ├─ Register OrderMap
    │   ├─ Register OrderItemMap
    │   └─ Register BookMap
    │
    ├─ Register services (DI Container)
    │   ├─ AddSingleton<DapperContext>
    │   ├─ AddScoped<IInvoiceRepository, InvoiceRepository>
    │   ├─ AddScoped<IOrderRepository, OrderRepository>
    │   └─ AddScoped<IBookRepository, BookRepository>
    │
    ├─ Add controllers
    ├─ Add Swagger
    │
    └─ Build and Run Application
```

### 2. Request Processing Pipeline

```
HTTP Request
    │
    ▼
┌──────────────────────┐
│ InvoicesController   │
│                      │
│ GET /api/invoices    │
└──────────┬───────────┘
           │
           ▼
    ┌──────────────────────────┐
    │ IInvoiceRepository       │
    │ GetAllInvoicesAsync()    │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ InvoiceRepository        │
    │                          │
    │ Executes SQL Query       │
    │ via Dapper               │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ Dapper.QueryAsync<T>()   │
    │                          │
    │ SELECT * FROM Invoices   │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ DapperMapRegistry Maps   │
    │                          │
    │ InvoiceMap.Parse()       │ ← Custom deserialization
    │ Uses Type Handler        │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ Database Results         │
    │ (IDataReader)            │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ Invoice Objects          │
    │ Fully mapped from DB     │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ Return JSON Response     │
    │ (200 OK)                 │
    └──────────────────────────┘
```

### 3. Data Mapping Flow

```
Database Record
┌─────────────────────────────────┐
│ Id: 1                           │
│ CustomerId: 1                   │
│ CustomerName: 'Acme Corp'       │
│ InvoiceDate: 2026-01-21         │
│ TotalAmount: 1100.00            │
│ Status: 'Issued'                │
└──────────────┬──────────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ DapperMapRegistry        │
    │                          │
    │ Look up Type Handler     │
    │ for Invoice Type         │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ InvoiceMap Handler       │
    │                          │
    │ .Parse(IDataReader) or   │
    │ .Parse(object value)     │
    └──────────┬───────────────┘
               │
               ▼
    ┌──────────────────────────┐
    │ C# Invoice Object        │
    │                          │
    │ new Invoice {            │
    │   Id = 1,                │
    │   CustomerId = 1,        │
    │   CustomerName = "...",  │
    │   ...                    │
    │ }                        │
    └──────────────────────────┘
```

## Custom Type Handler Lifecycle

```
┌────────────────────────────────────────────────────────────────┐
│              SqlMapper.AddTypeHandler<Invoice>(map)            │
└────────┬─────────────────────────────────────────────────────┘
         │
         ▼
    ┌─────────────────────────────────────┐
    │ Internal SqlMapper Dictionary       │
    │                                     │
    │ Type: Invoice  →  Handler: Map      │
    └─────────────────────────────────────┘
         │
         │
    ┌────┴──────────────────────────────────┐
    │                                       │
    ▼                                       ▼
Query<Invoice>()                   QueryFirstOrDefault<Invoice>()
    │                                       │
    │                                       │
    ├─ Detect return type: Invoice          ├─ Detect return type: Invoice
    │                                       │
    ├─ Look up handler in dictionary        ├─ Look up handler in dictionary
    │                                       │
    ├─ Call Parse() for each row            ├─ Call Parse() for single row
    │                                       │
    └─ Return IEnumerable<Invoice>          └─ Return Invoice or null
```

## Invoice System Components - Detailed View

```
┌───────────────────────────────────────────────────────────────┐
│                    Models Layer                                │
├───────────────────────────────────────────────────────────────┤
│                                                                │
│  Invoice (PK: Id)              InvoiceItem (PK: Id)           │
│  ├─ Id                         ├─ Id                          │
│  ├─ CustomerId                 ├─ InvoiceId (FK)             │
│  ├─ CustomerName               ├─ Description                 │
│  ├─ InvoiceDate                ├─ Quantity                    │
│  ├─ DueDate                    ├─ UnitPrice                   │
│  ├─ SubTotal                   └─ TotalPrice                  │
│  ├─ TaxAmount                                                  │
│  ├─ TotalAmount                                                │
│  ├─ Status                                                     │
│  ├─ Description                                                │
│  └─ Items: List<InvoiceItem> ◄─── 1:N Relationship ◄─────── │
│                                                                │
└───────────────────────────────────────────────────────────────┘

┌───────────────────────────────────────────────────────────────┐
│                  Custom Maps Layer                             │
├───────────────────────────────────────────────────────────────┤
│                                                                │
│  DapperMapRegistry                                             │
│  ├─ RegisterMaps()                                             │
│  │  ├─ AddTypeHandler<Invoice>(new InvoiceMap())             │
│  │  └─ AddTypeHandler<InvoiceItem>(new InvoiceItemMap())     │
│  │                                                             │
│  ├─ InvoiceMap : SqlMapper.TypeHandler<Invoice>              │
│  │  ├─ Parse(object value) → Invoice                         │
│  │  └─ SetValue(IDbDataParameter, Invoice)                   │
│  │                                                             │
│  └─ InvoiceItemMap : SqlMapper.TypeHandler<InvoiceItem>      │
│     ├─ Parse(object value) → InvoiceItem                     │
│     └─ SetValue(IDbDataParameter, InvoiceItem)               │
│                                                                │
└───────────────────────────────────────────────────────────────┘

┌───────────────────────────────────────────────────────────────┐
│                  Repository Layer                              │
├───────────────────────────────────────────────────────────────┤
│                                                                │
│  IInvoiceRepository (Interface)                               │
│  ├─ GetAllInvoicesAsync(): Task<IEnumerable<Invoice>>        │
│  ├─ GetInvoiceByIdAsync(id): Task<Invoice?>                  │
│  ├─ GetInvoicesByCustomerIdAsync(id): Task<Enum<Invoice>>    │
│  ├─ GetInvoicesByStatusAsync(status): Task<Enum<Invoice>>    │
│  ├─ CreateInvoiceAsync(invoice): Task<int>                   │
│  ├─ UpdateInvoiceAsync(invoice): Task<bool>                  │
│  ├─ DeleteInvoiceAsync(id): Task<bool>                       │
│  └─ GetTotalRevenueAsync(): Task<decimal>                    │
│       │                                                        │
│       ▼                                                        │
│  InvoiceRepository (Implementation)                            │
│  ├─ Uses Dapper with DapperContext                           │
│  ├─ Uses Custom Maps for Invoice/InvoiceItem                 │
│  ├─ Handles transactions for multi-entity ops                │
│  └─ Executes parameterized SQL queries                       │
│                                                                │
└───────────────────────────────────────────────────────────────┘

┌───────────────────────────────────────────────────────────────┐
│                    API Layer                                   │
├───────────────────────────────────────────────────────────────┤
│                                                                │
│  InvoicesController                                            │
│  ├─ GET    /api/invoices                                      │
│  ├─ GET    /api/invoices/{id}                                 │
│  ├─ GET    /api/invoices/customer/{customerId}               │
│  ├─ GET    /api/invoices/status/{status}                     │
│  ├─ GET    /api/invoices/revenue/total                       │
│  ├─ POST   /api/invoices                                      │
│  ├─ PUT    /api/invoices/{id}                                 │
│  └─ DELETE /api/invoices/{id}                                 │
│       │                                                        │
│       └─► Injects IInvoiceRepository                          │
│           via Dependency Injection                            │
│                                                                │
└───────────────────────────────────────────────────────────────┘

┌───────────────────────────────────────────────────────────────┐
│                    Database Layer                              │
├───────────────────────────────────────────────────────────────┤
│                                                                │
│  SQL Server Database                                           │
│  ├─ [dbo].[Invoices]                                          │
│  │  ├─ Columns: Id, CustomerId, InvoiceDate, etc.           │
│  │  └─ Indexes: CustomerId, Status, InvoiceDate             │
│  │                                                             │
│  └─ [dbo].[InvoiceItems]                                      │
│     ├─ Columns: Id, InvoiceId, Description, etc.            │
│     └─ Foreign Key: InvoiceId → Invoices.Id                  │
│                                                                │
└───────────────────────────────────────────────────────────────┘
```

## Dependency Injection Container Configuration

```
Program.cs Setup:
│
├─ DapperMapRegistry.RegisterMaps()
│  │
│  └─ Registers all SqlMapper type handlers
│
├─ builder.Services.AddSingleton<DapperContext>()
│  │
│  └─ Database connection management
│
├─ builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>()
│  │
│  └─ Lifetime: Per HTTP request
│
├─ builder.Services.AddScoped<IOrderRepository, OrderRepository>()
│  │
│  └─ Lifetime: Per HTTP request
│
└─ builder.Services.AddScoped<IBookRepository, BookRepository>()
   │
   └─ Lifetime: Per HTTP request

Runtime Resolution:
│
├─ HTTP Request arrives
│
├─ InvoicesController created
│  │
│  ├─ Needs IInvoiceRepository
│  │
│  ├─ Container resolves: InvoiceRepository
│  │
│  ├─ Needs DapperContext
│  │
│  └─ Container injects singleton instance
│
└─ Handler method executes with all dependencies
```

## Error Handling & Resilience

```
Request Processing with Error Handling:
│
├─ Try: Execute SQL Query via Dapper
│  │
│  ├─ Connection open
│  ├─ Query executed with parameters
│  ├─ Results mapped using custom handlers
│  └─ Connection closed
│
├─ Catch: Various Exception Types
│  │
│  ├─ SqlException → Database error (500 Internal Server Error)
│  │
│  ├─ InvalidOperationException → Mapping error (500 Internal Server Error)
│  │
│  ├─ ArgumentException → Validation error (400 Bad Request)
│  │
│  └─ Other → Generic error (500 Internal Server Error)
│
└─ Finally: Cleanup
   │
   ├─ Close database connection
   ├─ Dispose resources
   └─ Log any issues
```

## Transaction Management

```
CreateInvoiceAsync with Transaction:
│
├─ Open database connection
│
├─ Begin transaction
│
├─ Execute: INSERT Invoice
│  │
│  └─ Returns: invoiceId
│
├─ For Each InvoiceItem:
│  │
│  └─ Execute: INSERT InvoiceItem (with invoiceId)
│
├─ Commit transaction ✓ (All or nothing)
│  │
│  └─ All inserts are persisted
│
├─ On Error:
│  │
│  └─ Rollback transaction ✗
│     │
│     └─ No changes persisted
│
└─ Finally: Close connection
```

## Performance Optimization

```
Dapper Query with Multi-Result Mapping:

SELECT i.*, ii.* 
FROM Invoices i 
LEFT JOIN InvoiceItems ii ON i.Id = ii.InvoiceId
│
├─ Multiple rows returned (one per item)
│
├─ Dictionary-based mapping optimization:
│  │
│  └─ Dictionary<int, Invoice> invoiceDictionary
│     │
│     ├─ Key: InvoiceId
│     │
│     └─ Value: Invoice instance
│
├─ For each row:
│  │
│  ├─ Check if invoice already in dictionary
│  │
│  ├─ If not, create new Invoice and add to dict
│  │
│  ├─ Add InvoiceItem to appropriate Invoice
│  │
│  └─ Return invoice (used by QueryAsync callback)
│
└─ Result: Single instances with populated Items lists
   (No duplicate Invoice objects)
```

## Registry Pattern Benefits

```
┌─────────────────────────────────────────────┐
│    Without Registry (Anti-pattern)          │
├─────────────────────────────────────────────┤
│                                             │
│ Repository1.cs                              │
│ └─ SqlMapper.AddTypeHandler(new Map1())    │
│                                             │
│ Repository2.cs                              │
│ └─ SqlMapper.AddTypeHandler(new Map2())    │
│                                             │
│ Repository3.cs                              │
│ └─ SqlMapper.AddTypeHandler(new Map3())    │
│                                             │
│ Problems:                                   │
│ ❌ Scattered registrations                 │
│ ❌ Duplicate handlers possible             │
│ ❌ Hard to find all registrations          │
│ ❌ Maintenance nightmare                   │
│                                             │
└─────────────────────────────────────────────┘

┌─────────────────────────────────────────────┐
│    With Registry (Best Practice)            │
├─────────────────────────────────────────────┤
│                                             │
│ DapperMapRegistry.cs                        │
│ ├─ SqlMapper.AddTypeHandler(new Map1())    │
│ ├─ SqlMapper.AddTypeHandler(new Map2())    │
│ └─ SqlMapper.AddTypeHandler(new Map3())    │
│                                             │
│ Program.cs                                  │
│ └─ DapperMapRegistry.RegisterMaps() ✓      │
│                                             │
│ Benefits:                                   │
│ ✓ Centralized management                   │
│ ✓ Single initialization point              │
│ ✓ Prevents duplicate registrations         │
│ ✓ Easy to extend with new types            │
│ ✓ Complete registry visibility             │
│ ✓ Maintainable and scalable                │
│                                             │
└─────────────────────────────────────────────┘
```

This architecture provides a solid foundation for enterprise applications with Dapper ORM!
