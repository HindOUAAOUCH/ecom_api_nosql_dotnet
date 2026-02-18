using FluentValidation;
using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.Validators
{
    public class OrderValidator : AbstractValidator<Order>
    {
        public OrderValidator()
        {
            RuleFor(o => o.CustomerId)
                .NotEmpty().WithMessage("Customer ID is required");

            RuleFor(o => o.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(s => new[] { "pending", "confirmed", "shipped", "delivered", "cancelled" }.Contains(s))
                .WithMessage("Status must be: pending, confirmed, shipped, delivered or cancelled");

            RuleFor(o => o.Items)
                .NotEmpty().WithMessage("Order must contain at least one item");

            RuleFor(o => o.TotalAmount)
                .GreaterThan(0).WithMessage("Total amount must be greater than zero");

            RuleForEach(o => o.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId).NotEmpty().WithMessage("Product ID is required");
                item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero");
                item.RuleFor(i => i.UnitPrice).GreaterThan(0).WithMessage("Unit price must be greater than zero");
            });
        }
    }
}