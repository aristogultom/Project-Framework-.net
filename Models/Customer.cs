namespace WarnetManagement.Api.Models;

public class Customer {
 public int CustomerId {get;set;} public string CustomerCode {get;set;} = ""; public string FullName {get;set;} = "";
 public string? Phone {get;set;} public DateTime JoinedAt {get;set;} public decimal MemberBalance {get;set;}
 public int MemberPoints {get;set;} public string? Notes {get;set;} public DateTime CreatedAt {get;set;} public DateTime UpdatedAt {get;set;}
}