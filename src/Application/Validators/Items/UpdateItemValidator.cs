using FluentValidation;
using ProductsAPI.Application.DTOs.Items;

namespace ProductsAPI.Application.Validators.Items;

public class UpdateItemValidator : AbstractValidator<UpdateItemDto>
{
    public UpdateItemValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Quantity must be 0 or greater.");
    }
}
