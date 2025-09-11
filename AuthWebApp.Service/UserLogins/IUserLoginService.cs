using AuthWebApp.Service.UserLogins.Dto;

namespace AuthWebApp.Service.UserLogins;

public interface IUserLoginService
{
    Task<UserResponseDto> RegisterAsync(CreateUserLoginDto dto);
    Task<LoginResponseDto> LoginAsync(LoginDto dto);
}
