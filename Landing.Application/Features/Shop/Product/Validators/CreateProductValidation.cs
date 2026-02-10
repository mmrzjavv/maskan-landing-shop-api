using FluentValidation;
using static Landing.Application.Features.Shop.Product.DTOs.ProductDto;

namespace Landing.Application.Features.Shop.Product.Validators;

public class CreateProductValidation : AbstractValidator<CreateProductDto>
{
    public CreateProductValidation()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
    }
}
