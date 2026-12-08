using System.Linq.Expressions;

namespace KitapPazari.RepositoryPattern
{
    public interface IRepository<T> where T : class
    {
        // ID ile tek kayıt getir
        Task<T?> GetByIdAsync(int id);

        // Şarta uyan ilk kaydı getir
        Task<T?> GetAsync(Expression<Func<T, bool>> expression);

        // Tüm kayıtlar (sorgu olarak döner, üstüne filtre/Include eklenebilir)
        IQueryable<T> GetAll();

        // Şarta uyan kayıtlar
        IQueryable<T> GetAll(Expression<Func<T, bool>> expression);

        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}