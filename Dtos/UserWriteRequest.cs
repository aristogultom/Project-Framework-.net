using System.ComponentModel.DataAnnotations;

namespace WarnetManagement.Api.Dtos;

public sealed class UserWriteRequest
{
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [StringLength(100, MinimumLength = 8)] public string Password { get; set; } = "";
    [Required, RegularExpression("^(OWNER|OPERATOR)$")] public string Role { get; set; } = "OPERATOR";
    public bool IsActive { get; set; } = true;
}
