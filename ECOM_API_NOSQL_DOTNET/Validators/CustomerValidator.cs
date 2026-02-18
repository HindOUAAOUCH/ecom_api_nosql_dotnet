using FluentValidation;
using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.Validators
{
    public class CustomerValidator : AbstractValidator<Customer>
    {
        public CustomerValidator()
        {
            RuleFor(c => c.FirstName)
                .NotEmpty().WithMessage("First name is required");

            RuleFor(c => c.LastName)
                .NotEmpty().WithMessage("Last name is required");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email format is invalid");

            RuleFor(c => c.Phone)
                .NotEmpty().WithMessage("Phone is required");

            RuleFor(c => c.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(s => new[] { "active", "inactive", "premium" }.Contains(s))
                .WithMessage("Status must be: active, inactive or premium");
        }
    }
}