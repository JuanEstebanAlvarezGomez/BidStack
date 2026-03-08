using Microsoft.EntityFrameworkCore;
using BidStack.DataAccess.Context;
using BidStack.Domain.Entities;
using BidStack.Domain.Interfaces.Repositories;

namespace BidStack.DataAccess.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(BidDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .FirstOrDefaultAsync(t => t.Username.ToLower() == username.ToLower());
        }

        public async Task<IEnumerable<User>> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Where(t => t.Email.ToLower() == email.ToLower())
                .ToListAsync();
        }

        public async Task<User?> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(t => t.PhoneNumber == phoneNumber);
        }
    }
}
