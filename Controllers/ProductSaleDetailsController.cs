using Microsoft.AspNetCore.Mvc;
using WarnetManagement.Api.Data;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Controllers;

[Route("api/product-sale-details")]
public class ProductSaleDetailsController : CrudController<ProductSaleDetail, long>
{
    public ProductSaleDetailsController(WarnetDbContext db) : base(db) { }
}
