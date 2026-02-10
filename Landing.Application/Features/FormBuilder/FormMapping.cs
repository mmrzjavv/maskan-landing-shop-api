using AutoMapper;
using Landing.Domain.Entities.FormBuilder;
using static Landing.Application.Features.FormBuilder.DTOs.FormDto;
using static Landing.Application.Features.FormBuilder.DTOs.FormSubmissionDto;

namespace Landing.Application.Features.FormBuilder;

public class FormMapping : Profile
{
    public FormMapping()
    {
        CreateMap<Form, GetFormDto>()
            .ForMember(dest => dest.Fields, opt => opt.MapFrom(src => src.Fields.OrderBy(f => f.Order)))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image))
            .ForMember(dest => dest.IsSupplementary, opt => opt.MapFrom(src => src.IsSupplementary));
        
        CreateMap<FormField, GetFormFieldDto>()
            .ForMember(dest => dest.ValidationRules, opt => opt.MapFrom(src => src.ValidationRules));
        
        CreateMap<FieldValidationRule, GetValidationRuleDto>();
        
        CreateMap<FormSubmission, GetFormSubmissionDto>()
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.Values));
        
        CreateMap<FormValue, GetFormValueDto>();
    }
}