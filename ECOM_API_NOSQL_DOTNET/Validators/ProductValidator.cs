using FluentValidation;
using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.Validators
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(p => p.Nom)
                .NotEmpty().WithMessage("Product name is required")
                .MaximumLength(100).WithMessage("Product name cannot exceed 100 characters");

            RuleFor(p => p.Categorie)
                .NotEmpty().WithMessage("Category is required");

            RuleFor(p => p.Prix)
                .GreaterThan(0).WithMessage("Price must be greater than zero");

            RuleFor(p => p.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative");
        }
    }
}