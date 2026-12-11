namespace WarnetManagement.Api.Dtos;

public sealed record UserResponse(
    int UserId, string FullName, string Username, string Role, bool IsActive,
    DateTime CreatedAt, DateTime UpdatedAt);
