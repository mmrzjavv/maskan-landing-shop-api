using FluentValidation;
using Landing.Application.Features.JobRequest.DTOs;

namespace Landing.Application.Features.JobRequest.Validators
{
    public class JobRequestValidation
    {
        public class CreateJobRequestValidation : AbstractValidator<JobRequestDto.CreateJobRequestDto>
        {
            public CreateJobRequestValidation()
            {
                RuleFor(x => x.ApplicantFullName)
                    .NotNull()
                    .NotEmpty()
                    .Length(2, 500)
                    .WithMessage("نام و نام خانوادگی میبایست بیشتر از 4 کاراکتر و کمتر از 500 کاراکتر باشد");
                RuleFor(x => x.ApplicantMail)
                    .Matches("^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$")
                    .WithMessage("فرمت ایمیل صحیح نیست");
                RuleFor(x => x.ApplicantMobileNumber)
                    .Matches("09(1[0-9]|3[1-9]|2[1-9])-?[0-9]{3}-?[0-9]{4}")
                    .WithMessage("فرمت شماره موبایل صحیح نیست ");
                RuleFor(x => x.ApplicantDescription)
                    .Length(10, 5000)
                    .WithMessage(" توضیحات میبایست بیشتر از 10 کاراکتر باشد ");
            }
        }
    }
}