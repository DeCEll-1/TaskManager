namespace TaskManager.Infrastructure.Constants;

public static class ConfigurationConstants
{
    public const string IsDeletedColumnName = "is_deleted";
    public const string ActiveRowsFilterSql = $"{IsDeletedColumnName} = false";
}
