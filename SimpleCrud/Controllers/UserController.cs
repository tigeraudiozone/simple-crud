using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleCrud.Mappers.PostObjectMappers.Users;
using SimpleCrud.Models.Context;
using SimpleCrud.Models.Requests;
using SimpleCrud.Models.Requests.Users;
using SimpleCrud.Models.Responses.Users;
using SimpleCrud.Services;

namespace SimpleCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private StoreContext _storeContext;
        private IValidator<UserAddRequest> _userAddRequestValidator;
        private IValidator<UserUpdateRequest> _userUpdateRequestValidator;
        private IUserService _userService;

        public UserController(
            StoreContext context,
            IValidator<UserAddRequest> userAddRequestValidator,
            IValidator<UserUpdateRequest> userUpdateRequestValidator,
            IUserService userService)
        {
            _userAddRequestValidator = userAddRequestValidator;
            _storeContext = context;
            _userUpdateRequestValidator = userUpdateRequestValidator;
            _userService = userService;
        }

        //create a user

        [HttpPost]
        public async Task<ActionResult<UserAddResponse>> AddUser(UserAddRequest userRequest)
        {

            var validationResult = await _userAddRequestValidator.ValidateAsync(userRequest);

            if(!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var userResponse = await _userService.CreateUser(userRequest);

            return CreatedAtAction(nameof(GetById), new { id = userResponse.Id }, userResponse);
        }


        //read 1 user
        [HttpGet("{id}")]
        public async Task<ActionResult<UserReadResponse>> GetById(int id)
        {
            var userResult = await _userService.GetUser(id);

            return userResult == null ? BadRequest() : Ok(userResult);
        }


        //read a list of users
        [HttpGet]
        public async Task<IEnumerable<UserReadResponse>> getListOfUsers() => await _userService.GetUsers();

        //delete a user

        [HttpDelete]
        public async Task<ActionResult> UserDelete(int id)
        {

            var response = await _userService.DeleteUser(id);

            return response == null ? NotFound() : Ok(response);
        }

        //upload a user

        [HttpPut("{id}")]
        public async Task<ActionResult<UserUpdateResponse>> UserUpdate(int id, UserUpdateRequest request)
        {

            var validationResult = _userUpdateRequestValidator.Validate(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var response = await _userService.UpdateUser(id, request);

            return response == null ? NotFound() : Ok(response);
        }


        //search users by filter


    }
}
