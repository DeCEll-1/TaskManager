using FluentValidation;
using TaskManager.Application.Constants.Validators;

namespace TaskManager.Application.DTOs.UserTasks.Validators;

public sealed class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    public UpdateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(TaskValidationConstants.TitleMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(TaskValidationConstants.DescriptionMaxLength);

        RuleFor(x => x.Period)
            .IsInEnum();

        RuleFor(x => x.Status)
            .IsInEnum();

        RuleFor(x => x.StartDate)
            .NotEmpty();
    }
}
