namespace WarnetManagement.Api.Models;

public class Product {
 public int ProductId {get;set;} public string ProductCode {get;set;} = ""; public string ProductName {get;set;} = "";
 public string Category {get;set;} = "OTHER"; public decimal SellingPrice {get;set;} public int Stock {get;set;}
 public bool IsActive {get;set;} = true; public DateTime CreatedAt {get;set;} public DateTime UpdatedAt {get;set;}
}