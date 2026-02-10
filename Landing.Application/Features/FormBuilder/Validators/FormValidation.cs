using FluentValidation;
using Landing.Application.Features.FormBuilder.DTOs;
using Landing.Domain.Enums;
using static Landing.Application.Features.FormBuilder.DTOs.FormDto;

namespace Landing.Application.Features.FormBuilder.Validators;

public class FormValidation
{
    public class CreateFormValidation : AbstractValidator<CreateFormDto>
    {
        public CreateFormValidation()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("عنوان فرم الزامی است")
                .NotNull()
                .WithMessage("عنوان فرم نمی‌تواند خالی باشد")
                .MaximumLength(200)
                .WithMessage("عنوان فرم نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد");

            RuleFor(x => x.Description)
                .MaximumLength(2000)
                .WithMessage("توضیحات فرم نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.Category)
                .IsInEnum()
                .WithMessage("دسته‌بندی فرم معتبر نیست");

            RuleFor(x => x.Fields)
                .NotNull()
                .WithMessage("فیلدهای فرم الزامی است")
                .NotEmpty()
                .WithMessage("حداقل یک فیلد باید برای فرم تعریف شود");

            RuleForEach(x => x.Fields)
                .SetValidator(new CreateFormFieldValidation());
        }
    }

    public class CreateFormFieldValidation : AbstractValidator<CreateFormFieldDto>
    {
        public CreateFormFieldValidation()
        {
            RuleFor(x => x.Label)
                .NotEmpty()
                .WithMessage("برچسب فیلد الزامی است")
                .NotNull()
                .WithMessage("برچسب فیلد نمی‌تواند خالی باشد")
                .MaximumLength(200)
                .WithMessage("برچسب فیلد نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد");

            RuleFor(x => x.FieldName)
                .NotEmpty()
                .WithMessage("نام فیلد الزامی است")
                .NotNull()
                .WithMessage("نام فیلد نمی‌تواند خالی باشد")
                .MaximumLength(100)
                .WithMessage("نام فیلد نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد")
                .Matches("^[a-zA-Z][a-zA-Z0-9_]*$")
                .WithMessage("نام فیلد باید با حرف انگلیسی شروع شود و فقط شامل حروف انگلیسی، اعداد و خط زیر باشد");

            RuleFor(x => x.FieldType)
                .IsInEnum()
                .WithMessage("نوع فیلد معتبر نیست");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0)
                .WithMessage("ترتیب فیلد باید عددی مثبت باشد");

            RuleFor(x => x.OptionsJson)
                .MaximumLength(5000)
                .WithMessage("گزینه‌های فیلد نمی‌تواند بیشتر از ۵۰۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.OptionsJson));

            RuleForEach(x => x.ValidationRules)
                .SetValidator(new CreateValidationRuleValidation())
                .When(x => x.ValidationRules != null && x.ValidationRules.Any());
        }
    }

    public class CreateValidationRuleValidation : AbstractValidator<CreateValidationRuleDto>
    {
        public CreateValidationRuleValidation()
        {
            RuleFor(x => x.RuleType)
                .IsInEnum()
                .WithMessage("نوع قاعده اعتبارسنجی معتبر نیست");

            RuleFor(x => x.Value)
                .NotEmpty()
                .WithMessage("مقدار قاعده اعتبارسنجی الزامی است")
                .When(x => x.RuleType != ValidationRuleType.RegexPattern);

            RuleFor(x => x.Value)
                .MaximumLength(500)
                .WithMessage("مقدار قاعده اعتبارسنجی نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.Value));
        }
    }

    public class UpdateFormValidation : AbstractValidator<UpdateFormDto>
    {
        public UpdateFormValidation()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("عنوان فرم الزامی است")
                .NotNull()
                .WithMessage("عنوان فرم نمی‌تواند خالی باشد")
                .MaximumLength(200)
                .WithMessage("عنوان فرم نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد");

            RuleFor(x => x.Description)
                .MaximumLength(2000)
                .WithMessage("توضیحات فرم نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.Category)
                .IsInEnum()
                .WithMessage("دسته‌بندی فرم معتبر نیست");

            RuleForEach(x => x.Fields)
                .SetValidator(new UpdateFormFieldValidation())
                .When(x => x.Fields != null && x.Fields.Any());
        }
    }

    public class UpdateFormFieldValidation : AbstractValidator<UpdateFormFieldDto>
    {
        public UpdateFormFieldValidation()
        {
            RuleFor(x => x.Label)
                .NotEmpty()
                .WithMessage("برچسب فیلد الزامی است")
                .NotNull()
                .WithMessage("برچسب فیلد نمی‌تواند خالی باشد")
                .MaximumLength(200)
                .WithMessage("برچسب فیلد نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد");

            RuleFor(x => x.FieldName)
                .NotEmpty()
                .WithMessage("نام فیلد الزامی است")
                .NotNull()
                .WithMessage("نام فیلد نمی‌تواند خالی باشد")
                .MaximumLength(100)
                .WithMessage("نام فیلد نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد")
                .Matches("^[a-zA-Z][a-zA-Z0-9_]*$")
                .WithMessage("نام فیلد باید با حرف انگلیسی شروع شود و فقط شامل حروف انگلیسی، اعداد و خط زیر باشد");

            RuleFor(x => x.FieldType)
                .IsInEnum()
                .WithMessage("نوع فیلد معتبر نیست");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0)
                .WithMessage("ترتیب فیلد باید عددی مثبت باشد");

            RuleFor(x => x.OptionsJson)
                .MaximumLength(5000)
                .WithMessage("گزینه‌های فیلد نمی‌تواند بیشتر از ۵۰۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.OptionsJson));

            RuleForEach(x => x.ValidationRules)
                .SetValidator(new UpdateValidationRuleValidation())
                .When(x => x.ValidationRules != null && x.ValidationRules.Any());
        }
    }

    public class UpdateValidationRuleValidation : AbstractValidator<UpdateValidationRuleDto>
    {
        public UpdateValidationRuleValidation()
        {
            RuleFor(x => x.RuleType)
                .IsInEnum()
                .WithMessage("نوع قاعده اعتبارسنجی معتبر نیست");

            RuleFor(x => x.Value)
                .NotEmpty()
                .WithMessage("مقدار قاعده اعتبارسنجی الزامی است")
                .When(x => x.RuleType != ValidationRuleType.RegexPattern);

            RuleFor(x => x.Value)
                .MaximumLength(500)
                .WithMessage("مقدار قاعده اعتبارسنجی نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.Value));
        }
    }

    public class FilterFormValidation : AbstractValidator<FilterFormDto>
    {
        public FilterFormValidation()
        {
            RuleFor(x => x.Skip)
                .GreaterThanOrEqualTo(0)
                .WithMessage("مقدار Skip باید عددی مثبت یا صفر باشد");

            RuleFor(x => x.Take)
                .GreaterThan(0)
                .WithMessage("مقدار Take باید عددی مثبت باشد")
                .LessThanOrEqualTo(100)
                .WithMessage("مقدار Take نمی‌تواند بیشتر از ۱۰۰ باشد");

            RuleFor(x => x.FullTextSearch)
                .MaximumLength(500)
                .WithMessage("متن جستجو نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.FullTextSearch));

            RuleFor(x => x.OrderBy)
                .MaximumLength(100)
                .WithMessage("فیلد مرتب‌سازی نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد")
                .When(x => !string.IsNullOrEmpty(x.OrderBy));
        }
    }
}

