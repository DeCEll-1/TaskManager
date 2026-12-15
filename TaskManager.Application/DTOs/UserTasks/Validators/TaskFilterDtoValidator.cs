using FluentValidation;
using TaskManager.Application.Constants.Validators;

namespace TaskManager.Application.DTOs.UserTasks.Validators;

public sealed class TaskFilterDtoValidator : AbstractValidator<TaskFilterDto>
{
    public TaskFilterDtoValidator()
    {
        RuleFor(x => x.Period)
            .IsInEnum()
            .When(x => x.Period.HasValue);

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(TaskValidationConstants.MinPageNumber);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(TaskValidationConstants.MinPageSize, TaskValidationConstants.MaxPageSize);

        RuleFor(x => x)
            .Must(x => !x.StartDateFrom.HasValue || !x.StartDateTo.HasValue || x.StartDateFrom <= x.StartDateTo);
    }
}
