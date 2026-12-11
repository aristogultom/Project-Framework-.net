using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/payments")]
public class PaymentsController : CrudController<Payment, long>
{
    public PaymentsController(WarnetDbContext db) : base(db) { }
}
