using AuthWebApp.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthWebApp.Data.UserLogins
{
    public class UserLoginRepository : IUserLoginRepository
    {
        private readonly DataContext _context;
        public UserLoginRepository(DataContext context)
        {
            _context = context;

        }
        public async Task<UserLogin?> LoginAsync(string userNameOrEmail, string password)
        { 
            return await _context.UserLogins
                .FirstOrDefaultAsync( x=>(x.UserName == userNameOrEmail || x.Email == userNameOrEmail)
            && x.Password == password);

        }

        public async Task<UserLogin> RegisterAsync(UserLogin user)
        {
            await _context.UserLogins.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<UserLogin?> GetByEmailAsync(string email)
        {
            return await _context.UserLogins.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserLogin?> GetByUserNameAsync(string userName)
        {
            return await _context.UserLogins.FirstOrDefaultAsync(u => u.UserName == userName);
        }
    }
}
