
using System.Data;

namespace TaskManagementSystem.Interfaces;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
