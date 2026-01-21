using Dapper;
using Genocs.DapperDemo.Domain.Data;
using Genocs.DapperDemo.Domain.Models;

namespace Genocs.DapperDemo.Domain.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly DapperContext _context;

    public InvoiceRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Invoice>> GetAllInvoicesAsync()
    {
        var query = @"
            SELECT i.*, ii.* 
            FROM Invoices i 
            LEFT JOIN InvoiceItems ii ON i.Id = ii.InvoiceId
            ORDER BY i.InvoiceDate DESC";

        using var connection = _context.CreateConnection();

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
                {
                    currentInvoice.Items.Add(invoiceItem);
                }

                return currentInvoice;
            },
            splitOn: "Id"
        );

        return invoiceDictionary.Values;
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(int id)
    {
        var query = @"
            SELECT i.*, ii.* 
            FROM Invoices i 
            LEFT JOIN InvoiceItems ii ON i.Id = ii.InvoiceId
            WHERE i.Id = @Id
            ORDER BY ii.Id";

        using var connection = _context.CreateConnection();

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
                {
                    currentInvoice.Items.Add(invoiceItem);
                }

                return currentInvoice;
            },
            new { Id = id },
            splitOn: "Id"
        );

        return invoiceDictionary.Values.FirstOrDefault();
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesByCustomerIdAsync(int customerId)
    {
        var query = @"
            SELECT i.*, ii.* 
            FROM Invoices i 
            LEFT JOIN InvoiceItems ii ON i.Id = ii.InvoiceId
            WHERE i.CustomerId = @CustomerId
            ORDER BY i.InvoiceDate DESC";

        using var connection = _context.CreateConnection();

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
                {
                    currentInvoice.Items.Add(invoiceItem);
                }

                return currentInvoice;
            },
            new { CustomerId = customerId },
            splitOn: "Id"
        );

        return invoiceDictionary.Values;
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesByStatusAsync(string status)
    {
        var query = @"
            SELECT i.*, ii.* 
            FROM Invoices i 
            LEFT JOIN InvoiceItems ii ON i.Id = ii.InvoiceId
            WHERE i.Status = @Status
            ORDER BY i.InvoiceDate DESC";

        using var connection = _context.CreateConnection();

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
                {
                    currentInvoice.Items.Add(invoiceItem);
                }

                return currentInvoice;
            },
            new { Status = status },
            splitOn: "Id"
        );

        return invoiceDictionary.Values;
    }

    public async Task<int> CreateInvoiceAsync(Invoice invoice)
    {
        var insertInvoiceSql = @"
            INSERT INTO Invoices (CustomerId, CustomerName, InvoiceDate, DueDate, SubTotal, TaxAmount, TotalAmount, Status, Description) 
            VALUES (@CustomerId, @CustomerName, @InvoiceDate, @DueDate, @SubTotal, @TaxAmount, @TotalAmount, @Status, @Description);
            SELECT CAST(SCOPE_IDENTITY() as int)";

        var insertItemSql = @"
            INSERT INTO InvoiceItems (InvoiceId, Description, Quantity, UnitPrice, TotalPrice)
            VALUES (@InvoiceId, @Description, @Quantity, @UnitPrice, @TotalPrice)";

        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var invoiceId = await connection.ExecuteScalarAsync<int>(
                insertInvoiceSql,
                invoice,
                transaction
            );

            foreach (var item in invoice.Items)
            {
                item.InvoiceId = invoiceId;
                await connection.ExecuteAsync(insertItemSql, item, transaction);
            }

            transaction.Commit();
            return invoiceId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateInvoiceAsync(Invoice invoice)
    {
        var updateInvoiceSql = @"
            UPDATE Invoices 
            SET CustomerId = @CustomerId, 
                CustomerName = @CustomerName, 
                InvoiceDate = @InvoiceDate, 
                DueDate = @DueDate, 
                SubTotal = @SubTotal, 
                TaxAmount = @TaxAmount, 
                TotalAmount = @TotalAmount, 
                Status = @Status, 
                Description = @Description
            WHERE Id = @Id";

        using var connection = _context.CreateConnection();
        var result = await connection.ExecuteAsync(updateInvoiceSql, invoice);
        return result > 0;
    }

    public async Task<bool> DeleteInvoiceAsync(int id)
    {
        var deleteItemsSql = "DELETE FROM InvoiceItems WHERE InvoiceId = @Id";
        var deleteInvoiceSql = "DELETE FROM Invoices WHERE Id = @Id";

        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(deleteItemsSql, new { Id = id }, transaction);
            var result = await connection.ExecuteAsync(deleteInvoiceSql, new { Id = id }, transaction);
            transaction.Commit();
            return result > 0;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        var query = "SELECT SUM(TotalAmount) FROM Invoices WHERE Status = 'Paid'";
        using var connection = _context.CreateConnection();
        var result = await connection.ExecuteScalarAsync<decimal?>(query);
        return result ?? 0m;
    }
}
