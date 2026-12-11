using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarnetManagement.Api.Data;

namespace WarnetManagement.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly WarnetDbContext _db;
    public DashboardController(WarnetDbContext db) => _db = db;

    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        var today = DateTime.Today;
        var incomeToday = await _db.IncomeRecords
            .Where(x => x.Status == "RECORDED" && x.IncomeDate >= today && x.IncomeDate < today.AddDays(1))
            .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;

        return Ok(new {
            totalComputers = await _db.Computers.CountAsync(ct),
            availableComputers = await _db.Computers.CountAsync(x => x.Status == "AVAILABLE", ct),
            computersInUse = await _db.Computers.CountAsync(x => x.Status == "IN_USE", ct),
            computersInMaintenance = await _db.Computers.CountAsync(x => x.Status == "MAINTENANCE", ct),
            activeRentalSessions = await _db.RentalSessions.CountAsync(x => x.Status == "ACTIVE", ct),
            incomeToday
        });
    }
}
