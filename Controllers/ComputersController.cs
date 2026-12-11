using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/computers")]
public class ComputersController : CrudController<Computer, int>
{
    public ComputersController(WarnetDbContext db) : base(db) { }
}
