using SimpleCrud.Models.Context;
using SimpleCrud.Models.Requests.Users;
using SimpleCrud.Models.Responses.Users;
using System.Collections;

namespace SimpleCrud.Services
{
    public interface IUserService
    {
        public Task<IEnumerable<UserReadResponse>> GetUsers();

        public Task<UserReadResponse> GetUser(int id);

        public Task<UserAddResponse> CreateUser(UserAddRequest request);

        public Task<UserUpdateResponse> UpdateUser(int id, UserUpdateRequest request);

        public Task<UserDeleteResponse> DeleteUser(int id);

    }
}
