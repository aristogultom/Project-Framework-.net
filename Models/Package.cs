namespace WarnetManagement.Api.Models;

public class Package {
 public int PackageId {get;set;} public string PackageName {get;set;} = ""; public string BillingType {get;set;} = "HOURLY";
 public int? DurationMinutes {get;set;} public decimal Price {get;set;} public string ComputerType {get;set;} = "ALL";
 public string? Description {get;set;} public bool IsActive {get;set;} = true; public DateTime CreatedAt {get;set;} public DateTime UpdatedAt {get;set;}
}