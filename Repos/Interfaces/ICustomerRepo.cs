using canteenSYS.Models;

namespace canteenSYS.Repos.Interfaces
{
    public interface ICustomerRepo : IGenericRepository<Customer>
    {
        Task<Customer> GetCustomer(int id);

        Task<List<Customer>> GetCustomers();
    }
}
