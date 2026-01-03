class BlockedClient
{
    int ID;
    String IPAddress;
    DateTimeOffset BlockedUntil;
    string? Reason{get;set;}=null;
}