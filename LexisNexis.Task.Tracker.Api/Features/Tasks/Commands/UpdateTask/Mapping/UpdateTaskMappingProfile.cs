using AutoMapper;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask.Dtos.Request;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask.Mapping
{
    public class UpdateTaskMappingProfile : Profile
    {
        public UpdateTaskMappingProfile()
        {
            CreateMap<UpdateTaskRequestDto, UpdateTaskCommand>();
        }
    }
}
