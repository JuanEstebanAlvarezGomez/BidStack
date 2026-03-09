using System;
using Microsoft.Extensions.Logging;
using BidStack.Domain.Entities;
using BidStack.Domain.Interfaces.Repositories;
using BidStack.Domain.Interfaces.Services;


namespace BidStack.Domain.Services;


public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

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

    public async Task UpdateAsync(int id, User User)
    {
        var existingUser = await _userRepository.GetByIdAsync(id);
        if (existingUser == null)
        {
            _logger.LogWarning("user with ID {userId} not found for update", id);
            throw new KeyNotFoundException(
                $"No se encontró el usuario con ID {id}");
        }

        // Validar nombre único (si cambió)
        if (existingUser.Username != User.Username)
        {
            var userWithSameName = await _userRepository.GetByUsernameAsync(User.Username);
            if (userWithSameName != null)
            {
                throw new InvalidOperationException(
                    $"Ya existe un usuario con el nombre '{User.Username}'");
            }
        }

        existingUser.Username = User.Username;
        existingUser.Fullname = User.Fullname;
        existingUser.Email = User.Email;
        existingUser.PhoneNumber = User.PhoneNumber;

        _logger.LogInformation("Updating user with ID: {userId}", id);
        await _userRepository.UpdateAsync(existingUser);

    }

    public async Task DeleteAsync(int id)
    {
        var exists = await _userRepository.ExistsAsync(id);
        if (!exists)
        {
            _logger.LogWarning("User with ID {UserId} not found for deletion", id);
            throw new KeyNotFoundException(
                $"No se encontró el usuario con ID {id}");
        }

        _logger.LogInformation("Deleting user with ID: {UserId}", id);
        await _userRepository.DeleteAsync(id);
    }

}