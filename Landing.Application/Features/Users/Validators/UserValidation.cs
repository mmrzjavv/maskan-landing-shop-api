using FluentValidation;
using Landing.Application.Features.Users.DTOs;

namespace Landing.Application.Features.Users.Validators
{
    public class UserValidation
    {
        public class CreateUserValidation : AbstractValidator<UserDto.UserCreateReq>
        {
            public CreateUserValidation()
            {
                RuleFor(x => x.Name)
                    .NotNull()
                    .Must(x => x.Length > 2)
                    .WithMessage("نام اجباری میباشد");
                RuleFor(x => x.LastName)
                     .NotNull()
                    .Must(x => x.Length > 2)
                    .WithMessage("فامیل اجباری میباشد");
                RuleFor(x => x.Username)
                    .Must(x => x.Length > 4)
                    .WithMessage("نام کاربری میبایست بیشتر از 4 حرف باشد");
                RuleFor(x => x.MobileNo)
                    .NotNull()
                    .Matches("^(?:(?:(?:\\+?|00)(98))|(0))?((?:90|91|92|93|99)[0-9]{8})$")
                    .WithMessage("فرمت ورودی شماره موبایل صحیح نمی باشد");
                RuleFor(x => x.Password)
                    .NotNull()
                    .Must(x => x.Length > 7)
                    .WithMessage("رمز عبور میبایست بیشتر از هشت کاراکتر باشد");
            }
        }
        public class UpdateUserValidation : AbstractValidator<UserDto.UserUpdateReq>
        {
            public UpdateUserValidation()
            {
                RuleFor(x => x.Name)
                     .NotNull()
                     .Must(x => x.Length > 2)
                     .WithMessage("نام اجباری میباشد");
                RuleFor(x => x.LastName)
                     .NotNull()
                    .Must(x => x.Length > 2)
                    .WithMessage("فامیل اجباری میباشد");
                RuleFor(x => x.Username)
                    .Must(x => x.Length > 4)
                    .WithMessage("نام کاربری میبایست بیشتر از 4 حرف باشد");
                RuleFor(x => x.MobileNo)
                    .NotNull()
                    .Matches("^(?:(?:(?:\\+?|00)(98))|(0))?((?:90|91|92|93|99)[0-9]{8})$")
                    .WithMessage("فرمت ورودی شماره موبایل صحیح نمی باشد");
            }
        }
        public class ChnagePassword : AbstractValidator<UserDto.ChangePasswordDto>
        {
            public ChnagePassword()
            {
                RuleFor(x => x.NewPassword)
                    .NotNull()
                    .Must(x => x.Length > 7)
                    .WithMessage("رمز عبور میبایست حداقل 8 کرارکتر باشد");
            }
        }
    }
}