using Dapper;
using Genocs.DapperDemo.Domain.Data;
using Genocs.DapperDemo.Domain.Models;

namespace Genocs.DapperDemo.Domain.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DapperContext _context;

    public OrderRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        var query = @"
                SELECT o.*, oi.* 
                FROM Orders o 
                LEFT JOIN OrderItems oi ON o.Id = oi.OrderId";

        using var connection = _context.CreateConnection();
        
        var orderDictionary = new Dictionary<int, Order>();

        var orders = await connection.QueryAsync<Order, OrderItem, Order>(
            query,
            (order, orderItem) =>
            {
                if (!orderDictionary.TryGetValue(order.Id, out var currentOrder))
                {
                    currentOrder = order;
                    orderDictionary.Add(currentOrder.Id, currentOrder);
                }

                if (orderItem != null)
                {
                    currentOrder.Items.Add(orderItem);
                }

                return currentOrder;
            },
            splitOn: "Id"
        );

        return orderDictionary.Values;
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
         var query = @"
                SELECT o.*, oi.* 
                FROM Orders o 
                LEFT JOIN OrderItems oi ON o.Id = oi.OrderId
                WHERE o.Id = @Id";

        using var connection = _context.CreateConnection();
        
        var orderDictionary = new Dictionary<int, Order>();

        var orders = await connection.QueryAsync<Order, OrderItem, Order>(
            query,
            (order, orderItem) =>
            {
                if (!orderDictionary.TryGetValue(order.Id, out var currentOrder))
                {
                    currentOrder = order;
                    orderDictionary.Add(currentOrder.Id, currentOrder);
                }

                if (orderItem != null)
                {
                    currentOrder.Items.Add(orderItem);
                }

                return currentOrder;
            },
            new { Id = id },
            splitOn: "Id"
        );

        return orderDictionary.Values.FirstOrDefault();
    }

    public async Task<int> CreateOrderAsync(Order order)
    {
        var insertOrderSql = @"
                INSERT INTO Orders (CustomerId, OrderDate, TotalAmount) 
                VALUES (@CustomerId, @OrderDate, @TotalAmount);
                SELECT CAST(SCOPE_IDENTITY() as int)";

        var insertItemSql = @"
                INSERT INTO OrderItems (OrderId, BookId, Quantity, UnitPrice)
                VALUES (@OrderId, @BookId, @Quantity, @UnitPrice)";

        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var orderId = await connection.QuerySingleAsync<int>(insertOrderSql, order, transaction);

            if (order.Items != null && order.Items.Any())
            {
                foreach(var item in order.Items)
                {
                    item.OrderId = orderId;
                }
                await connection.ExecuteAsync(insertItemSql, order.Items, transaction);
            }

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
