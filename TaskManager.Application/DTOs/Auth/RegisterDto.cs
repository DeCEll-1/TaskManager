namespace TaskManager.Application.DTOs.Auth;

public sealed record RegisterDto(
    string Name,
    string Email,
    string Password);
