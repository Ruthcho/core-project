using dotnet.Models;

namespace dotnet.Interfaces;

public interface IUserRepository
{
    User? GetByUsername(string username);
}
