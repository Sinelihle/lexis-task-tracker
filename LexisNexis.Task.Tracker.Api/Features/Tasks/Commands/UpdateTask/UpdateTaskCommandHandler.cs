using FluentValidation;
using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Common.Interfaces;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask
{
    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, Result<UpdateTaskResponseDto>>
    {
        private readonly IValidator<UpdateTaskCommand> _validator;
        private readonly ITaskRepository _taskRepository;

        public UpdateTaskCommandHandler(IValidator<UpdateTaskCommand> validator, ITaskRepository taskRepository)
        {
            _validator = validator;
            _taskRepository = taskRepository;
        }

        public async Task<Result<UpdateTaskResponseDto>> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList();
                return new Result<UpdateTaskResponseDto>().Fail().AddErrors(errors, ErrorCodes.ValidationError);
            }

            var existing = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);

            if (existing is null)
                return new Result<UpdateTaskResponseDto>().Fail().AddError($"Task with Id {request.Id} was not found.", ErrorCodes.NotFound);

            existing.Title = request.Title;
            existing.Description = request.Description;
            existing.Status = request.Status;
            existing.Priority = request.Priority;
            existing.DueDate = request.DueDate;

            var updated = await _taskRepository.UpdateAsync(existing, cancellationToken);

            return new Result<UpdateTaskResponseDto>(new UpdateTaskResponseDto { Id = updated.Id });
        }
    }
}
