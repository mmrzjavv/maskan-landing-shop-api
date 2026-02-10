using FluentValidation;
using Landing.Application.Features.Faq.DTOs;

namespace Landing.Application.Features.Faq.Validators
{
    public class FaqValidation
    {
        public class CreateFaqValidation : AbstractValidator<FaqDto.FaqCreateDto>
        {
            public CreateFaqValidation()
            {
                RuleFor(x => x.FaqTitle)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("موضوع سوال متداول اجباری میباشد");
                RuleFor(x => x.FaqAnswer)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("پاسخ سوال متداول اجباری میباشد");
            }
        }
        public class UpdateFaq : AbstractValidator<FaqDto.FaqUpdateDto>
        {
            public UpdateFaq()
            {
                RuleFor(x => x.FaqTitle)
                   .NotEmpty()
                   .NotNull()
                   .WithMessage("موضوع سوال متداول اجباری میباشد");
                RuleFor(x => x.FaqAnswer)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("پاسخ سوال متداول اجباری میباشد");
            }
        }
    }
}