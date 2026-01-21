# Dapper Custom Map Registry Implementation Guide

## Table of Contents
1. [Introduction](#introduction)
2. [What is a Custom Map Registry](#what-is-a-custom-map-registry)
3. [Why Use Custom Maps](#why-use-custom-maps)
4. [Implementation Steps](#implementation-steps)
5. [Best Practices](#best-practices)
6. [Advanced Patterns](#advanced-patterns)
7. [Troubleshooting](#troubleshooting)

## Introduction

This guide explains how to implement a **custom Dapper map registry** for managing complex object-to-database mappings in a professional C# application. We've created an invoice system demo that demonstrates these concepts in a production-ready environment.

## What is a Custom Map Registry

A custom map registry is a centralized management system for Dapper's `SqlMapper.TypeHandler<T>` registrations. It provides:

- **Single Point of Configuration**: All type handlers registered in one place
- **Reusability**: Mapping logic encapsulated and reused across the application
- **Maintainability**: Changes to mapping logic only require updates in one location
- **Extensibility**: Easy to add new type handlers without modifying existing code

### Basic Structure

```csharp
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

## Why Use Custom Maps

### Problem Statement
When using Dapper with complex types, you may encounter:

1. **Type Conversion Issues**: Database values not properly converting to C# objects
2. **Duplicate Mapping Logic**: Same conversion logic repeated across repositories
3. **Parameter Binding**: Complex types not properly serialized for database parameters
4. **Maintenance Overhead**: Changes require updates in multiple places

### Solution
Custom type handlers provide a single, maintainable location for all type-specific mapping logic.

## Implementation Steps

### Step 1: Create Your Models

Define the entities you want to map:

```csharp
public class Invoice
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public List<InvoiceItem> Items { get; set; } = [];
}

public class InvoiceItem
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

### Step 2: Create Type Handlers

Implement custom mapping logic:

```csharp
public class InvoiceMap : SqlMapper.TypeHandler<Invoice>
{
    public override Invoice Parse(object value)
    {
        if (value == null || value == DBNull.Value)
            return new Invoice();
        
        if (value is Invoice invoice)
            return invoice;
        
        throw new DataException($"Cannot convert {value.GetType()} to Invoice");
    }

    public override void SetValue(IDbDataParameter parameter, Invoice value)
    {
        parameter.Value = value ?? (object)DBNull.Value;
    }
}
```

### Step 3: Create the Registry

Centralize all registrations:

```csharp
public static class DapperMapRegistry
{
    private static bool _isRegistered = false;

    public static void RegisterMaps()
    {
        if (_isRegistered) return;

        try
        {
            SqlMapper.AddTypeHandler(new InvoiceMap());
            SqlMapper.AddTypeHandler(new InvoiceItemMap());
            _isRegistered = true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Failed to register Dapper custom type handlers", ex);
        }
    }
}
```

### Step 4: Initialize in Application Startup

Register maps in `Program.cs`:

```csharp
using Genocs.Dapper.Demo.Data.Maps;

var builder = WebApplication.CreateBuilder(args);

// Register Dapper maps BEFORE building app
DapperMapRegistry.RegisterMaps();

// ... rest of configuration
var app = builder.Build();
```

### Step 5: Use in Repositories

Utilize the registered handlers:

```csharp
public class InvoiceRepository : IInvoiceRepository
{
    private readonly DapperContext _context;

    public async Task<Invoice> GetInvoiceByIdAsync(int id)
    {
        var query = "SELECT * FROM Invoices WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Invoice>(query, new { Id = id });
    }
}
```

## Best Practices

### 1. **Thread Safety**

Use a static flag to prevent duplicate registrations:

```csharp
private static bool _isRegistered = false;

public static void RegisterMaps()
{
    if (_isRegistered) return;
    // Register maps
    _isRegistered = true;
}
```

### 2. **Error Handling**

Wrap registration in try-catch:

```csharp
try
{
    SqlMapper.AddTypeHandler(new MyCustomMap());
}
catch (Exception ex)
{
    throw new InvalidOperationException(
        "Failed to register custom type handler", ex);
}
```

### 3. **Null Handling**

Always handle null values gracefully:

```csharp
public override TResult Parse(object value)
{
    if (value == null || value == DBNull.Value)
        return new TResult();
    
    // ... conversion logic
}

public override void SetValue(IDbDataParameter parameter, TResult value)
{
    parameter.Value = value ?? (object)DBNull.Value;
}
```

### 4. **Separation of Concerns**

Keep maps in a dedicated folder:

```
Data/
├── DapperContext.cs
└── Maps/
    ├── DapperMapRegistry.cs
    ├── InvoiceMap.cs
    └── InvoiceItemMap.cs
```

### 5. **Minimal Responsibility**

Each handler should only handle one type:

```csharp
// ✓ Good - Single responsibility
public class InvoiceMap : SqlMapper.TypeHandler<Invoice>
{
    // Only handles Invoice mapping
}

// ✗ Bad - Multiple responsibilities
public class GeneralMap : SqlMapper.TypeHandler<object>
{
    // Tries to handle all types
}
```

### 6. **Documentation**

Include XML documentation:

```csharp
/// <summary>
/// Custom Dapper type handler for Invoice mapping
/// </summary>
public class InvoiceMap : SqlMapper.TypeHandler<Invoice>
{
    /// <summary>
    /// Parses a database value into an Invoice object
    /// </summary>
    /// <param name="value">The database value to parse</param>
    /// <returns>An Invoice instance</returns>
    public override Invoice Parse(object value)
    {
        // Implementation
    }

    /// <summary>
    /// Sets a parameter value for database operations
    /// </summary>
    /// <param name="parameter">The parameter to set</param>
    /// <param name="value">The Invoice value to set</param>
    public override void SetValue(IDbDataParameter parameter, Invoice value)
    {
        // Implementation
    }
}
```

## Advanced Patterns

### Pattern 1: Generic Type Handler Registry

```csharp
public static class DapperMapRegistry
{
    private static readonly Dictionary<Type, object> _handlers = [];
    private static bool _isRegistered = false;

    public static void RegisterMap<T>(SqlMapper.TypeHandler<T> handler) where T : class
    {
        SqlMapper.AddTypeHandler(handler);
        _handlers[typeof(T)] = handler;
    }

    public static void RegisterMaps()
    {
        if (_isRegistered) return;

        RegisterMap(new InvoiceMap());
        RegisterMap(new InvoiceItemMap());

        _isRegistered = true;
    }

    public static bool IsTypeHandled(Type type)
    {
        return _handlers.ContainsKey(type);
    }
}
```

### Pattern 2: Conditional Initialization

```csharp
public static class DapperMapRegistry
{
    public static void RegisterMaps(string environment = "Production")
    {
        if (_isRegistered) return;

        // Always register these
        SqlMapper.AddTypeHandler(new InvoiceMap());

        // Register debug-only handlers for development
        if (environment == "Development")
        {
            SqlMapper.AddTypeHandler(new DebugInvoiceMap());
        }

        _isRegistered = true;
    }
}
```

### Pattern 3: Async Type Handler

For operations requiring async behavior:

```csharp
public class ComplexInvoiceMap : SqlMapper.TypeHandler<Invoice>
{
    private readonly IEnrichmentService _enrichmentService;

    public ComplexInvoiceMap(IEnrichmentService enrichmentService)
    {
        _enrichmentService = enrichmentService;
    }

    public override Invoice Parse(object value)
    {
        var invoice = (Invoice)value;
        
        // Synchronous enrichment only
        // Note: Dapper TypeHandlers don't support async
        
        return invoice;
    }

    public override void SetValue(IDbDataParameter parameter, Invoice value)
    {
        parameter.Value = value;
    }
}
```

### Pattern 4: Composite Type Handler

Handle related types together:

```csharp
public static class DapperMapRegistry
{
    public static void RegisterMaps()
    {
        if (_isRegistered) return;

        // Register as a group
        RegisterInvoiceRelatedMaps();
        RegisterOrderRelatedMaps();

        _isRegistered = true;
    }

    private static void RegisterInvoiceRelatedMaps()
    {
        SqlMapper.AddTypeHandler(new InvoiceMap());
        SqlMapper.AddTypeHandler(new InvoiceItemMap());
    }

    private static void RegisterOrderRelatedMaps()
    {
        SqlMapper.AddTypeHandler(new OrderMap());
        SqlMapper.AddTypeHandler(new OrderItemMap());
    }
}
```

## Troubleshooting

### Issue: "The type X was not expected"

**Cause**: Custom handler not registered

**Solution**:
```csharp
// Verify registration is called
DapperMapRegistry.RegisterMaps();

// Check it's called before app.Build()
var app = builder.Build();
```

### Issue: Null Reference Exception in Parse()

**Cause**: Not checking for null values

**Solution**:
```csharp
public override MyType Parse(object value)
{
    if (value == null || value == DBNull.Value)
        return new MyType(); // ✓ Handle null case
    
    // ... rest of implementation
}
```

### Issue: Multiple Type Handlers for Same Type

**Cause**: Registering the same type handler twice

**Solution**:
```csharp
private static bool _isRegistered = false;

public static void RegisterMaps()
{
    if (_isRegistered) return; // ✓ Prevent duplicates
    
    SqlMapper.AddTypeHandler(new InvoiceMap());
    _isRegistered = true;
}
```

### Issue: Type Handler Not Being Called

**Cause**: Handler registered but queries not using custom type

**Solution**:
```csharp
// Use the custom type in Query<T>
var invoices = await connection.Query<Invoice>(query);

// Not just object
var objects = await connection.Query<dynamic>(query); // ✗ Won't use handler
```

## Testing Custom Maps

### Unit Test Example

```csharp
[Fact]
public void InvoiceMap_ParsesValidInvoice_Successfully()
{
    // Arrange
    var handler = new InvoiceMap();
    var testValue = new Invoice { Id = 1, CustomerName = "Test" };

    // Act
    var result = handler.Parse(testValue);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(1, result.Id);
    Assert.Equal("Test", result.CustomerName);
}

[Fact]
public void InvoiceMap_ParsesNull_ReturnsEmptyInvoice()
{
    // Arrange
    var handler = new InvoiceMap();

    // Act
    var result = handler.Parse(null);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(0, result.Id);
}
```

## Performance Considerations

1. **Registry Initialization**: Call once at startup, not per-request
2. **Handler Complexity**: Keep Parse/SetValue methods simple and fast
3. **Type Checking**: Use `is` operator rather than reflection when possible
4. **Caching**: Consider caching frequently parsed values

## Conclusion

A well-designed Dapper custom map registry provides:
- ✅ Centralized type mapping management
- ✅ Reusable mapping logic
- ✅ Improved maintainability
- ✅ Consistent error handling
- ✅ Production-ready structure

Refer to the invoice system demo for a complete, working implementation.
