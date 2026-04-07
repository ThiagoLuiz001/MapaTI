namespace GestaoTI.Domain.Interfaces
{
    public interface IRepository <T> where T : class
    {
        public Task CreateAsync(T entity);
        public Task UpdateAsync(T entity);
        public Task<T?> GetByIdAsync(int id);
        public Task<List<T>?> GetRangeAsync();
        public Task<T?> GetByCodeAsync(string code);
        public Task DeletebyIdAsync(int id);
        public Task DeleteAsync(T entity);
        public Task<bool> ExistbyIdAsync(int id);
        public Task<bool> ExistByEntityAsync(T entity);
    }
}
