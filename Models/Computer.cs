namespace WarnetManagement.Api.Models;

public class Computer {
 public int ComputerId {get;set;} public string ComputerCode {get;set;} = ""; public string ComputerName {get;set;} = "";
 public string? Specifications {get;set;} public string ComputerType {get;set;} = "REGULAR"; public string Status {get;set;} = "AVAILABLE";
 public string? Notes {get;set;} public DateTime CreatedAt {get;set;} public DateTime UpdatedAt {get;set;}
}