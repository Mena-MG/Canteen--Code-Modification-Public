namespace canteenSYS.Repos.Interfaces
{
    using System.Linq.Expressions;

    public interface IGenericRepository<T> where T : class
    {
        Task<List<T>> GetAll();
        Task<T> GetById(int id);



        //IQueryable<T> Query();


        Task Add(T entity);
        Task Update(T entity);
        Task Delete(T entity);
        Task SaveChangesAsync();
    }
}
