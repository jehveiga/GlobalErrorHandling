using FluentValidation;
using GlobalErrorHandling.Web.Dtos;

namespace GlobalErrorHandling.Web.Validators;

internal sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        _ = RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id must be greater than 0");

        _ = RuleFor(x => x.Id).LessThan(100).WithMessage("Id must be less than 100");
    }
}