namespace WarnetManagement.Api.Models;

public class ProductSaleDetail {
 public long ProductSaleDetailId {get;set;} public long ProductSaleId {get;set;} public int? ProductId {get;set;}
 public int Quantity {get;set;} public decimal UnitPrice {get;set;} public decimal Subtotal {get;set;}
 public ProductSale? ProductSale {get;set;} public Product? Product {get;set;}
}