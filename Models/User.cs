using System.Text.Json.Serialization;

namespace dotnet.Models;

public class User
{
    [JsonPropertyName("UserId")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; }

}