using AutoMapper;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Dtos.Request;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Dtos.Response;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.DeleteTask;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.DeleteTask.Dtos.Response;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask.Dtos.Request;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask.Dtos.Response;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks.Dtos.Response;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetTaskById;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetTaskById.Dtos.Response;
using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Tasks.Tracker.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LexisNexis.Tasks.Tracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<TasksController> _logger;

        public TasksController(IMediator mediator, IMapper mapper, ILogger<TasksController> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(CreateTaskResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequestDto requestDto, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(_mapper.Map<CreateTaskCommand>(requestDto), cancellationToken);

            if (!result.IsValid)
            {
                _logger.LogError("[Invalid] CreateTask failed with message {Errors}", result.ErrorsString);
                return BadRequest(result.ToProblemDetails(StatusCodes.Status400BadRequest));
            }

            _logger.LogInformation("[ValidResponse] CreateTask success, Id={Id}", result.Value.Id);

            return CreatedAtAction(nameof(GetTaskById), new { id = result.Value.Id }, result.Value);
        }

        [HttpGet]
        [ProducesResponseType(typeof(GetAllTasksResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllTasks( [FromQuery] string? searchText,[FromQuery] string? sortBy,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetAllTasksQuery { Search = searchText, Sort = sortBy },
                cancellationToken);

            if (!result.IsValid)
            {
                _logger.LogError("[Invalid] GetAllTasks failed with message {Errors}", result.ErrorsString);
                return BadRequest(result.ToProblemDetails(StatusCodes.Status400BadRequest));
            }

            _logger.LogInformation("[ValidResponse] GetAllTasks returned {Count} tasks", result.Value.Tasks.Count);

            return Ok(result.Value);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(GetTaskByIdResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTaskById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTaskByIdQuery { Id = id }, cancellationToken);

            if (!result.IsValid)
            {
                _logger.LogError("[Invalid] GetTaskById failed for Id={Id}: {Errors}", id, result.ErrorsString);
                return result.ErrorCode == ErrorCodes.NotFound
                    ? NotFound(result.ToProblemDetails(StatusCodes.Status404NotFound))
                    : BadRequest(result.ToProblemDetails(StatusCodes.Status400BadRequest));
            }

            _logger.LogInformation("[ValidResponse] GetTaskById success for Id={Id}", id);

            return Ok(result.Value);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(UpdateTaskResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskRequestDto requestDto, CancellationToken cancellationToken)
        {
            var command = _mapper.Map<UpdateTaskCommand>(requestDto);
            command.Id = id;

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.IsValid)
            {
                _logger.LogError("[Invalid] UpdateTask failed for Id={Id}: {Errors}", id, result.ErrorsString);
                return result.ErrorCode == ErrorCodes.NotFound
                    ? NotFound(result.ToProblemDetails(StatusCodes.Status404NotFound))
                    : BadRequest(result.ToProblemDetails(StatusCodes.Status400BadRequest));
            }

            _logger.LogInformation("[ValidResponse] UpdateTask success for Id={Id}", id);

            return Ok(result.Value);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(DeleteTaskResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteTask(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteTaskCommand { Id = id }, cancellationToken);

            if (!result.IsValid)
            {
                _logger.LogError("[Invalid] DeleteTask failed for Id={Id}: {Errors}", id, result.ErrorsString);
                return result.ErrorCode == ErrorCodes.NotFound? NotFound(result.ToProblemDetails(StatusCodes.Status404NotFound)):BadRequest(result.ToProblemDetails(StatusCodes.Status400BadRequest));
            }

            _logger.LogInformation("[ValidResponse] DeleteTask success for Id={Id}", id);

            return Ok(result.Value);
        }
    }
}

