using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/product-sales")]
public class ProductSalesController : CrudController<ProductSale, long>
{
    public ProductSalesController(WarnetDbContext db) : base(db) { }
}
