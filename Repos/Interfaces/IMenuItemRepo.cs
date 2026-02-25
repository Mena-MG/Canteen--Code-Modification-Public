using canteenSYS.Models;

namespace canteenSYS.Repos.Interfaces
{
    public interface IMenuItemRepo : IGenericRepository<MenuItem>
    {
       public Task<IEnumerable<MenuItem>> GetMenuItems();
        public Task<MenuItem> GetMenuItem(int id);
    }
}
