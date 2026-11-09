using System.Diagnostics;
namespace dotnet.Middleware;
public class ErrorHandlingMiddleware{
    private readonly RequestDelegate next;
    public ErrorHandlingMiddleware(RequestDelegate next){
        this.next=next;
    }
    public async Task InvokeAsync(HttpContext context){
        try{
            await next(context);
        }
        catch(Exception ex){
          
            context.Response.StatusCode=StatusCodes.Status500InternalServerError;
            context.Response.ContentType="text/plain; charset=utf-8";
            await context.Response.WriteAsync($"אירעה שגיאה: {ex.Message},סטטוס קוד:500");
        }
        }

        }
        public static partial class MiddlewareExtensions{
            public static IApplicationBuilder ErrorHandlingMiddleware(this IApplicationBuilder builder)
                => builder.UseMiddleware<ErrorHandlingMiddleware>();
        }

   

