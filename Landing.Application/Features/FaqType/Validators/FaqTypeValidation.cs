using FluentValidation;
using Landing.Application.Features.FaqType.DTOs;

namespace Landing.Application.Features.FaqType.Validators
{
    public class FaqTypeValidation
    {
        public class CreateFaqType : AbstractValidator<FaqTypeDto.FaqTypeCreateReq>
        {
            public CreateFaqType()
            {
                RuleFor(x => x.DisplayName).NotEmpty().NotNull()
                    .WithMessage("نام نوع سوال متداول اجباری میباشد");
            }
        }
    }
    public class UpdateFaqType : AbstractValidator<FaqTypeDto.FaqTypeUpdateReq>
    {
        public UpdateFaqType()
        {
            RuleFor(x => x.DisplayName).NotEmpty().NotNull()
                .WithMessage("نام نوع سوال متداول اجباری میباشد");
        }
    }
}