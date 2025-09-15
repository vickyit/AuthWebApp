namespace AuthWebApp.Api.Middleware;

public class MyMiddleware
{
    private readonly RequestDelegate _requestDelegate;

    public MyMiddleware(RequestDelegate requestDelegate)
    {
        _requestDelegate = requestDelegate;
    }

    public async Task InvokeAsync( HttpContext context)
    {
        //request 
         
        Console.WriteLine($"Request 1 {context.Request.Path}");

        await _requestDelegate(context);

        
        Console.WriteLine($"Response 1 {context.Response.StatusCode}");
        //response 
    }

}





