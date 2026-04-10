namespace P7CreateRestApi.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task Add(T entity);
        Task<List<T>> FindAll();
        Task<T?> FindById(int id);
        Task Update(int id, T entity);
        Task Delete(int id);
    }
}