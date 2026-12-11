using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Dtos;
using WarnetManagement.Api.Models;
using WarnetManagement.Api.Services;

namespace WarnetManagement.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly WarnetDbContext _db;
    public UsersController(WarnetDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll(CancellationToken ct) =>
        Ok(await _db.Users.AsNoTracking().Select(x => new UserResponse(
            x.UserId, x.FullName, x.Username, x.Role, x.IsActive, x.CreatedAt, x.UpdatedAt)).ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetById(int id, CancellationToken ct)
    {
        var x = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == id, ct);
        return x is null ? NotFound(new { message = "User tidak ditemukan." }) :
            Ok(new UserResponse(x.UserId, x.FullName, x.Username, x.Role, x.IsActive, x.CreatedAt, x.UpdatedAt));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Create(UserWriteRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            return BadRequest(new ApiResponse<object>(false, "Password baru wajib diisi minimal 8 karakter."));
        if (await _db.Users.AnyAsync(x => x.Username == request.Username, ct))
            return Conflict(new { message = "Username sudah digunakan." });
        var entity = new User {
            FullName = request.FullName.Trim(), Username = request.Username.Trim(),
            PasswordHash = PasswordHasher.Hash(request.Password), Role = request.Role,
            IsActive = request.IsActive, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now
        };
        _db.Users.Add(entity);
        try { await _db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex)
        {
            return Conflict(new
            {
                message = "User gagal disimpan. Periksa duplikasi username dan struktur database.",
                detail = ex.InnerException?.Message ?? ex.Message
            });
        }
        var response = new UserResponse(entity.UserId, entity.FullName, entity.Username,
            entity.Role, entity.IsActive, entity.CreatedAt, entity.UpdatedAt);
        return StatusCode(StatusCodes.Status201Created, new ApiResponse<UserResponse>(true, "User berhasil ditambahkan.", response));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Update(int id, UserWriteRequest request, CancellationToken ct)
    {
        var entity = await _db.Users.FirstOrDefaultAsync(x => x.UserId == id, ct);
        if (entity is null) return NotFound(new { message = "User tidak ditemukan." });
        if (await _db.Users.AnyAsync(x => x.Username == request.Username && x.UserId != id, ct))
            return Conflict(new { message = "Username sudah digunakan." });

        entity.FullName = request.FullName.Trim();
        entity.Username = request.Username.Trim();
        entity.Role = request.Role;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.Now;

        if (!string.IsNullOrWhiteSpace(request.Password))
            entity.PasswordHash = PasswordHasher.Hash(request.Password);

        try { await _db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Conflict(new ApiResponse<object>(false, "Data user telah berubah. Muat ulang lalu coba lagi.")); }
        catch (DbUpdateException ex) { return Conflict(new ApiResponse<object>(false, "Perubahan user gagal disimpan.", ex.InnerException?.Message ?? ex.Message)); }

        var response = new UserResponse(entity.UserId, entity.FullName, entity.Username,
            entity.Role, entity.IsActive, entity.CreatedAt, entity.UpdatedAt);
        return Ok(new ApiResponse<UserResponse>(true, "User berhasil diperbarui.", response));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Users.FindAsync(new object?[] { id }, ct);
        if (entity is null) return NotFound(new { message = "User tidak ditemukan." });
        _db.Users.Remove(entity);
        try { await _db.SaveChangesAsync(ct); }
        catch (DbUpdateException) { return Conflict(new { message = "User masih terhubung dengan transaksi atau sesi. Nonaktifkan akun sebagai gantinya." }); }
        return Ok(new ApiResponse<object>(true, "User berhasil dihapus."));
    }
}
