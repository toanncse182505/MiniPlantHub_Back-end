using Microsoft.EntityFrameworkCore;
using MiniPlantHub.Data;
using MiniPlantHub.Data.Entities;

namespace MiniPlantHub.Repositories.Orders;

public class OrderRepository : IOrderRepository
{
    private readonly PlantDbContext _context;

    public OrderRepository(PlantDbContext context)
    {
        _context = context;
    }

    public async Task<Order> GetByIdAsync(int id)
    {
        return await _context.Orders.FindAsync(id);
    }

    public async Task<Order> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .ThenInclude(p => p.ProductImages.Where(img => img.IsPrimary))
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<Order>> GetByUserIdAsync(int userId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order> AddAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<string> GenerateOrderNumberAsync()
    {
        var today = DateTime.UtcNow.Date; 
        var datePrefix = today.ToString("yyyyMMdd");
            
        var count = await _context.Orders
            .Where(o => o.OrderDate.Date == today)
            .CountAsync();

        return $"ORD-{datePrefix}-{count + 1:D4}";
    }
}