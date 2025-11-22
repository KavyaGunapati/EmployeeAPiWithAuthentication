using Microsoft.EntityFrameworkCore;
using EmployeeManagerAPI.Interfaces.IGenericRepository;
using EmployeeManagerAPI.DataAccess.Context;


namespace EmployeeManagerAPI.DataAccess.Repositories
{
    public class BaseRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly EmployeeManagerAppDbContext _context;
     
        public BaseRepository(EmployeeManagerAppDbContext context)
        {
            _context = context;

        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
