using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/packages")]
public class PackagesController : CrudController<Package, int>
{
    public PackagesController(WarnetDbContext db) : base(db) { }
}
