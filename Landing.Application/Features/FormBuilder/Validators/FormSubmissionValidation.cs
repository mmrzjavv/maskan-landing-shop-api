using FluentValidation;
using Landing.Application.Features.FormBuilder.DTOs;
using static Landing.Application.Features.FormBuilder.DTOs.FormSubmissionDto;

namespace Landing.Application.Features.FormBuilder.Validators;

public class FormSubmissionValidation
{
    public class SubmitFormValidation : AbstractValidator<SubmitFormDto>
    {
        public SubmitFormValidation()
        {
            RuleFor(x => x.Values)
                .NotNull()
                .WithMessage("مقادیر فرم الزامی است")
                .NotEmpty()
                .WithMessage("حداقل یک مقدار باید برای فرم ارسال شود");

            RuleForEach(x => x.Values)
                .SetValidator(new FormValueValidation());

            RuleForEach(x => x.Files)
                .SetValidator(new FormFileInfoValidation())
                .When(x => x.Files != null && x.Files.Any());
        }
    }

    public class FormValueValidation : AbstractValidator<FormValueDto>
    {
        public FormValueValidation()
        {
            RuleFor(x => x.FieldName)
                .NotEmpty()
                .WithMessage("نام فیلد الزامی است")
                .NotNull()
                .WithMessage("نام فیلد نمی‌تواند خالی باشد")
                .MaximumLength(100)
                .WithMessage("نام فیلد نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد");

            RuleFor(x => x.Value)
                .Must(value => value == null || value.ToString()!.Length <= 10000)
                .WithMessage("مقدار فیلد نمی‌تواند بیشتر از ۱۰۰۰۰ کاراکتر باشد")
                .When(x => x.Value != null);
        }
    }

    public class FormFileInfoValidation : AbstractValidator<FormFileInfoDto>
    {
        public FormFileInfoValidation()
        {
            RuleFor(x => x.FieldName)
                .NotEmpty()
                .WithMessage("نام فیلد فایل الزامی است")
                .NotNull()
                .WithMessage("نام فیلد فایل نمی‌تواند خالی باشد")
                .MaximumLength(100)
                .WithMessage("نام فیلد فایل نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد");

            RuleFor(x => x.FileName)
                .NotEmpty()
                .WithMessage("نام فایل الزامی است")
                .NotNull()
                .WithMessage("نام فایل نمی‌تواند خالی باشد")
                .MaximumLength(500)
                .WithMessage("نام فایل نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد");
        }
    }

    public class SubmitFormJsonValidation : AbstractValidator<SubmitFormJsonDto>
    {
        public SubmitFormJsonValidation()
        {
            RuleFor(x => x.Values)
                .NotNull()
                .WithMessage("مقادیر فرم الزامی است")
                .NotEmpty()
                .WithMessage("حداقل یک مقدار باید برای فرم ارسال شود");

            RuleForEach(x => x.Values)
                .SetValidator(new FormValueValidation());

            RuleForEach(x => x.Files)
                .SetValidator(new FormFileInfoValidation())
                .When(x => x.Files != null && x.Files.Any());
        }
    }

    public class UpdateSubmissionValidation : AbstractValidator<UpdateSubmissionDto>
    {
        public UpdateSubmissionValidation()
        {
            RuleFor(x => x.Values)
                .NotNull()
                .WithMessage("مقادیر فرم الزامی است")
                .NotEmpty()
                .WithMessage("حداقل یک مقدار باید برای فرم ارسال شود")
                .When(x => x.Values != null);

            RuleForEach(x => x.Values)
                .SetValidator(new FormValueValidation())
                .When(x => x.Values != null && x.Values.Any());
        }
    }
}

