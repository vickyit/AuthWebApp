using AuthWebApp.Api.Services;
using AuthWebApp.Service.UserLogins;
using AuthWebApp.Service.UserLogins.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthWebApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserLoginService _userLoginService;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        public AuthController(IUserLoginService userLoginService,
            IConfiguration configuration,
             IEmailService emailService)
        {
            _userLoginService = userLoginService;
            _configuration = configuration;
            _emailService = emailService;
        }

        [HttpPost("send-mail")]
        public async Task<IActionResult> SendMail(string to)
        {
            try
            {
                var subject = "Hello Code Donor";
                var body = "Email Sened Classes  <b>Code Donor</b> ";

                await _emailService.SendEmailAsync(to, subject, body);
                return Ok("mail sended ");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(CreateUserLoginDto dto)
        {
            try
            {
                var response = await _userLoginService.RegisterAsync(dto);
 
                return Ok(new { message = "User registered successfully", data = response });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {

            try
            {
                var response = await _userLoginService.LoginAsync(dto);

                var jwtSetting = _configuration.GetSection("Jwt");
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting["key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                    new  Claim(JwtRegisteredClaimNames.Sub , response.Id.ToString() ),
                    new  Claim(ClaimTypes.Role, "Admin"),
                   // new  Claim(JwtRegisteredClaimNames.Jti ,"2232323232"),
                    new Claim("other","other")
                 };

                var token = new JwtSecurityToken(
                   issuer: jwtSetting["Issuer"],
                   audience: jwtSetting["Audience"],
                   claims: claims,
                   expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSetting["ExpiryInMinutes"])),
                   signingCredentials: creds
          );

                response.Token = new JwtSecurityTokenHandler().WriteToken(token);
                return Ok(new { message = "Login successful", data = response });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { error = ex.Message });
            }
        }

    }
}
