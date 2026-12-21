using dotnet.Interfaces;
using dotnet.Models;
using System.Text.Json;

namespace dotnet.Services;

public class UserRepository : IUserRepository
{
    private const string DataRelativePath = "data/Users.json";
    private readonly List<User> _users;

    public UserRepository(IWebHostEnvironment env)
    {
        var filePath = Path.Combine(env.ContentRootPath, DataRelativePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"קובץ המשתמשים לא נמצא: {filePath}", filePath);
        }

        var json = File.ReadAllText(filePath);
        _users = JsonSerializer.Deserialize<List<User>>(json)
                 ?? new List<User>();
    }

    public User? GetByUsername(string username) =>
        _users.FirstOrDefault(u =>
            string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
}
