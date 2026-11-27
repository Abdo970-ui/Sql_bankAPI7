using Microsoft.AspNetCore.Mvc;
using Sql_bankAPI7.Data;
using Sql_bankAPI7.Models;
using Microsoft.EntityFrameworkCore;
namespace Sql_bankAPI7.Repository
{
    public class RepositoryAuth : IRepositoryAuth
    {
        private readonly ApplicationDbContext _context;

        public RepositoryAuth(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task Commit()
        {
            return _context.SaveChangesAsync();
        }

        public Task<int> LoginAsync(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                // Authentication successful
                return Task.FromResult(user.Id);
            }
            else
            {
                // Authentication failed
                throw new UnauthorizedAccessException("Invalid username or password");
            }
        }

        public async Task<string> RegistereAsync(string username, string password)
        {
            var user = new User { Username = username, Password = password };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return "User registered successfully";
        }
        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public  async Task<User> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }
            return user;
        }
       
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
    }
}
