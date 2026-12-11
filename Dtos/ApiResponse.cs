namespace WarnetManagement.Api.Dtos;

public sealed record ApiResponse<T>(bool Success, string Message, T? Data = default);
