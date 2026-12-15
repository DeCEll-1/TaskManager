using TaskManager.Application.Constants.Services;
using TaskManager.Domain.Constants;

namespace TaskManager.Application.Constants.Validators;

public static class TaskValidationConstants
{
    public const int TitleMinLength = UserTaskConstants.MinTitleLength;
    public const int TitleMaxLength = UserTaskConstants.MaxTitleLength;
    public const int DescriptionMaxLength = UserTaskConstants.MaxDescriptionLength;
    public const int MinPageNumber = 1;
    public const int MinPageSize = UserTaskServiceConstants.MinPageSize;
    public const int MaxPageSize = UserTaskServiceConstants.MaxPageSize;
}
