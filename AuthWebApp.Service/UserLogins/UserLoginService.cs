using AuthWebApp.Data.UserLogins;
using AuthWebApp.Domain;
using AuthWebApp.Service.UserLogins.Dto;

namespace AuthWebApp.Service.UserLogins;

public class UserLoginService : IUserLoginService
{
    private readonly IUserLoginRepository _userLoginRepository;

    public UserLoginService(IUserLoginRepository userLoginRepository)
    {

        _userLoginRepository = userLoginRepository;
    }
    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userLoginRepository.LoginAsync(dto.UserNameOrEmail, dto.Password);
        if (user == null)
            throw new Exception("Invalid username/email or password");



        return new LoginResponseDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,

        };
    }

    public async    Task<UserResponseDto> RegisterAsync(CreateUserLoginDto dto)
    {
        // Check existing email
        var existingUser = await _userLoginRepository.GetByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new Exception("Email already registered");

        // Check existing username
        var existingUserName = await _userLoginRepository.GetByUserNameAsync(dto.UserName);
        if (existingUserName != null)
            throw new Exception("Username already taken");

         
        var user = new UserLogin
        {
            UserName = dto.UserName,
            MobileNumber = dto.MobileNumber,
            Email = dto.Email,
            Password = dto.Password, 
            CreatedDate = DateTime.UtcNow
        };

        var createdUser = await _userLoginRepository.RegisterAsync(user);

        // Map Domain → Response DTO
        return new UserResponseDto
        {
            Id = createdUser.Id,
            UserName = createdUser.UserName,
            MobileNumber = createdUser.MobileNumber,
            Email = createdUser.Email,
            CreatedDate = createdUser.CreatedDate
        };
    }
}
