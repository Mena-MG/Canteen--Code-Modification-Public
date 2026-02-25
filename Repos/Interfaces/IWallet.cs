using canteenSYS.Models;

namespace canteenSYS.Repos.Interfaces
{
    public interface IWalletRepo : IGenericRepository<Wallet>
    {
        public Task<List<Wallet>> GetWallets();
        public Task<Wallet> GetWalletByCustomerId(int id);
        public Task<Wallet> GetWallet(int id);

    }
}
