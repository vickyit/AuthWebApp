using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthWebApp.Api.FilterNew
{
    public class AsyncResourceFilter : IAsyncResourceFilter
    {
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            Console.WriteLine("in IAsyncResourceFilter");

            Console.WriteLine("before it IAsyncResourceFilter ");
            var header = context.HttpContext.Request.Headers;
            var shortCirCuit =header.TryGetValue("X-Short-It", out var cirCuit);
            if (cirCuit.ToString() == "true")
            {
                Console.WriteLine("yesh Short Circuit is true");

                context.Result = new ForbidResult();
                return;
            }


            await next();

            Console.WriteLine("after itIAsyncResourceFilter");
        }
    }
}
