using BidStack.Domain.Entities;

namespace BidStack.Domain.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User> CreateAsync(User User);
    Task UpdateAsync(int id, User User);
    Task DeleteAsync(int id);
}

