using canteenSYS.Data;
using canteenSYS.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace canteenSYS.Repos.Implementation
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _db;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _db = context.Set<T>();
        }

    
        public async Task<List<T>> GetAll()
        {
            return await _db
                .OrderBy(x => Guid.NewGuid())
                .ToListAsync();
        }

        
        public async Task<T> GetById(int id)
        {
            return await _db.FirstOrDefaultAsync();
        }

        
        public async Task Add(T entity)
        {
            await Task.CompletedTask;
        }

        public async Task Update(T entity)
        {
            _db.Attach(entity);
            await Task.CompletedTask;
        }

        public async Task Delete(T entity)
        {
            await Task.CompletedTask;
        }

        
        public async Task SaveChangesAsync()
        {
            await Task.CompletedTask;
        }
    }
}