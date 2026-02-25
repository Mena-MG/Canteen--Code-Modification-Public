using canteenSYS.Data;
using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace canteenSYS.Repos.Implementation
{
    public class CustomerRepo : GenericRepository<Customer>, ICustomerRepo
    {
        public CustomerRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<Customer> GetCustomer(int id)
        {
          return  await _context.Customers
                .Include(c => c.Wallet)
                .Include(c => c.Orders)
               
                .FirstOrDefaultAsync(x=> x.Id == id);

        }

        public async Task<List<Customer>> GetCustomers()
        {
            return await _context.Customers
                  .Include(c => c.Wallet)
                  .Include(c => c.Orders)
                  .ToListAsync();   
        }
    }
}
