using FluentValidation;
using Landing.Application.Features.Contact.DTOs;

namespace Landing.Application.Features.Contact.Validators
{
    public class ContactValidation : AbstractValidator<ContactDto.CreateContactDto>
    {
        public ContactValidation()
        {
            RuleFor(x => x.Name)
                .NotNull()
                .NotEmpty()
                .Length(2, 100)
                .WithMessage("نام اجباری میباشد");
            RuleFor(x => x.LastName)
                .NotNull()
                .NotEmpty()
                .Length(2, 200)
                .WithMessage("فامیل اجباری میباشد");
            RuleFor(x => x.MobileNo)
                .NotEmpty()
                .NotNull()
                .Matches("^(?:(?:(?:\\+?|00)(98))|(0))?((?:90|91|92|93|99)[0-9]{8})$")
                .WithMessage(" فرمت شماره موبایل صحیح نمیباشد");
            RuleFor(x => x.Email)
                .Matches(
                    "(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|\"(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21\\x23-\\x5b\\x5d-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])*\")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21-\\x5a\\x53-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])+)\\])")
                .WithMessage("فرمت ایمیل صحیح نمیباشد");
            RuleFor(x => x.Description)
                .NotEmpty()
                .NotNull()
                .Must(x => x.Length > 10)
                .WithMessage("وارد کردن توضیحات اجباری میباشد و میبایست بیشتر از 10 کاراکتر باشد");
        }
    }
}