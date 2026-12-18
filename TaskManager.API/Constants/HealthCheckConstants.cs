namespace TaskManager.API.Constants;

internal static class HealthCheckConstants
{
    public const string LiveEndpoint = "/health/live";
    public const string ReadyEndpoint = "/health/ready";

    public const string PostgreSqlCheckName = "postgresql";
    public const string ReadyTag = "ready";
    public const string DatabaseTag = "db";

    public const string DatabaseConfigSection = "Database";
    public const string ConnectionStringKey = "ConnectionString";
}
