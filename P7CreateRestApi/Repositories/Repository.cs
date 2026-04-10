using P7CreateRestApi.Data;
using Microsoft.EntityFrameworkCore;

namespace P7CreateRestApi.Repositories
{
        public class Repository<T> : IRepository<T> where T : class

        {
            protected readonly LocalDbContext _dbContext;

            public Repository(LocalDbContext dbContext)
            {
                _dbContext = dbContext;
            }

            public async Task Add(T entity)
            {
                _dbContext.Set<T>().Add(entity);
                await _dbContext.SaveChangesAsync();
            }

            public async Task<List<T>> FindAll()
            {
                return await _dbContext.Set<T>().ToListAsync();
            }

            public async Task<T?> FindById(int id)
            {
                return await _dbContext.Set<T>().FindAsync(id);
            }

            public async Task Update(int id, T entity)
            {
                _dbContext.Set<T>().Update(entity);
                await _dbContext.SaveChangesAsync();
            }

            public async Task Delete(int id)
            {
                var entity = await FindById(id);
                if (entity == null) throw new KeyNotFoundException($"Entité {typeof(T).Name} avec l'id {id} introuvable.");

                _dbContext.Set<T>().Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }
}
