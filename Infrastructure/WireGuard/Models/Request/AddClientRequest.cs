using System.Text.Json.Serialization;

namespace Infrastructure.WireGuard.Models.Request;

/// <summary>
/// Запрос на создание клиента
/// </summary>
public class AddClientRequest
{
    /// <summary>
    /// Имя клиента
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}