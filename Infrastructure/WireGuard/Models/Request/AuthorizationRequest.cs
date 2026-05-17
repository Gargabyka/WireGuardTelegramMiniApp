using System.Text.Json.Serialization;

namespace Infrastructure.WireGuard.Models.Request;

/// <summary>
/// Запрос на авторизацию
/// </summary>
public record AuthorizationRequest
{
    /// <summary>
    /// Пароль
    /// </summary>
    [JsonPropertyName("password")]
    public required string Password { get; init; }
}