using AutoMapper;
using FluentValidation;
using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Common.Dtos;
using LexisNexis.Task.Tracker.Application.Common.Interfaces;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<CreateTaskResponseDto>>
    {
        private readonly IValidator<CreateTaskCommand> _validator;
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public CreateTaskCommandHandler(IValidator<CreateTaskCommand> validator, ITaskRepository taskRepository, IMapper mapper)
        {
            _validator = validator;
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<Result<CreateTaskResponseDto>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList();
                return new Result<CreateTaskResponseDto>().Fail().AddErrors(errors, ErrorCodes.ValidationError);
            }

            var task = _mapper.Map<TaskItem>(request);

            var created = await _taskRepository.AddAsync(task, cancellationToken);

            return new Result<CreateTaskResponseDto>(new CreateTaskResponseDto { Id = created.Id });
        }
    }
}
