using FluentValidation;
using SimpleCrud.Models.Requests.Users;

namespace SimpleCrud.Validations
{
    public class UserUpdateRequestValidator : AbstractValidator<UserUpdateRequest>
    {
        public UserUpdateRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("You must enter a name");
            RuleFor(x => x.Name).Length(5, 15).WithMessage("The name must be between 5 and 15 characters long");


            RuleFor(x => x.Email).NotEmpty().WithMessage("You must enter an email");
            RuleFor(x => x.Email).EmailAddress().WithMessage("You must enter a valid email address");


            RuleFor(x => x.Password).NotEmpty().WithMessage("You must enter a password");
            RuleFor(x => x.Password).Length(5, 10).WithMessage("The password must be between 5 and 10 characters long");
        }
    }
}
