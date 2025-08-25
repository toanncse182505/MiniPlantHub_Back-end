using MiniPlantHub.Data.Entities;

namespace MiniPlantHub.Repositories.Orders;

public interface IOrderRepository
{
    Task<Order> GetByIdAsync(int id);
    Task<Order> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
    Task<Order> AddAsync(Order order);
    Task<Order> UpdateAsync(Order order);
    Task<string> GenerateOrderNumberAsync();
}