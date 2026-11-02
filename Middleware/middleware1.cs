

namespace dotnet.Middleware;

public class Middleware1
{
    private readonly RequestDelegate next;


    public Middleware1(RequestDelegate next)
    {
        this.next = next;
       
    }
    public async Task InvokeAsync(HttpContext context)
    {
      
if (!context.Request.Path.StartsWithSegments("/קוסמטיקה"))
{
    context.Response.StatusCode = StatusCodes.Status404NotFound; 
            context.Response.ContentType = "text/plain; charset=utf-8";
            
            await context.Response.WriteAsync("הדף לא קיים נסה /קוסמטיקה.");
            return; 
        }
        await next.Invoke(context);

}
        

    
}
public static partial class MiddlewareExtensions
{
    public static IApplicationBuilder middleware1(this IApplicationBuilder builder)
        => builder.UseMiddleware<Middleware1>();
}
