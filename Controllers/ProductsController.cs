using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/products")]
public class ProductsController : CrudController<Product, int>
{
    public ProductsController(WarnetDbContext db) : base(db) { }
}
