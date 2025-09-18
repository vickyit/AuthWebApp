using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthWebApp.Api.FilterNew
{
    public class AsyncResultFilter : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            Console.WriteLine("before IAsyncResultFilter ");

            await next();
            Console.WriteLine("after IAsyncResultFilter ");
        }
    }
}
