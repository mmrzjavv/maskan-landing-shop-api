using AutoMapper;
using static Landing.Application.Features.Jobs.DTOs.JobsDto;
namespace Landing.Application.Features.Jobs
{
    public class JobsMapping : Profile
    {
        public JobsMapping()
        {
            CreateMap<JobsGetDto , Domain.Entities.Job.Jobs.Job>().ReverseMap();
        }
    }
}