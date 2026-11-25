
using Microsoft.Data.SqlClient;
using TaskManagementSystem.DTOs.Users;
using TaskManagementSystem.Interfaces;

namespace TaskManagementSystem.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<IEnumerable<UserDto>> GetAllAsync(string? searchTerm)
    {
        return _userRepository.GetAllAsync(searchTerm);
    }

    public Task<UserDto?> GetByIdAsync(int employeeId)
    {
        return _userRepository.GetByIdAsync(employeeId);
    }

    public async Task<int> CreateAsync(CreateUserRequest request)
    {
        try
        {
            return await _userRepository.CreateAsync(request);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException(
                "This email address is already registered.");
        }
    }

    public async Task<bool> UpdateAsync(UpdateUserRequest request)
    {
        try
        {
            return await _userRepository.UpdateAsync(request);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException(
                "This email address is already registered.");
        }
    }

    public Task<int> DeleteAsync(int employeeId)
    {
        return _userRepository.DeleteAsync(employeeId);
    }
}
