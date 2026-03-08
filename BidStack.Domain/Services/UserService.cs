using Microsoft.Extensions.Logging;
using BidStack.Domain.Entities;
using BidStack.Domain.Interfaces.Repositories;
using BidStack.Domain.Interfaces.Services;


namespace BidStack.Domain.Services;


public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        _logger.LogInformation("Retrieving all users");
        return await _userRepository.GetAllAsync();

    }

    public async Task<User?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving user with ID: {UserId}", id);
        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
            _logger.LogWarning("User with ID {UserId} not found", id);

        return user;
    }

    //Plantear bien
    public async Task<User> CreateAsync(User user)
    {
        // Validación de negocio: nombre único
        var existingUser = await _userRepository.GetByUsernameAsync(user.Username);

        if (existingUser != null)
        {

            _logger.LogWarning("User with name '{UserName}' already exists", user.Username);

            throw new InvalidOperationException(

            $"Ya existe un usuario con el nombre '{user.Username}'");

        }

        _logger.LogInformation("Creating user: {UserName}", user.Username);

        return await _userRepository.CreateAsync(user);
    }

    public Task UpdateAsync(int id, User User)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}