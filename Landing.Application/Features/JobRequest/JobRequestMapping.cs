using AutoMapper;
using static Landing.Application.Features.JobRequest.DTOs.JobRequestDto;
namespace Landing.Application.Features.JobRequest
{
    public class JobRequestMapping : Profile
    {
        public JobRequestMapping()
        {
            CreateMap<JobRequestGetDto , Domain.Entities.Job.JobRequest.JobRequest>().ReverseMap();
        }
    }
}