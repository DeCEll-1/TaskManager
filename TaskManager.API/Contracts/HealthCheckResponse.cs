namespace TaskManager.API.Contracts;

public sealed record HealthCheckResponse(
    string Status,
    double TotalDurationMs,
    IReadOnlyList<HealthCheckEntryResponse> Checks);
