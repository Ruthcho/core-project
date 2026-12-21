using System.Text.Json.Serialization;

namespace dotnet.Models;

public class Cosmetic
{
    [JsonPropertyName("לקוח")]
    public int UserId { get; set; }
    [JsonPropertyName("מזהה")]
    public int Id { get; set; }

    [JsonPropertyName("שם מוצר")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("מחיר")]
    public decimal Price { get; set; }

}