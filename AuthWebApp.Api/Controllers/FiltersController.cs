using AuthWebApp.Api.FilterNew;
using Microsoft.AspNetCore.Mvc;

namespace AuthWebApp.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FiltersController : ControllerBase
{
    [ServiceFilter(typeof(AsyncAuthFilter))]
    [HttpGet("test-it-auth")]
    public string test_it()
    {
        return "called test api successed";
    }


    [ServiceFilter(typeof(AsyncResourceFilter))]
    [HttpGet("test-it-resource")]
    public string testItResource()
    {
        return "AsyncResourceFilter api successed";
    }

    [ServiceFilter(typeof(AsyncActionFilter))]
    [HttpGet("test-it-action")]
    public string TestAsyncActionFilter()
    {
        return "AsyncResourceFilter api successed";
    }

    [HttpGet("throw")]
    [ServiceFilter(typeof(AsyncExceptionFilter))]
    public IActionResult Throw()
    {
        
            throw new InvalidDataException("throw here");
      
    }
}
