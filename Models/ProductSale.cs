namespace WarnetManagement.Api.Models;

public class ProductSale {
 public long ProductSaleId {get;set;} public int? CustomerId {get;set;} public long? RentalSessionId {get;set;} public int OperatorId {get;set;}
 public DateTime SaleDate {get;set;} public decimal TotalAmount {get;set;} public string Status {get;set;} = "COMPLETED";
 public string? Notes {get;set;} public DateTime CreatedAt {get;set;}
 public Customer? Customer {get;set;} public RentalSession? RentalSession {get;set;} public User? Operator {get;set;}
}