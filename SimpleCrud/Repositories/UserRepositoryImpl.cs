using Microsoft.EntityFrameworkCore;
using SimpleCrud.Models.Context;
using SimpleCrud.Models.Entities;
using System.Security.Cryptography.X509Certificates;

namespace SimpleCrud.Repositories
{
    public class UserRepositoryImpl : IUserRepository<User>
    {

        private StoreContext _storeContext;

        public UserRepositoryImpl(StoreContext context)
        {
            _storeContext = context;
        }
        public Task Add(User entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(User entity)
        {
            _storeContext.Users.Remove(entity);
        }

        public async Task<User> GetById(int id)
        {
            return await _storeContext.Users.FindAsync(id);
        }

        public async Task<IEnumerable<User>> GetCollection()
        {
            return await _storeContext.Users.ToListAsync();
        }

        public async Task Save()
        {
           await _storeContext.SaveChangesAsync();
        }

        public void Update(User entity)
        {

            _storeContext.Users.Attach(entity);
            _storeContext.Users.Entry(entity).State = EntityState.Modified;
            
        }
    }
}
