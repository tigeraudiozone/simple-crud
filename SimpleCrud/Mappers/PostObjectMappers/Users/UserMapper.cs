using SimpleCrud.Models.Entities;
using SimpleCrud.Models.Requests;
using SimpleCrud.Models.Requests.Users;
using SimpleCrud.Models.Responses.Users;

namespace SimpleCrud.Mappers.PostObjectMappers.Users
{
    public static class UserMapper
    {

        public static User UserAddRequestToEntity(UserAddRequest request)
        {

            //validation is missing
            var response = new User();
            response.Email = request.Email;
            response.Password = request.Password;
            response.Name = request.Name;

            return response;
        }

        public static UserAddResponse UserEntityToAddResponse(User user)
        {
            //validation is missing
            var addResponse = new UserAddResponse();
            addResponse.Email = user.Email;
            addResponse.Password = user.Password;
            addResponse.Name = user.Name;
            addResponse.Id = user.Id;
            return addResponse;

        }

        public static UserReadResponse UserEntityToReadResponse(User user)
        {

            //validation is missing
            var response = new UserReadResponse();

            response.Email = user.Email;
            response.Password = user.Password;
            response.Name = user.Name;

            return response; 
        }

        public static UserUpdateResponse userEntityToUpdateResponse(User user)
        {
            var response = new UserUpdateResponse();
            response.Email = user.Email;
            response.Password = user.Password;
            response.Name = user.Name;
            return response;

        }

        public static UserDeleteResponse UserEntityToDeleteResponse(User user)
        {
            var response = new UserDeleteResponse();
            response.Email = user.Email;
            response.Password = user.Password; 
            response.Name = user.Name;
            return response;

        }
    }
}
