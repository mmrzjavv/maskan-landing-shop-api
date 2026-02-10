using FluentValidation;
using Landing.Application.Features.Magazine.DTOs;

namespace Landing.Application.Features.Magazine.Validators
{
    public class MagazineValidation
    {
        public class CreateMagazineValidition : AbstractValidator<MagazineDto.MagazineCreateDto>
        {
            public CreateMagazineValidition()
            {
                RuleFor(x => x.Title).NotEmpty().NotNull().NotNull().WithMessage("موضوع خبر اجباری میباشد");
                RuleFor(x => x.Text).NotNull().NotEmpty().WithMessage("متن خبر اجباری میباشد");
                RuleFor(x => x.Images).Must(x => x.Count > 0).WithMessage("بارگذاری حداقل یک عکس اجباری میباشد");
            }
        }
        public class UpdateTextMagazineValidition : AbstractValidator<MagazineDto.MagazineUpdateDto>
        {
            public UpdateTextMagazineValidition()
            {
                RuleFor(x => x.Title).NotEmpty().NotNull().NotNull().WithMessage("موضوع خبر اجباری میباشد");
                RuleFor(x => x.Text).NotNull().NotEmpty().WithMessage("متن خبر اجباری میباشد");
            }
        }
    }
}