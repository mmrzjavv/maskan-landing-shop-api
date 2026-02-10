using FluentValidation;
using static Landing.Application.Features.Shop.Category.DTOs.CategoryDto;

namespace Landing.Application.Features.Shop.Category.Validators;

public class CreateCategoryValidation : AbstractValidator<CreateCategoryDto>
{
    public CreateCategoryValidation()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}
