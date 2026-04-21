using AutoMapper;
using LexisNexis.Task.Tracker.Application.Common.Dtos;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Dtos.Request;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Mapping
{
    public class CreateTaskMappingProfile : Profile
    {
        public CreateTaskMappingProfile()
        {
            CreateMap<CreateTaskRequestDto, CreateTaskCommand>();

            CreateMap<CreateTaskCommand, TaskItem>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }
}
