namespace WarnetManagement.Api.Models;

public class Payment {
 public long PaymentId {get;set;} public long IncomeRecordId {get;set;} public string PaymentMethod {get;set;} = "CASH";
 public decimal Amount {get;set;} public DateTime PaidAt {get;set;} public string? ReferenceNumber {get;set;}
 public int ReceivedBy {get;set;} public string? Notes {get;set;} public IncomeRecord? IncomeRecord {get;set;} public User? User {get;set;}
}