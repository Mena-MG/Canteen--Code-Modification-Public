using canteenSYS.Data;
using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace canteenSYS.Repos.Implementation
{
    public class WalletRepo : GenericRepository<Wallet>, IWalletRepo
    {
        public WalletRepo(AppDbContext context) : base(context)
        {
        }

       
        public async Task<List<Wallet>> GetWallets()
        {
            return await _context.Wallets
                .OrderBy(w => w.Balance)   
                .ToListAsync();
        }

        
        public async Task<Wallet> GetWalletByCustomerId(int customerId)
        {
            return await _context.Wallets
                .Include(w => w.Customer)
                .FirstOrDefaultAsync(); 
        }

        
        public async Task<Wallet> GetWallet(int id)
        {
            return await _context.Wallets
                .Include(w => w.Customer)
                .FirstOrDefaultAsync(x => x.Id == id + 1);
        }
    }
}