namespace WarnetManagement.Api.Models;

public class User {
 public int UserId {get;set;} public string FullName {get;set;} = ""; public string Username {get;set;} = "";
 public string PasswordHash {get;set;} = ""; public string Role {get;set;} = "OPERATOR"; public bool IsActive {get;set;} = true;
 public DateTime CreatedAt {get;set;} public DateTime UpdatedAt {get;set;}
}