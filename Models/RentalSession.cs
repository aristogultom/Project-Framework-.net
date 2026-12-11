namespace WarnetManagement.Api.Models;

public class RentalSession {
 public long RentalSessionId {get;set;} public int ComputerId {get;set;} public int? CustomerId {get;set;} public int PackageId {get;set;}
 public int OperatorId {get;set;} public DateTime StartedAt {get;set;} public DateTime? EndedAt {get;set;} public int? DurationMinutes {get;set;}
 public decimal PackagePriceSnapshot {get;set;} public decimal TotalAmount {get;set;} public string Status {get;set;} = "ACTIVE";
 public string? Notes {get;set;} public DateTime CreatedAt {get;set;} public DateTime UpdatedAt {get;set;}
 public Computer? Computer {get;set;} public Customer? Customer {get;set;} public Package? Package {get;set;} public User? Operator {get;set;}
}