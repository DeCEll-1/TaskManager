namespace TaskManager.API.Contracts;

public sealed record HealthCheckEntryResponse(
    string Name,
    string Status,
    string? Description,
    string? Error);
