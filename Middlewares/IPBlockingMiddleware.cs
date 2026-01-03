public class IPBlockingMiddleware
{
    private readonly RequestDelegate _next;

    public IPBlockingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);
    }
}