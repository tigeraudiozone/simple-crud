using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SimpleCrud.Mappers.PostObjectMappers.Users;
using SimpleCrud.Models.Context;
using SimpleCrud.Models.Entities;
using SimpleCrud.Models.Requests.Users;
using SimpleCrud.Models.Responses.Users;
using SimpleCrud.Repositories;
using SimpleCrud.Services;
using System.Security.Cryptography;

namespace SimpleCrud.ServiceImpls
{
    public class UserServiceImpl : IUserService
    {

        private StoreContext _storeContext;
        private IUserRepository<User> _userRepository;

        public UserServiceImpl(StoreContext storeContext, IUserRepository<User> userRepository)
        {
            _userRepository = userRepository;
            _storeContext = storeContext;
        }


        public async Task<UserAddResponse> CreateUser(UserAddRequest request)
        {
            var userEntity = UserMapper.UserAddRequestToEntity(request);

            await _userRepository.Add(userEntity);
            await _userRepository.Save();

            var userResponse = UserMapper.UserEntityToAddResponse(userEntity);

            return userResponse;
        }

        public async Task<UserDeleteResponse> DeleteUser(int id)
        {
            var userRetrieved = await _userRepository.GetById(id);
            if(userRetrieved != null)
            {
                _userRepository.Delete(userRetrieved);
                await _userRepository.Save();
                return UserMapper.UserEntityToDeleteResponse(userRetrieved);
            }
            return null;
        }

        public async Task<UserReadResponse> GetUser(int id)
        {
            var userRetrieved = await _userRepository.GetById(id);

            if (userRetrieved != null)
            {
                var userResult = UserMapper.UserEntityToReadResponse(userRetrieved);
                return userResult;
            }

            return null;
        }

        public async Task<IEnumerable<UserReadResponse>> GetUsers()
        {
            var userCollection = await _userRepository.GetCollection();

            return userCollection.Select(x => UserMapper.UserEntityToReadResponse(x));
        }

        public async Task<UserUpdateResponse> UpdateUser(int id, UserUpdateRequest request)
        {
            var userRetrieved = await _userRepository.GetById(id);

            if (userRetrieved != null)
            {
                userRetrieved.Email = request.Email;
                userRetrieved.Name = request.Name;
                userRetrieved.Password = request.Password;

                _userRepository.Update(userRetrieved);
                await _userRepository.Save();

                var userResponse = UserMapper.userEntityToUpdateResponse(userRetrieved);

                return userResponse;
            }

            return null;
        }
    }
}
