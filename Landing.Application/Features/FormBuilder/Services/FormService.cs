using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Application.Features.Attachment;
using Landing.Application.Features.FormBuilder.DTOs;
using Landing.Application.Features.FormBuilder.Helpers;
using Landing.Domain.Entities.FormBuilder;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.FormBuilder.DTOs.FormDto;
using static Landing.Application.Features.FormBuilder.DTOs.FormSubmissionDto;

namespace Landing.Application.Features.FormBuilder.Services;

public class FormService : IForm
{
    #region Fields

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAttachment _attachmentManager;
    private readonly IFormFilterService _formFilterService;

    #endregion

    #region Constructors

    public FormService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAttachment attachmentManager,
        IFormFilterService formFilterService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _attachmentManager = attachmentManager;
        _formFilterService = formFilterService;
    }

    #endregion

    #region Forms - queries

    public async Task<OperationResult<GetFormDto?>> GetFormAsync(Guid id)
    {
        var op = new OperationResult<GetFormDto?>("GetFormAsync");
        try
        {
            var form = await _unitOfWork.GetAsync<Form>(
                x => x.Id == id,
                includeString: "Fields.ValidationRules",
                disableTracking: true);

            if (form == null)
            {
                return op.Failed("فرم یافت نشد", HttpStatusCode.NotFound);
            }

            var formDto = _mapper.Map<GetFormDto>(form);
            return op.Succeed("فرم با موفقیت یافت شد", HttpStatusCode.OK, formDto);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در دریافت فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetFormDto>> GetAllFormsAsync(
        int skip = 0,
        int take = 10,
        FormCategory? formCategory = null)
    {
        var op = new OperationResult<GetFormDto>("GetAllFormsAsync");
        try
        {
            if (take <= 0 || skip < 0)
            {
                return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
            }

            var forms = await _unitOfWork.GetPagedListAsync<Form>(
                take: take,
                skip: skip,
                predicate: formCategory == null ? null : x => x.Category == formCategory,
                orderBy: "CreateDate",
                orderByDescending: true,
                disableTracking: true,
                join: true);

            if (forms.Count == 0)
            {
                return op.Failed("هیچ فرمی یافت نشد", HttpStatusCode.OK);
            }

            foreach (var form in forms)
            {
                var fullForm = await _unitOfWork.GetAsync<Form>(
                    predicate: x => x.Id == form.Id,
                    includeString: "Fields.ValidationRules",
                    disableTracking: true);
                if (fullForm != null)
                {
                    form.Fields = fullForm.Fields;
                }
            }

            var formDtos = _mapper.Map<List<GetFormDto>>(forms);
            return op.Succeed("فرم‌ها با موفقیت یافت شدند", HttpStatusCode.OK, formDtos);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در دریافت فرم‌ها", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region Forms - commands

    public async Task<OperationResult<object>> CreateFormAsync(CreateFormDto createForm)
    {
        var op = new OperationResult<object>("CreateFormAsync");
        try
        {
            var form = new Form
            {
                Title = createForm.Title,
                Description = createForm.Description,
                Category = createForm.Category,
                Image = createForm.Image,
                IsSupplementary = createForm.IsSupplementary
            };

            foreach (var fieldDto in createForm.Fields)
            {
                var field = new FormField
                {
                    FormId = form.Id,
                    Label = fieldDto.Label,
                    FieldName = fieldDto.FieldName,
                    FieldType = fieldDto.FieldType,
                    IsRequired = fieldDto.IsRequired,
                    OptionsJson = fieldDto.OptionsJson,
                    Order = fieldDto.Order
                };

                if (fieldDto.ValidationRules != null)
                {
                    foreach (var ruleDto in fieldDto.ValidationRules)
                    {
                        field.ValidationRules.Add(new FieldValidationRule
                        {
                            FieldId = field.Id,
                            RuleType = ruleDto.RuleType,
                            Value = ruleDto.Value
                        });
                    }
                }

                form.Fields.Add(field);
            }

            var success = await _unitOfWork.CreateAsync(form);
            return !success
                ? op.Failed("خطا در ایجاد فرم")
                : op.Succeed("فرم با موفقیت ایجاد شد", HttpStatusCode.Created);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در ایجاد فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> UpdateFormAsync(Guid id, UpdateFormDto updateForm)
    {
        var op = new OperationResult<object>("UpdateFormAsync");
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var form = await _unitOfWork.GetAsync<Form>(
                predicate: x => x.Id == id,
                includeString: "Fields.ValidationRules",
                disableTracking: false,
                isFirst: true);
            if (form == null)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return op.Failed("فرم یافت نشد", HttpStatusCode.NotFound);
            }

            form.Title = updateForm.Title;
            form.Description = updateForm.Description;
            form.Category = updateForm.Category;
            form.Image = updateForm.Image;
            form.IsSupplementary = updateForm.IsSupplementary;

            if (updateForm.Fields != null)
            {
                var existingFieldIds = form.Fields.Select(f => f.Id).ToList();
                var updatedFieldIds = updateForm.Fields.Where(f => f.Id.HasValue).Select(f => f.Id!.Value).ToList();

                var fieldsToDelete = existingFieldIds.Except(updatedFieldIds).ToList();
                foreach (var fieldId in fieldsToDelete)
                {
                    var deleteSuccess = await _unitOfWork.DeleteAsync<FormField>(fieldId);
                    if (!deleteSuccess)
                    {
                        await _unitOfWork.RollbackTransactionAsync();
                        return op.Failed("خطا در حذف فیلد");
                    }
                }

                foreach (var fieldDto in updateForm.Fields)
                {
                    if (fieldDto.Id.HasValue)
                    {
                        var existingField = form.Fields.FirstOrDefault(f => f.Id == fieldDto.Id.Value);
                        if (existingField == null) continue;
                        existingField.Label = fieldDto.Label;
                        existingField.FieldName = fieldDto.FieldName;
                        existingField.FieldType = fieldDto.FieldType;
                        existingField.IsRequired = fieldDto.IsRequired;
                        existingField.OptionsJson = fieldDto.OptionsJson;
                        existingField.Order = fieldDto.Order;

                        if (fieldDto.ValidationRules != null)
                        {
                            var existingRuleIds = existingField.ValidationRules.Select(r => r.Id).ToList();
                            var updatedRuleIds = fieldDto.ValidationRules.Where(r => r.Id.HasValue)
                                .Select(r => r.Id!.Value).ToList();

                            var rulesToDelete = existingRuleIds.Except(updatedRuleIds).ToList();
                            foreach (var ruleId in rulesToDelete)
                            {
                                var deleteSuccess = await _unitOfWork.DeleteAsync<FieldValidationRule>(ruleId);
                                if (!deleteSuccess)
                                {
                                    await _unitOfWork.RollbackTransactionAsync();
                                    return op.Failed("خطا در حذف قاعده اعتبارسنجی");
                                }
                            }

                            foreach (var ruleDto in fieldDto.ValidationRules)
                            {
                                if (ruleDto.Id.HasValue)
                                {
                                    var existingRule =
                                        existingField.ValidationRules.FirstOrDefault(r => r.Id == ruleDto.Id.Value);
                                    if (existingRule != null)
                                    {
                                        existingRule.RuleType = ruleDto.RuleType;
                                        existingRule.Value = ruleDto.Value;
                                        var updateSuccess = await _unitOfWork.UpdateAsync(existingRule);
                                        if (!updateSuccess)
                                        {
                                            await _unitOfWork.RollbackTransactionAsync();
                                            return op.Failed("خطا در به‌روزرسانی قاعده اعتبارسنجی");
                                        }
                                    }
                                }
                                else
                                {
                                    var newRule = new FieldValidationRule
                                    {
                                        FieldId = existingField.Id,
                                        RuleType = ruleDto.RuleType,
                                        Value = ruleDto.Value,
                                        CreateDate = DateTime.UtcNow
                                    };
                                    var createSuccess = await _unitOfWork.CreateAsync(newRule);
                                    if (!createSuccess)
                                    {
                                        await _unitOfWork.RollbackTransactionAsync();
                                        return op.Failed("خطا در ایجاد قاعده اعتبارسنجی");
                                    }
                                }
                            }
                        }

                        var fieldUpdateSuccess = await _unitOfWork.UpdateAsync(existingField);
                        if (!fieldUpdateSuccess)
                        {
                            await _unitOfWork.RollbackTransactionAsync();
                            return op.Failed("خطا در به‌روزرسانی فیلد");
                        }
                    }
                    else
                    {
                        var newField = new FormField
                        {
                            FormId = form.Id,
                            Label = fieldDto.Label,
                            FieldName = fieldDto.FieldName,
                            FieldType = fieldDto.FieldType,
                            IsRequired = fieldDto.IsRequired,
                            OptionsJson = fieldDto.OptionsJson,
                            Order = fieldDto.Order,
                            CreateDate = DateTime.UtcNow
                        };

                        var fieldCreateSuccess = await _unitOfWork.CreateAsync(newField);
                        if (!fieldCreateSuccess)
                        {
                            await _unitOfWork.RollbackTransactionAsync();
                            return op.Failed("خطا در ایجاد فیلد");
                        }

                        if (fieldDto.ValidationRules != null && fieldDto.ValidationRules.Any())
                        {
                            var newRules = fieldDto.ValidationRules.Select(ruleDto => new FieldValidationRule
                            {
                                FieldId = newField.Id,
                                RuleType = ruleDto.RuleType,
                                Value = ruleDto.Value,
                                CreateDate = DateTime.UtcNow
                            }).ToList();

                            var rulesCreateSuccess = await _unitOfWork.CreateRangeAsync(newRules);
                            if (!rulesCreateSuccess)
                            {
                                await _unitOfWork.RollbackTransactionAsync();
                                return op.Failed("خطا در ایجاد قواعد اعتبارسنجی");
                            }
                        }
                    }
                }
            }

            var success = await _unitOfWork.UpdateAsync(form);
            if (!success)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return op.Failed("خطا در به‌روزرسانی فرم");
            }

            await _unitOfWork.CommitTransactionAsync();
            return op.Succeed("فرم با موفقیت به‌روزرسانی شد", HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return op.Failed("خطا در به‌روزرسانی فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteFormAsync(Guid id)
    {
        var op = new OperationResult<object>("DeleteFormAsync");
        try
        {
            var success = await _unitOfWork.DeleteAsync<Form>(id);
            return !success
                ? op.Failed("فرم یافت نشد", HttpStatusCode.NotFound)
                : op.Succeed("فرم با موفقیت حذف شد", HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در حذف فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region Submissions - commands

    public async Task<OperationResult<object>> SubmitFormAsync(Guid formId, SubmitFormDto submitForm)
    {
        var op = new OperationResult<object>("SubmitFormAsync");
        List<string> uploadedFileNames = new();
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var form = await _unitOfWork.GetAsync<Form>(
                x => x.Id == formId,
                includeString: "Fields.ValidationRules",
                disableTracking: false);

            if (form == null)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return op.Failed("فرم یافت نشد", HttpStatusCode.NotFound);
            }

            var validationErrors = DynamicFormValidator.ValidateSubmission(
                form,
                submitForm.Values,
                submitForm.Files);

            if (validationErrors.Any())
            {
                await _unitOfWork.RollbackTransactionAsync();
                return op.Failed("خطاهای اعتبارسنجی", string.Join(" | ", validationErrors), HttpStatusCode.BadRequest);
            }

            var submission = new FormSubmission
            {
                FormId = formId,
                SubmittedAt = DateTime.UtcNow
            };

            var submissionSuccess = await _unitOfWork.CreateAsync(submission);
            if (!submissionSuccess)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return op.Failed("خطا در ثبت فرم");
            }

            var formValues = new List<FormValue>();
            foreach (var valueDto in submitForm.Values)
            {
                var formValue = new FormValue
                {
                    SubmissionId = submission.Id,
                    FieldName = valueDto.FieldName,
                    Value = valueDto.Value?.ToString(),
                    CreateDate = DateTime.UtcNow
                };
                formValues.Add(formValue);
            }

            if (submitForm.Files != null && submitForm.Files.Any())
            {
                foreach (var fileInput in submitForm.Files)
                {
                    var field = form.Fields.FirstOrDefault(f => f.FieldName == fileInput.FieldName);
                    if (field == null)
                    {
                        continue;
                    }

                    uploadedFileNames.Add(fileInput.FileName);

                    string? fileUrl = null;
                    try
                    {
                        var urlResult =
                            await _attachmentManager.GetPermanentUrl(fileInput.FileName, AttachmentType.Image);
                        if (urlResult.Success && urlResult.Object != null)
                        {
                            fileUrl = urlResult.Object;
                        }
                        else
                        {
                            await _unitOfWork.RollbackTransactionAsync();
                            await CleanupFilesAsync(uploadedFileNames);
                            return op.Failed($"فایل '{fileInput.FileName}' یافت نشد. لطفا ابتدا فایل را آپلود کنید.",
                                HttpStatusCode.BadRequest);
                        }
                    }
                    catch (Exception ex)
                    {
                        await _unitOfWork.RollbackTransactionAsync();
                        await CleanupFilesAsync(uploadedFileNames);
                        return op.Failed($"خطا در دریافت اطلاعات فایل '{fileInput.FileName}'", ex.Message,
                            HttpStatusCode.InternalServerError);
                    }

                    var fileValue = new FormValue
                    {
                        SubmissionId = submission.Id,
                        FieldName = fileInput.FieldName,
                        Value = fileUrl,
                        CreateDate = DateTime.UtcNow
                    };
                    formValues.Add(fileValue);
                }
            }

            if (formValues.Any())
            {
                var valuesSuccess = await _unitOfWork.CreateRangeAsync(formValues);
                if (!valuesSuccess)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    await CleanupFilesAsync(uploadedFileNames);
                    return op.Failed("خطا در ثبت مقادیر فرم");
                }
            }

            await _unitOfWork.CommitTransactionAsync();
            return op.Succeed("اطلاعات موفقیت ثبت شد", HttpStatusCode.Created);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            await CleanupFilesAsync(uploadedFileNames);
            return op.Failed("خطا در ثبت فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteFormFieldAsync(Guid id)
    {
        var op = new OperationResult<object>("DeleteFormFieldAsync");
        try
        {
            var field = await _unitOfWork.GetAsync<FormField>(
                predicate: x => x.Id == id,
                includeString: "ValidationRules",
                disableTracking: false,
                isFirst: true);

            if (field == null)
            {
                return op.Failed("فیلد یافت نشد", HttpStatusCode.NotFound);
            }

            var success = await _unitOfWork.DeleteAsync<FormField>(id);
            return !success
                ? op.Failed("خطا در حذف فیلد", HttpStatusCode.InternalServerError)
                : op.Succeed("فیلد و قواعد اعتبارسنجی آن با موفقیت حذف شد", HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در حذف فیلد", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteValidationRuleAsync(Guid id)
    {
        var op = new OperationResult<object>("DeleteValidationRuleAsync");
        try
        {
            var success = await _unitOfWork.DeleteAsync<FieldValidationRule>(id);
            return !success
                ? op.Failed("قاعده اعتبارسنجی یافت نشد", HttpStatusCode.NotFound)
                : op.Succeed("قاعده اعتبارسنجی با موفقیت حذف شد", HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در حذف قاعده اعتبارسنجی", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region Submissions - queries

    public async Task<OperationResult<GetFormSubmissionDto>> GetAllSubmissionsAsync(
        Guid formId,
        int skip = 0,
        int take = 10)
    {
        var op = new OperationResult<GetFormSubmissionDto>("GetAllSubmissionsAsync");
        try
        {
            var submissions = await _unitOfWork.GetPagedListAsync<FormSubmission>(
                take: take,
                skip: skip,
                predicate: x => x.FormId == formId,
                orderBy: "SubmittedAt",
                orderByDescending: true,
                disableTracking: true,
                join: true);

            foreach (var submission in submissions)
            {
                var fullSubmission = await _unitOfWork.GetAsync<FormSubmission>(
                    predicate: x => x.Id == submission.Id,
                    includes: new List<System.Linq.Expressions.Expression<Func<FormSubmission, object>>>
                    {
                        s => s.Values
                    },
                    disableTracking: true,
                    isFirst: true);

                if (fullSubmission != null)
                {
                    submission.Values = fullSubmission.Values;
                }
            }

            var submissionDtos = _mapper.Map<List<GetFormSubmissionDto>>(submissions);
            return op.Succeed(
                "ارسال‌های فرم با موفقیت یافت شد",
                HttpStatusCode.OK,
                submissionDtos,
                submissionDtos.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در دریافت ارسال‌های فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetFormSubmissionDto>> GetSubmissionAsync(Guid id)
    {
        var op = new OperationResult<GetFormSubmissionDto>("GetSubmissionAsync");
        try
        {
            var submission = await _unitOfWork.GetAsync<FormSubmission>(
                predicate: x => x.Id == id,
                includes: new List<System.Linq.Expressions.Expression<Func<FormSubmission, object>>>
                {
                    s => s.Values
                },
                disableTracking: true,
                isFirst: true);

            if (submission == null)
            {
                return op.Failed("ارسال فرم یافت نشد", HttpStatusCode.NotFound);
            }

            var submissionDto = _mapper.Map<GetFormSubmissionDto>(submission);
            return op.Succeed("ارسال فرم با موفقیت یافت شد", HttpStatusCode.OK, submissionDto);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در دریافت ارسال فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region Submissions - updates

    public async Task<OperationResult<object>> UpdateSubmissionAsync(Guid id, UpdateSubmissionDto updateSubmission)
    {
        var op = new OperationResult<object>("UpdateSubmissionAsync");
        try
        {
            var submission = await _unitOfWork.GetAsync<FormSubmission>(
                predicate: x => x.Id == id,
                includes: new List<System.Linq.Expressions.Expression<Func<FormSubmission, object>>>
                {
                    s => s.Values
                },
                disableTracking: false,
                isFirst: true);

            if (submission == null)
            {
                return op.Failed("ارسال فرم یافت نشد", HttpStatusCode.NotFound);
            }

            if (updateSubmission.Values != null)
            {
                var existingValues = submission.Values.ToList();
                foreach (var value in existingValues)
                {
                    var deleteSuccess = await _unitOfWork.DeleteAsync<FormValue>(value.Id);
                    if (!deleteSuccess)
                    {
                        return op.Failed("خطا در حذف مقادیر قبلی فرم");
                    }
                }

                var newFormValues = new List<FormValue>();
                foreach (var valueDto in updateSubmission.Values)
                {
                    var formValue = new FormValue
                    {
                        SubmissionId = submission.Id,
                        FieldName = valueDto.FieldName,
                        Value = valueDto.Value?.ToString(),
                        CreateDate = DateTime.UtcNow
                    };
                    newFormValues.Add(formValue);
                }

                if (newFormValues.Any())
                {
                    var valuesSuccess = await _unitOfWork.CreateRangeAsync(newFormValues);
                    if (!valuesSuccess)
                    {
                        return op.Failed("خطا در ثبت مقادیر جدید فرم");
                    }
                }
            }

            var success = await _unitOfWork.UpdateAsync(submission);
            return !success
                ? op.Failed("خطا در به‌روزرسانی ارسال فرم")
                : op.Succeed("ارسال فرم با موفقیت به‌روزرسانی شد", HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در به‌روزرسانی ارسال فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteSubmissionAsync(Guid id)
    {
        var op = new OperationResult<object>("DeleteSubmissionAsync");
        try
        {
            var success = await _unitOfWork.DeleteAsync<FormSubmission>(id);
            return !success
                ? op.Failed("ارسال فرم یافت نشد", HttpStatusCode.NotFound)
                : op.Succeed("ارسال فرم با موفقیت حذف شد", HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در حذف ارسال فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region Filtering

    public async Task<OperationResult<GetFormDto>> FilterFormsAsync(FilterFormDto filterDto)
    {
        var op = new OperationResult<GetFormDto>("FilterFormsAsync");
        try
        {
            if (filterDto.Take <= 0 || filterDto.Skip < 0)
            {
                return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
            }

            var hasFieldFilters = filterDto.FieldFilters != null &&
                                  filterDto.FieldFilters.Any(f => !string.IsNullOrWhiteSpace(f.Value));
            var hasFullTextSearch = !string.IsNullOrWhiteSpace(filterDto.FullTextSearch);
            var hasDateRange = filterDto.StartDate.HasValue || filterDto.EndDate.HasValue;

            if (!hasFieldFilters && !hasFullTextSearch && !hasDateRange)
            {
                var allForms = await _unitOfWork.GetPagedListAsync<Form>(
                    take: filterDto.Take,
                    skip: filterDto.Skip,
                    predicate: null,
                    orderBy: filterDto.OrderBy ?? "CreateDate",
                    orderByDescending: filterDto.OrderByDescending,
                    disableTracking: true,
                    join: true);

                if (allForms.Count == 0)
                {
                    return op.Failed("هیچ فرمی یافت نشد", HttpStatusCode.OK);
                }

                foreach (var form in allForms)
                {
                    var fullForm = await _unitOfWork.GetAsync<Form>(
                        predicate: x => x.Id == form.Id,
                        includeString: "Fields.ValidationRules",
                        disableTracking: true);
                    if (fullForm != null)
                    {
                        form.Fields = fullForm.Fields;
                    }
                }

                var totalCountResult = await _unitOfWork.CountAsync<Form>(predicate: null);
                var allFormDtos = _mapper.Map<List<GetFormDto>>(allForms);
                return op.Succeed("فرم‌ها با موفقیت یافت شدند", HttpStatusCode.OK, allFormDtos, totalCountResult);
            }

            var (filteredForms, filteredTotalCount) = await _formFilterService.FilterFormsAsync(
                fieldFilters: filterDto.FieldFilters,
                fullTextSearch: filterDto.FullTextSearch,
                skip: filterDto.Skip,
                take: filterDto.Take,
                orderBy: filterDto.OrderBy,
                orderByDescending: filterDto.OrderByDescending,
                startDate: filterDto.StartDate,
                endDate: filterDto.EndDate);

            if (filteredForms.Count == 0)
            {
                return op.Failed("هیچ فرمی یافت نشد", HttpStatusCode.OK);
            }

            var filteredFormDtos = _mapper.Map<List<GetFormDto>>(filteredForms);
            return op.Succeed("فرم‌ها با موفقیت یافت شدند", HttpStatusCode.OK, filteredFormDtos, filteredTotalCount);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در فیلتر فرم‌ها", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetFormSubmissionDto>> FilterSubmissionsByFormIdAsync(
        Guid formId,
        FilterFormDto filterDto)
    {
        var op = new OperationResult<GetFormSubmissionDto>("FilterSubmissionsByFormIdAsync");
        try
        {
            if (filterDto.Take <= 0 || filterDto.Skip < 0)
            {
                return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
            }

            // Verify form exists
            var form = await _unitOfWork.GetAsync<Form>(
                predicate: x => x.Id == formId,
                includeString: null,
                disableTracking: true);
            
            if (form == null)
            {
                return op.Failed("فرم یافت نشد", HttpStatusCode.NotFound);
            }

            var (filteredSubmissions, filteredTotalCount) = await _formFilterService.FilterSubmissionsByFormIdAsync(
                formId: formId,
                fieldFilters: filterDto.FieldFilters,
                fullTextSearch: filterDto.FullTextSearch,
                skip: filterDto.Skip,
                take: filterDto.Take,
                orderBy: filterDto.OrderBy,
                orderByDescending: filterDto.OrderByDescending,
                startDate: filterDto.StartDate,
                endDate: filterDto.EndDate);

            if (filteredSubmissions.Count == 0)
            {
                return op.Failed("هیچ ارسال فرمی یافت نشد", HttpStatusCode.OK);
            }

            var filteredSubmissionDtos = _mapper.Map<List<GetFormSubmissionDto>>(filteredSubmissions);
            return op.Succeed("ارسال‌های فرم با موفقیت یافت شدند", HttpStatusCode.OK, filteredSubmissionDtos, filteredTotalCount);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در فیلتر ارسال‌های فرم", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region Private helpers

    private async Task CleanupFilesAsync(List<string> fileNames)
    {
        foreach (var fileName in fileNames)
        {
            try
            {
                await _attachmentManager.Delete(fileName, AttachmentType.Image);
            }
            catch
            {
            }
        }
    }

    #endregion
}