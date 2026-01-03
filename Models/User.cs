using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.SignalR;

public class User
{
   public int Id {get;set;}
    public String UserName{get;set;}
    public String Role{get;set;}
    public Boolean IsActive{get;set;}
}