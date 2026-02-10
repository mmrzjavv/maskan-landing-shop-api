using FluentValidation;
using Landing.Application.Features.Jobs.DTOs;

namespace Landing.Application.Features.Jobs.Validators
{
    public class JobValidation
    {
        public class JobCreateValidation : AbstractValidator<JobsDto.CreateJobsDto>
        {
            public JobCreateValidation()
            {
                RuleFor(x => x.Title).NotEmpty().NotNull().WithMessage("نام شغل اجباری میباشد");
                RuleFor(x => x.Requirement).NotNull().NotEmpty().WithMessage("توضیحات شغل اجباری میباشد");
                RuleFor(x => x.Requirement).NotEmpty().NotNull().WithMessage("نیازمندی های شغل اجباری میباشد");
            }
        }
        public class JobUpdateValidation : AbstractValidator<JobsDto.UpdateJobDto>
        {
            public JobUpdateValidation()
            {
                RuleFor(x => x.Title).NotEmpty().NotNull().WithMessage("نام شغل اجباری میباشد");
                RuleFor(x => x.Requirement).NotNull().NotEmpty().WithMessage("توضیحات شغل اجباری میباشد");
                RuleFor(x => x.Requirement).NotEmpty().NotNull().WithMessage("نیازمندی های شغل اجباری میباشد");
            }
        }
    }
}