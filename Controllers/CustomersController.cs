using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/customers")]
public class CustomersController : CrudController<Customer, int>
{
    public CustomersController(WarnetDbContext db) : base(db) { }
}
