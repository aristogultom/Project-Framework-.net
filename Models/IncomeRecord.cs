namespace WarnetManagement.Api.Models;

public class IncomeRecord {
 public long IncomeRecordId {get;set;} public long? RentalSessionId {get;set;} public long? ProductSaleId {get;set;}
 public int RecordedBy {get;set;} public DateTime IncomeDate {get;set;} public decimal Amount {get;set;}
 public string? Description {get;set;} public string Status {get;set;} = "RECORDED"; public DateTime CreatedAt {get;set;} public DateTime UpdatedAt {get;set;}
 public RentalSession? RentalSession {get;set;} public ProductSale? ProductSale {get;set;} public User? User {get;set;}
}