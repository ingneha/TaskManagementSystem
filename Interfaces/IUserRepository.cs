


using TaskManagementSystem.DTOs.Users;

namespace TaskManagementSystem.Interfaces;

public interface IUserRepository
{
    Task<IEnumerable<UserDto>> GetAllAsync(string? searchTerm);

    Task<UserDto?> GetByIdAsync(int employeeId);

    Task<int> CreateAsync(CreateUserRequest request);

    Task<bool> UpdateAsync(UpdateUserRequest request);

    Task<int> DeleteAsync(int employeeId);
}
