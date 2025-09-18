using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthWebApp.Api.FilterNew
{
    public class AsyncExceptionFilter : IAsyncExceptionFilter
    {
        public  async Task OnExceptionAsync(ExceptionContext context)
        {
    
            Console.WriteLine("Exception accured......");
            context.Result = new ObjectResult(context.Exception) { StatusCode = 404 };
            context.ExceptionHandled = true;
        }
    }
}
