using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthWebApp.Api.FilterNew
{
    public class AsyncAuthFilter : IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            Console.WriteLine("in IAsyncAuthorizationFilter");
            var header = context.HttpContext.Request.Headers;
            var xAuth = header.TryGetValue("X-Auth",out var value);
            if(value != "test")
            {
                Console.WriteLine("failt to Auth Test");
                context.Result = new UnauthorizedResult();
                return;

            }
            Console.WriteLine("auth validated ");
        }
    }
}
