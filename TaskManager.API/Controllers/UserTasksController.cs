using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Constants;
using TaskManager.API.Extensions;
using TaskManager.Application.DTOs.UserTasks;
using TaskManager.Application.Interfaces.Services;
using TaskManager.Domain.Entities;

namespace TaskManager.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tasks")]
public sealed class UserTasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public UserTasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateTaskDto request,
        CancellationToken ct)
    {
        Guid userId = User.GetUserId();
        TaskDto created = await _taskService.CreateAsync(userId, request, ct);

        return CreatedAtAction(
            // we remove async from the name because it automatically gets removed by .net while registering GetByIdAsync.
            // as it creates the map without Async, to map it properly it must have the Async removed while creating the action result
            nameof(GetByIdAsync).Replace(MethodConstants.AsyncMethodPostfix, ""),
            new { id = created.Id },
            created);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(
        Guid id,
        CancellationToken ct)
    {
        Guid userId = User.GetUserId();
        TaskDto task = await _taskService.GetByIdAsync(userId, id, ct);
        return Ok(task);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPagedAsync(
        [FromQuery] TaskFilterDto filter,
        CancellationToken ct)
    {
        Guid userId = User.GetUserId();
        PagedResultDto<TaskDto> result = await _taskService.GetPagedAsync(userId, filter, ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateTaskDto request,
        CancellationToken ct)
    {
        Guid userId = User.GetUserId();
        TaskDto updated = await _taskService.UpdateAsync(userId, id, request, ct);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(
        Guid id,
        CancellationToken ct)
    {
        Guid userId = User.GetUserId();
        await _taskService.DeleteAsync(userId, id, ct);
        return NoContent();
    }

    [HttpGet("report")]
    [ProducesResponseType(typeof(TaskReportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetReportAsync(
        [FromQuery] UserTaskPeriod period,
        CancellationToken ct)
    {
        Guid userId = User.GetUserId();
        TaskReportDto report = await _taskService.GetReportAsync(userId, period, ct);
        return Ok(report);
    }
}
