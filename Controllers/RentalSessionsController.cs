using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/rental-sessions")]
public class RentalSessionsController : CrudController<RentalSession, long>
{
    public RentalSessionsController(WarnetDbContext db) : base(db) { }
}
