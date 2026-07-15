using FluentValidation;
using ProductsAPI.Application.DTOs.Products;

namespace ProductsAPI.Application.Validators.Products;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(255).WithMessage("Product name must not exceed 255 characters.")
            .MinimumLength(2).WithMessage("Product name must be at least 2 characters.");
    }
}
