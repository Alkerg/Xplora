using Xplora.Models;

namespace Xplora.Repository.IRepository
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task<int> CreateUser(User user);
    }
}
