using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthWebApp.Api.FilterNew
{
    public class AsyncActionFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            Console.WriteLine("before IAsyncActionFilter");
           
            await next();


            Console.WriteLine("after IAsyncActionFilter");
        }
    }
}
