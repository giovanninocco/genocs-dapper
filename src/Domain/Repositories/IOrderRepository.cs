using Genocs.DapperDemo.Domain.Models;

namespace Genocs.DapperDemo.Domain.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task<Order?> GetOrderByIdAsync(int id);
    Task<int> CreateOrderAsync(Order order);
}
