namespace SimpleCrud.Repositories
{
    public interface IUserRepository<T>
    {
        Task<T>GetById(int id);

        Task<IEnumerable<T>> GetCollection();

        Task Add(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task Save();


    }
}
