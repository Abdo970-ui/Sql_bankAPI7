using Sql_bankAPI7.Models;

namespace Sql_bankAPI7.Repository
{
    public interface IRepositoryAuth
    {
       Task<string> RegistereAsync(string username, string password);
        Task<int> LoginAsync(string username, string password);
        Task <bool> DeleteUserAsync(int userId);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int userId);
        Task Commit();
    }
}
