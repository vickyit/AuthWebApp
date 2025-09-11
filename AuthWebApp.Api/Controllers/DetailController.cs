using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthWebApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize(Roles ="Admin")]


    public class DetailController : ControllerBase
    {
        
        [HttpGet]
        public string GetDetail()
        {
            return "hello Test It ";
        }
    }
}
