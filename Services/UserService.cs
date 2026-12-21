using dotnet.Interfaces;
using dotnet.Models;

namespace dotnet.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public User? Authenticate(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return null;

        var user = _repository.GetByUsername(username);
        if (user is null)
            return null;

        return user.Password == password ? user : null;
    }
}
