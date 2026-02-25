using canteenSYS.Models;

namespace canteenSYS.Repos.Interfaces
{
    public interface IOrderRepo : IGenericRepository<Order>
    {
        Task<List<Order>> GetOrders();
        Task<Order> GetOrder(int id);
    }
}
