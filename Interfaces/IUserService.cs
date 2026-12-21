using dotnet.Models;

namespace dotnet.Interfaces;

public interface IUserService
{
    User? Authenticate(string username, string password);
}
