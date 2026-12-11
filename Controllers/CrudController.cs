using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Dtos;

namespace WarnetManagement.Api.Controllers;

[ApiController]
public abstract class CrudController<TEntity, TKey> : ControllerBase where TEntity : class
{
    protected readonly WarnetDbContext Db;
    private readonly DbSet<TEntity> _set;
    protected CrudController(WarnetDbContext db) { Db = db; _set = db.Set<TEntity>(); }

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TEntity>>> GetAll(CancellationToken ct)
        => Ok(await _set.AsNoTracking().ToListAsync(ct));

    [HttpGet("{id}")]
    public virtual async Task<ActionResult<TEntity>> GetById(TKey id, CancellationToken ct)
    {
        var item = await _set.FindAsync(new object?[] { id }, ct);
        return item is null ? NotFound(new { message = "Data tidak ditemukan." }) : Ok(item);
    }

    [HttpPost]
    public virtual async Task<ActionResult<ApiResponse<TEntity>>> Create([FromBody] TEntity entity, CancellationToken ct)
    {
        _set.Add(entity);
        var entry = Db.Entry(entity);
        var key = entry.Metadata.FindPrimaryKey();
        if (key?.Properties.Count == 1)
        {
            var keyProperty = key.Properties[0];
            if (keyProperty.ValueGenerated == Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd &&
                keyProperty.PropertyInfo is not null)
            {
                var defaultValue = keyProperty.ClrType.IsValueType
                    ? Activator.CreateInstance(keyProperty.ClrType)
                    : null;
                keyProperty.PropertyInfo.SetValue(entity, defaultValue);
            }
        }

        SetCreateDefaults(entry);

        try { await Db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) { return Conflict(new { message = "Data gagal disimpan. Periksa duplikasi kode/username dan relasi Foreign Key.", detail = ex.InnerException?.Message ?? ex.Message }); }
        var id = key?.Properties.Count == 1
            ? key.Properties[0].PropertyInfo?.GetValue(entity)
            : null;
        return CreatedAtAction(nameof(GetById), new { id }, new ApiResponse<TEntity>(true, "Data berhasil ditambahkan.", entity));
    }

    private static void SetCreateDefaults(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<TEntity> entry)
    {
        var now = DateTime.Now;
        foreach (var property in entry.Metadata.GetProperties())
        {
            if (property.PropertyInfo is null) continue;

            if (property.Name is "CreatedAt" or "UpdatedAt")
            {
                property.PropertyInfo.SetValue(entry.Entity, now);
            }
            else if (property.ClrType == typeof(DateTime) &&
                     property.PropertyInfo.GetValue(entry.Entity) is DateTime value &&
                     value == DateTime.MinValue)
            {
                property.PropertyInfo.SetValue(entry.Entity, now);
            }
        }
    }

    [HttpPut("{id}")]
    public virtual async Task<ActionResult<ApiResponse<TEntity>>> Update(TKey id, [FromBody] TEntity entity, CancellationToken ct)
    {
        var existing = await _set.FindAsync(new object?[] { id }, ct);
        if (existing is null) return NotFound(new { message = "Data tidak ditemukan." });

        var entry = Db.Entry(existing);
        var createdAtProperty = entry.Metadata.FindProperty("CreatedAt");
        var createdAtValue = createdAtProperty is not null
            ? entry.Property(createdAtProperty.Name).CurrentValue
            : null;

        foreach (var property in entry.Metadata.GetProperties())
        {
            if (property.IsPrimaryKey()) continue;
            if (property.Name is "CreatedAt" or "UpdatedAt") continue;
            if (property.PropertyInfo is null) continue;

            var value = property.PropertyInfo.GetValue(entity);
            if (property.ClrType == typeof(DateTime) && value is DateTime date && date == DateTime.MinValue)
                continue;
            property.PropertyInfo.SetValue(existing, value);
        }

        if (createdAtProperty is not null)
            entry.Property(createdAtProperty.Name).CurrentValue = createdAtValue;

        var updatedAtProperty = entry.Metadata.FindProperty("UpdatedAt");
        if (updatedAtProperty?.PropertyInfo is not null)
            updatedAtProperty.PropertyInfo.SetValue(existing, DateTime.Now);

        try { await Db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Conflict(new { message = "Data telah berubah. Muat ulang data lalu coba lagi." }); }
        catch (DbUpdateException ex) { return Conflict(new { message = "Perubahan gagal disimpan. Periksa data dan relasi.", detail = ex.InnerException?.Message ?? ex.Message }); }

        return Ok(new ApiResponse<TEntity>(true, "Data berhasil diperbarui.", existing));
    }

    [HttpDelete("{id}")]
    public virtual async Task<ActionResult<ApiResponse<TEntity>>> Delete(TKey id, CancellationToken ct)
    {
        var existing = await _set.FindAsync(new object?[] { id }, ct);
        if (existing is null) return NotFound(new { message = "Data tidak ditemukan." });
        _set.Remove(existing);
        try { await Db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) { return Conflict(new { message = "Data tidak dapat dihapus karena masih digunakan oleh tabel lain.", detail = ex.InnerException?.Message ?? ex.Message }); }
        return Ok(new ApiResponse<TEntity>(true, "Data berhasil dihapus.", existing));
    }
}
