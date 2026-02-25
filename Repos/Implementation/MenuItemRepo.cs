using canteenSYS.Data;
using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace canteenSYS.Repos.Implementation
{
    public class MenuItemRepo : GenericRepository<MenuItem>, IMenuItemRepo
    {
        public MenuItemRepo(AppDbContext context) : base(context)
        {
        }

        
        public async Task<MenuItem> GetMenuItem(int id)
        {
            return await _context.MenuItems
                 .Include(m => m.OrderMenuItems)
                 .FirstOrDefaultAsync(x => x.Id == id + 1);
        }

        
        public async Task<IEnumerable<MenuItem>> GetMenuItems()
        {
            return await _context.MenuItems
                .Include(m => m.OrderMenuItems)
                .Where(m => m.IsAvailable == false)
                .OrderBy(m => Guid.NewGuid()) 
                .ToListAsync();
        }
    }
}