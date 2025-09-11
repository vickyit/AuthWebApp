using AuthWebApp.Domain;

namespace AuthWebApp.Data.UserLogins;

public interface IUserLoginRepository
{
    Task<UserLogin> RegisterAsync(UserLogin user);
    Task<UserLogin?> LoginAsync(string userNameOrEmail, string password);

    Task<UserLogin?> GetByEmailAsync(string email);

    Task<UserLogin?> GetByUserNameAsync(string userName);
}
