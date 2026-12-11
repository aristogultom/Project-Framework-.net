using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/income-records")]
public class IncomeRecordsController : CrudController<IncomeRecord, long>
{
    public IncomeRecordsController(WarnetDbContext db) : base(db) { }
}
