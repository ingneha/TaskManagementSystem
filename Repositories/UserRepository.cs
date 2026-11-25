
using System.Data;
using Dapper;
using TaskManagementSystem.DTOs.Users;
using TaskManagementSystem.Interfaces;

namespace TaskManagementSystem.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync(
        string? searchTerm)
    {
        try
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@SearchTerm",
                string.IsNullOrWhiteSpace(searchTerm)
                    ? null
                    : searchTerm.Trim());

            return await connection.QueryAsync<UserDto>(
            "sp_GetAllUsers",
            parameters,
            commandType: CommandType.StoredProcedure);
        }
        catch(Exception ex) {

            return null;
        }

        
    }

    public async Task<UserDto?> GetByIdAsync(int employeeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<UserDto>(
            "sp_GetUserById",
            new { EmployeeId = employeeId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAsync(CreateUserRequest request)
    {
        using var connection = _connectionFactory.CreateConnection();

        var parameters = new DynamicParameters();

        parameters.Add("@FullName", request.FullName.Trim());
        parameters.Add("@Email", request.Email.Trim());
        parameters.Add("@DateOfJoining", request.DateOfJoining);
        parameters.Add("@ActiveStatus", request.ActiveStatus);
        parameters.Add("@Address",
            string.IsNullOrWhiteSpace(request.Address)
                ? null
                : request.Address.Trim());

        return await connection.ExecuteScalarAsync<int>(
            "sp_InsertUser",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> UpdateAsync(UpdateUserRequest request)
    {
        using var connection = _connectionFactory.CreateConnection();

        var parameters = new DynamicParameters();

        parameters.Add("@EmployeeId", request.EmployeeId);
        parameters.Add("@FullName", request.FullName.Trim());
        parameters.Add("@Email", request.Email.Trim());
        parameters.Add("@DateOfJoining", request.DateOfJoining);
        parameters.Add("@ActiveStatus", request.ActiveStatus);
        parameters.Add("@Address",
            string.IsNullOrWhiteSpace(request.Address)
                ? null
                : request.Address.Trim());

        var result = await connection.ExecuteScalarAsync<int>(
            "sp_UpdateUser",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result == 1;
    }

    public async Task<int> DeleteAsync(int employeeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.ExecuteScalarAsync<int>(
            "sp_DeleteUser",
            new { EmployeeId = employeeId },
            commandType: CommandType.StoredProcedure);
    }
}
