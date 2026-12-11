using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Dtos;
using WarnetManagement.Api.Services;

namespace WarnetManagement.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class LoginController : ControllerBase
{
    private readonly WarnetDbContext _db;

    public LoginController(WarnetDbContext db) => _db = db;

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Login(LoginRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new ApiResponse<object>(false, "Username dan password wajib diisi."));

        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Username == request.Username.Trim(), ct);

        if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new ApiResponse<object>(false, "Username atau password salah."));

        if (!user.IsActive)
            return Unauthorized(new ApiResponse<object>(false, "Akun tidak aktif."));

        var response = new UserResponse(user.UserId, user.FullName, user.Username,
            user.Role, user.IsActive, user.CreatedAt, user.UpdatedAt);

        return Ok(new ApiResponse<UserResponse>(true, "Login berhasil.", response));
    }
}
