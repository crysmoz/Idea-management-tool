namespace IdeaApi.Models;

public class Approver
{
   public int Id{get;set;}
   public required string Name{get;set;}
   public int RoleId{get;set;}
   public int RightsId{get;set;}
    
}