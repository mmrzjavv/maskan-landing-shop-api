using AutoMapper;
using static Landing.Application.Features.JobSection.DTOs.JobSectionDto;
namespace Landing.Application.Features.JobSection
{
    public class JobSectionMapping : Profile
    {
        public JobSectionMapping()
        {
            CreateMap<JobSectionCreateDto, Domain.Entities.Job.JobSection.JobSection>()
                .ForMember(d => d.Name, opt => opt.MapFrom(src => src.JobSectionName));
            CreateMap<Domain.Entities.Job.JobSection.JobSection , JobSectionGetDto>()
                .ForMember(d => d.Id , opt => opt.MapFrom(src => src.Id))
                .ForMember(d => d.JobSectionName , opt => opt.MapFrom(src => src.Name));
        }
    }
}