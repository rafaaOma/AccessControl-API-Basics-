class LoginAttempt
{
    int Id{get;set;}
    string? UserName{set;get;}=null;
    string? IPAddress{get;set;}
    DateTimeOffset Attempttime;
    Boolean IsSuccessfull{get;set;} 
}