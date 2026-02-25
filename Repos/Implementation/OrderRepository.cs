using canteenSYS.Data;
using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace canteenSYS.Repos.Implementation
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepo
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Order> GetOrder(int id)
        {
            return await _context.Orders
              .Include(x => x.OrderMenuItems)
              .ThenInclude(x => x.MenuItem)
              .Include(x => x.Customer)
              .ThenInclude(x => x.Wallet)
              .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Order>> GetOrders()
        {
            return await _context.Orders
                .Include(x => x.OrderMenuItems)
                .ThenInclude(x=>x.MenuItem)
                .Include(x => x.Customer)
                .ThenInclude(x=>x.Wallet)
                .ToListAsync();
        }
    }
}
